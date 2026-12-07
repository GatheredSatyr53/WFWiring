using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.VisualStudio.Shell;

namespace WFWiring.Designer.Client;

internal sealed partial class BindingEditor : Form
{
    private readonly BindingFiles files;
    private readonly List<SavedBinding> bindings;
    private readonly Choice<XElement>[] components;
    private readonly List<ArgumentEditor> argumentEditors = new List<ArgumentEditor>();

    public BindingEditor()
    {
        InitializeComponent();
    }

    public BindingEditor(BindingFiles files, XElement catalog) : this()
    {
        this.files = files;
        bindings = files.Read();
        components = catalog.Elements("source").Select(item =>
        {
            var name = (string)item.Attribute("name");
            return new Choice<XElement>(name.Length == 0 ? "This control" : name, item, name);
        }).ToArray();

        newButton.Click += (_, _) => NewBinding();
        removeButton.Click += (_, _) => Remove();

        source.Items.AddRange(components);
        method.Items.AddRange(files.Methods.Select(item => new Choice<MethodDeclarationSyntax>(
            item.Identifier.Text + item.ParameterList, item, Signature(item))).ToArray());
        source.SelectedIndexChanged += (_, _) => LoadEvents();
        eventPicker.SelectedIndexChanged += (_, _) => LoadParameters();
        method.SelectedIndexChanged += (_, _) => LoadParameters();
        existing.SelectedIndexChanged += (_, _) =>
        {
            if (existing.SelectedItem is SavedBinding binding)
                SelectBinding(binding);
        };
        RefreshBindings(-1);
        NewBinding();
    }

    private void LoadEvents()
    {
        eventPicker.Items.Clear();
        if (source.SelectedItem is Choice<XElement> component)
        {
            foreach (var descriptor in component.Value.Elements("event"))
            {
                var name = (string)descriptor.Attribute("name");
                eventPicker.Items.Add(new Choice<XElement>(name, descriptor, name));
            }
        }

        if (eventPicker.Items.Count > 0)
            eventPicker.SelectedIndex = 0;
        else
            LoadParameters();
    }

    private void LoadParameters(SavedBinding binding = null)
    {
        parameters.SuspendLayout();
        while (parameters.Controls.Count > 0)
            parameters.Controls[0].Dispose();
        parameters.RowStyles.Clear();
        parameters.RowCount = 0;
        argumentEditors.Clear();

        if (method.SelectedItem is Choice<MethodDeclarationSyntax> selected &&
            eventPicker.SelectedItem is Choice<XElement> descriptor &&
            source.SelectedItem is Choice<XElement> sourceComponent)
        {
            var eventArguments = descriptor.Value.Elements("argument").ToArray();
            foreach (var parameter in selected.Value.ParameterList.Parameters)
            {
                var index = argumentEditors.Count;
                var editor = new ArgumentEditor(files.Types, files.Types.Parameter(parameter), eventArguments, components,
                    sourceComponent.Key, descriptor.Key, index, parameter.Default != null,
                    binding?.Arguments.ElementAtOrDefault(index), allowConstructors: true);
                argumentEditors.Add(editor);
                parameters.RowCount++;
                parameters.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                var label = Caption(parameter.Type + " " + parameter.Identifier.Text);
                label.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                label.Margin = new Padding(3, 6, 3, 3);
                parameters.Controls.Add(label, 0, index);
                parameters.Controls.Add(editor.Kind, 1, index);
                parameters.Controls.Add(editor.Value, 2, index);
            }
        }

        parameters.ResumeLayout();
    }

    private void SelectBinding(SavedBinding binding)
    {
        Select<XElement>(source, binding.Source);
        Select<XElement>(eventPicker, binding.Event);
        Select<MethodDeclarationSyntax>(method, binding.Signature);
        LoadParameters(binding);
    }

    private bool Apply()
    {
        try
        {
            if (!(source.SelectedItem is Choice<XElement> component) ||
                !(eventPicker.SelectedItem is Choice<XElement> descriptor) ||
                !(method.SelectedItem is Choice<MethodDeclarationSyntax> selected))
                throw new InvalidOperationException("Select a source, an event and a method.");

            var arity = descriptor.Value.Elements("argument").Count();
            var arguments = argumentEditors.Select(editor => editor.Read()).ToList();
            while (arguments.Count > 0 && arguments[arguments.Count - 1].Kind == "Omit")
                arguments.RemoveAt(arguments.Count - 1);
            if (arguments.Any(argument => argument.Kind == "Omit"))
                throw new InvalidOperationException("Only trailing optional parameters can be omitted.");

            var binding = new SavedBinding(component.Key, descriptor.Key, selected.Value.Identifier.ValueText,
                selected.Key, (string)descriptor.Value.Attribute("delegate"), arity,
                selected.Value.Modifiers.Any(token => token.RawKind == (int)SyntaxKind.StaticKeyword), arguments.ToArray());
            var index = existing.SelectedIndex;
            if (index < 0)
            {
                index = bindings.Count;
                bindings.Add(binding);
            }
            else
            {
                bindings[index] = binding;
            }

            RefreshBindings(index);
            return true;
        }
        catch (Exception exception)
        {
            ShowError(exception.Message);
            return false;
        }
    }

    private void Save()
    {
        ThreadHelper.ThrowIfNotOnUIThread();
        if (method.SelectedIndex >= 0 && !Apply())
            return;

        try
        {
            files.Save(bindings);
            DialogResult = DialogResult.OK;
        }
        catch (Exception exception)
        {
            ShowError(exception.Message);
        }
    }

    private void Remove()
    {
        if (existing.SelectedIndex >= 0)
        {
            bindings.RemoveAt(existing.SelectedIndex);
            RefreshBindings(-1);
            NewBinding();
        }
    }

    private void NewBinding()
    {
        existing.ClearSelected();
        source.SelectedIndex = 0;
        if (eventPicker.Items.Count > 0)
            eventPicker.SelectedIndex = 0;
        method.SelectedIndex = -1;
        LoadParameters();
    }

    private void RefreshBindings(int selected)
    {
        existing.Items.Clear();
        existing.Items.AddRange(bindings.ToArray());
        existing.SelectedIndex = selected;
    }

    private void ShowError(string message) =>
        MessageBox.Show(this, message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);

    private static string Signature(MethodDeclarationSyntax item) =>
        item.Identifier.ValueText + "(" + string.Join(",", item.ParameterList.Parameters.Select(parameter => parameter.Type.ToString())) + ")";

    private static ComboBox Picker() => new ComboBox { Dock = DockStyle.Top, DropDownStyle = ComboBoxStyle.DropDownList };
    private static Label Caption(string text) => new Label { Text = text, AutoSize = true, Anchor = AnchorStyles.Left };
    private static void Select<T>(ComboBox box, string key) =>
        box.SelectedItem = box.Items.OfType<Choice<T>>().FirstOrDefault(choice => choice.Key == key);

    private sealed class Choice<T>
    {
        public Choice(string caption, T value, string key)
        {
            Caption = caption;
            Value = value;
            Key = key;
        }

        public string Caption { get; }
        public T Value { get; }
        public string Key { get; }
        public override string ToString() => Caption;
    }

    private sealed class ArgumentEditor
    {
        private readonly ComboBox options = Picker();
        private readonly ComboBox propertyObject = Picker();
        private readonly ComboBox property = Picker();
        private readonly TableLayoutPanel propertyFields = new()
        {
            AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Dock = DockStyle.Top,
            ColumnCount = 1, RowCount = 2, Margin = Padding.Empty
        };
        private readonly TextBox literal = new() { Dock = DockStyle.Top };
        private readonly ComboBox constructors = Picker();
        private readonly TableLayoutPanel constructorFields = new()
        {
            AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Dock = DockStyle.Top,
            ColumnCount = 1
        };
        private readonly List<ArgumentEditor> constructorArguments = [];
        private readonly ITypeSymbol target;

        private static string ConstructorKey(IMethodSymbol constructor) =>
            string.Join(", ", constructor.Parameters.Select(parameter =>
                parameter.Type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat)));

        public ArgumentEditor(ArgumentTypes types, ITypeSymbol target, XElement[] eventArguments,
            Choice<XElement>[] components, string source, string eventName, int index, bool optional, SavedArgument saved,
            bool allowConstructors)
        {
            this.target = target;
            var matchingArguments = eventArguments.Select((argument, position) => new
            {
                Argument = argument,
                Position = position
            }).Where(item => types.Accepts(target, types.EventArgument(source, eventName, item.Position))).ToArray();
            var matchingComponents = components.Where(component => types.Accepts(target, types.Component(component.Key))).ToArray();
            string[] Properties(Choice<XElement> component) => [.. component.Value.Elements("property")
                .Select(item => (string)item.Attribute("name"))
                .Where(name => types.Accepts(target, types.Property(component.Key, name)))];

            Kind = Picker();
            Value = new Panel
            {
                AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Dock = DockStyle.Top,
                MinimumSize = new System.Drawing.Size(0, options.PreferredHeight + 2)
            };
            Value.Controls.Add(options);
            Value.Controls.Add(literal);
            propertyFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            propertyFields.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            propertyFields.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            propertyObject.Margin = Padding.Empty;
            property.Margin = new Padding(0, 3, 0, 0);
            propertyFields.Controls.Add(propertyObject, 0, 0);
            propertyFields.Controls.Add(property, 0, 1);
            propertyObject.AccessibleName = "Property object";
            property.AccessibleName = "Property name";
            propertyObject.Items.AddRange([.. components.Where(component => Properties(component).Length > 0)]);
            propertyObject.SelectedIndexChanged += (_, _) =>
            {
                property.Items.Clear();
                if (propertyObject.SelectedItem is Choice<XElement> selected)
                {
                    property.Items.AddRange(Properties(selected));
                }
            };
            Value.Controls.Add(propertyFields);
            if (matchingArguments.Length > 0)
                Kind.Items.Add("Event argument");
            if (matchingComponents.Length > 0)
                Kind.Items.Add("Component");
            if (types.Accepts(target, SpecialType.System_String))
                Kind.Items.Add("Text");
            if (types.Accepts(target, SpecialType.System_Int32))
                Kind.Items.Add("Integer");
            if (types.Accepts(target, SpecialType.System_Boolean))
                Kind.Items.AddRange(["True", "False"]);
            if (target?.IsReferenceType == true ||
                target is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T })
                Kind.Items.Add("Null");
            Kind.Items.Add("Default");
            if (propertyObject.Items.Count > 0)
                Kind.Items.Add(SavedArgument.ComponentPropertyKind);

            constructorFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            constructorFields.Controls.Add(constructors);
            Value.Controls.Add(constructorFields);
            if (allowConstructors)
            {
                constructors.Items.AddRange([.. types.Constructors(target).Select(constructor =>
                    new Choice<IMethodSymbol>(constructor.ContainingType.Name + "(" +
                        string.Join(", ", constructor.Parameters.Select(parameter => parameter.ToDisplayString())) + ")",
                        constructor, ConstructorKey(constructor)))]);
                if (constructors.Items.Count > 0)
                    Kind.Items.Add(SavedArgument.ConstructorKind);
            }

            void LoadConstructor(SavedArgument stored)
            {
                constructorFields.SuspendLayout();
                while (constructorFields.Controls.Count > 1)
                    constructorFields.Controls[1].Dispose();

                constructorFields.RowCount = 1;
                constructorArguments.Clear();
                if (constructors.SelectedItem is Choice<IMethodSymbol> selected)
                {
                    foreach (var parameter in selected.Value.Parameters)
                    {
                        var child = new ArgumentEditor(types, parameter.Type, eventArguments, components, source,
                            eventName, parameter.Ordinal, false, stored?.Arguments.ElementAtOrDefault(parameter.Ordinal),
                            allowConstructors: false);
                        constructorArguments.Add(child);
                        var row = new TableLayoutPanel
                        {
                            AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Dock = DockStyle.Top,
                            ColumnCount = 1, RowCount = 3
                        };
                        row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
                        row.Controls.Add(Caption(parameter.Name), 0, 0);
                        row.Controls.Add(child.Kind, 0, 1);
                        row.Controls.Add(child.Value, 0, 2);
                        constructorFields.Controls.Add(row, 0, constructorFields.RowCount++);
                    }
                }

                constructorFields.ResumeLayout();
            }

            constructors.SelectedIndexChanged += (_, _) => LoadConstructor(null);
            if (optional)
                Kind.Items.Add("Omit");

            Kind.SelectedIndexChanged += (_, _) =>
            {
                options.Items.Clear();
                var kind = (string)Kind.SelectedItem;
                options.Visible = kind == "Event argument" || kind == "Component";
                literal.Visible = kind == "Text" || kind == "Integer";
                var useProperty = kind == SavedArgument.ComponentPropertyKind;
                propertyFields.Visible = useProperty;
                constructorFields.Visible = kind == SavedArgument.ConstructorKind;
                if (kind == "Event argument")
                {
                    options.Items.AddRange([.. matchingArguments.Select(item =>
                        new Choice<string>((string)item.Argument.Attribute("name") + " (" +
                            (string)item.Argument.Attribute("type") + ")", "", item.Position.ToString()))]);
                    options.SelectedIndex = Math.Min(index, options.Items.Count - 1);
                }
                else if (kind == "Component")
                {
                    options.Items.AddRange(matchingComponents);
                    options.SelectedIndex = 0;
                }
            };

            Kind.SelectedItem = saved?.Kind ?? (optional ? "Omit" : matchingArguments.Length > 0 ? "Event argument" : "Default");
            if (saved?.Kind == "Event argument")
                Select<string>(options, saved.Value);
            else if (saved?.Kind == "Component")
                Select<XElement>(options, saved.Value);
            else if (saved?.Kind == SavedArgument.ComponentPropertyKind)
            {
                Select<XElement>(propertyObject, saved.Value);
                property.SelectedItem = saved.Property;
            }
            else if (saved?.Kind == SavedArgument.ConstructorKind)
            {
                Select<IMethodSymbol>(constructors, string.Join(", ", saved.Arguments.Select(argument => argument.CastType)));
                LoadConstructor(saved);
            }
            else if (saved != null)
                literal.Text = saved.Value;
        }

        public ComboBox Kind { get; }
        public Panel Value { get; }

        public SavedArgument Read(bool constructorParameter = false)
        {
            var kind = (string)Kind.SelectedItem;
            if (kind == SavedArgument.ConstructorKind)
            {
                if (constructors.SelectedItem is not Choice<IMethodSymbol> selected)
                    throw new InvalidOperationException("Select a constructor for the method parameter.");

                return new SavedArgument(kind,
                    selected.Value.ContainingType.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat),
                    arguments: [.. constructorArguments.Select(argument => argument.Read(constructorParameter: true))]);
            }

            string value = kind switch
            {
                "Event argument" => (options.SelectedItem as Choice<string>)?.Key,
                "Component" => (options.SelectedItem as Choice<XElement>)?.Key,
                SavedArgument.ComponentPropertyKind => (propertyObject.SelectedItem as Choice<XElement>)?.Key,
                "Text" or "Integer" => literal.Text,
                _ => "",
            };
            if (kind == null || value == null)
                throw new InvalidOperationException("Select a value for each method parameter.");

            var propertyName = kind == SavedArgument.ComponentPropertyKind ? property.SelectedItem as string : null;
            if (kind == SavedArgument.ComponentPropertyKind && propertyName == null)
                throw new InvalidOperationException("Select a property for the method parameter.");

            var argument = new SavedArgument(kind, value, propertyName,
                castType: constructorParameter ? target.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat) : null);
            if (kind != "Omit")
                _ = argument.Expression;
            return argument;
        }
    }

    private void BindingEditor_Load(object sender, EventArgs e)
    {

    }

    private void ApplyButton_Click(object sender, EventArgs e)
    {
        ThreadHelper.ThrowIfNotOnUIThread();
        Save();
    }
}
