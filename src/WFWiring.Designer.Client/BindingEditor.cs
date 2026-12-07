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
        parameters.AfterSelect += (_, _) => ShowArgumentSettings();
        Disposed += (_, _) => DisposeArgumentEditors();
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
        parameters.BeginUpdate();
        parameters.Nodes.Clear();
        argumentViewport.Panel2.Controls.Clear();
        DisposeArgumentEditors();

        if (method.SelectedItem is Choice<MethodDeclarationSyntax> selected &&
            eventPicker.SelectedItem is Choice<XElement> descriptor &&
            source.SelectedItem is Choice<XElement> sourceComponent)
        {
            var eventArguments = descriptor.Value.Elements("argument").ToArray();
            foreach (var parameter in selected.Value.ParameterList.Parameters)
            {
                var index = argumentEditors.Count;
                var editor = new ArgumentEditor(parameter.Type + " " + parameter.Identifier.Text, files.Types, files.Types.Parameter(parameter), eventArguments, components,
                    sourceComponent.Key, descriptor.Key, index, parameter.Default != null,
                    binding?.Arguments.ElementAtOrDefault(index), allowConstructors: true);
                argumentEditors.Add(editor);
                parameters.Nodes.Add(editor.Node);
            }
        }

        parameters.EndUpdate();
        parameters.SelectedNode = parameters.Nodes.Count == 0 ? null : parameters.Nodes[0];
        ShowArgumentSettings();
    }

    private void DisposeArgumentEditors()
    {
        foreach (var editor in argumentEditors)
            editor.Dispose();
        argumentEditors.Clear();
    }

    private void ShowArgumentSettings()
    {
        var panel = argumentViewport.Panel2;
        panel.Controls.Clear();
        if (parameters.SelectedNode?.Tag is ArgumentEditor editor)
            panel.Controls.Add(editor.Settings);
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

    private sealed class ArgumentEditor : IDisposable
    {
        private readonly ComboBox options = Picker();
        private readonly ComboBox propertyObject = Picker();
        private readonly ComboBox property = Picker();
        private readonly TextBox literal = new() { Dock = DockStyle.Top };
        private readonly ComboBox constructors = Picker();
        private readonly List<ArgumentEditor> constructorArguments = [];
        private readonly ITypeSymbol target;

        private static string ConstructorKey(IMethodSymbol constructor) =>
            string.Join(", ", constructor.Parameters.Select(parameter =>
                parameter.Type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat)));

        public ArgumentEditor(string caption, ArgumentTypes types, ITypeSymbol target, XElement[] eventArguments,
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

            var supplierMembers = components.ToDictionary(component => component.Key,
                component => types.Suppliers(component.Key, target), StringComparer.Ordinal);
            var propertyComponents = components.Where(component => Properties(component).Length > 0).ToArray();
            var supplierComponents = components.Where(component => supplierMembers[component.Key].Length > 0).ToArray();

            Node = new TreeNode(caption) { Tag = this };
            Kind = Picker();
            Kind.AccessibleName = "Value source";
            Settings = new TableLayoutPanel
            {
                AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Dock = DockStyle.Top,
                ColumnCount = 1, RowCount = 6, Margin = Padding.Empty, Padding = new Padding(0, 0, 0, 4)
            };
            Settings.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            Control[] fields = [Kind, options, literal, propertyObject, property, constructors];
            for (var row = 0; row < fields.Length; row++)
            {
                Settings.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                fields[row].Visible = row == 0;
                Settings.Controls.Add(fields[row], 0, row);
            }

            propertyObject.AccessibleName = "Object";
            property.AccessibleName = "Member";
            propertyObject.SelectedIndexChanged += (_, _) =>
            {
                property.Items.Clear();
                if (propertyObject.SelectedItem is Choice<XElement> selected)
                {
                    property.Items.AddRange((string)Kind.SelectedItem == SavedArgument.SupplierKind
                        ? supplierMembers[selected.Key] : Properties(selected));
                }
            };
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
            if (propertyComponents.Length > 0)
                Kind.Items.Add(SavedArgument.ComponentPropertyKind);
            if (supplierComponents.Length > 0)
                Kind.Items.Add(SavedArgument.SupplierKind);

            constructors.AccessibleName = "Constructor";
            if (allowConstructors)
            {
                constructors.Items.AddRange([.. types.Constructors(target).Select(constructor =>
                    new Choice<IMethodSymbol>(constructor.ContainingType.Name + "(" +
                        string.Join(", ", constructor.Parameters.Select(parameter => parameter.ToDisplayString())) + ")",
                        constructor, ConstructorKey(constructor)))]);
                if (constructors.Items.Count > 0)
                    Kind.Items.Add(SavedArgument.ConstructorKind);
            }

            void UpdateNode()
            {
                var selection = (string)Kind.SelectedItem;
                var summary = selection switch
                {
                    SavedArgument.ConstructorKind => constructors.SelectedItem?.ToString(),
                    SavedArgument.ComponentPropertyKind => property.SelectedItem == null
                        ? null : $"{propertyObject.SelectedItem}.{property.SelectedItem}",
                    SavedArgument.SupplierKind => property.SelectedItem == null
                        ? null : $"{propertyObject.SelectedItem}.{property.SelectedItem}()",
                    "Event argument" or "Component" => options.SelectedItem?.ToString(),
                    "Text" or "Integer" => literal.Text,
                    _ => selection
                };
                Node.Text = caption + " = " + (string.IsNullOrEmpty(summary) ? "(choose a value)" : summary);
            }

            void AttachConstructorArguments()
            {
                if ((string)Kind.SelectedItem == SavedArgument.ConstructorKind)
                {
                    if (Node.Nodes.Count == 0)
                        Node.Nodes.AddRange([.. constructorArguments.Select(argument => argument.Node)]);
                    Node.Expand();
                }
                else
                {
                    Node.Nodes.Clear();
                }
            }

            void LoadConstructor(SavedArgument stored)
            {
                Node.Nodes.Clear();
                foreach (var argument in constructorArguments)
                    argument.Dispose();
                constructorArguments.Clear();
                if (constructors.SelectedItem is Choice<IMethodSymbol> selected)
                {
                    foreach (var parameter in selected.Value.Parameters)
                    {
                        var child = new ArgumentEditor(parameter.Type.ToDisplayString() + " " + parameter.Name,
                            types, parameter.Type, eventArguments, components, source, eventName, parameter.Ordinal,
                            false, stored?.Arguments.ElementAtOrDefault(parameter.Ordinal), allowConstructors: false);
                        constructorArguments.Add(child);
                    }
                }

                AttachConstructorArguments();
                UpdateNode();
            }

            options.SelectedIndexChanged += (_, _) => UpdateNode();
            property.SelectedIndexChanged += (_, _) => UpdateNode();
            literal.TextChanged += (_, _) => UpdateNode();
            constructors.SelectedIndexChanged += (_, _) => LoadConstructor(null);
            if (optional)
                Kind.Items.Add("Omit");

            Kind.SelectedIndexChanged += (_, _) =>
            {
                options.Items.Clear();
                var selection = (string)Kind.SelectedItem;
                options.Visible = selection == "Event argument" || selection == "Component";
                literal.Visible = selection == "Text" || selection == "Integer";
                var useMember = selection is SavedArgument.ComponentPropertyKind or SavedArgument.SupplierKind;
                propertyObject.Visible = useMember;
                property.Visible = useMember;
                if (useMember)
                {
                    propertyObject.Items.Clear();
                    property.Items.Clear();
                    propertyObject.Items.AddRange(selection == SavedArgument.SupplierKind
                        ? supplierComponents : propertyComponents);
                }
                constructors.Visible = selection == SavedArgument.ConstructorKind;
                if (selection == "Event argument")
                {
                    options.Items.AddRange([.. matchingArguments.Select(item =>
                        new Choice<string>((string)item.Argument.Attribute("name") + " (" +
                            (string)item.Argument.Attribute("type") + ")", "", item.Position.ToString()))]);
                    options.SelectedIndex = Math.Min(index, options.Items.Count - 1);
                }
                else if (selection == "Component")
                {
                    options.Items.AddRange(matchingComponents);
                    options.SelectedIndex = 0;
                }
                AttachConstructorArguments();
                UpdateNode();
            };

            Kind.SelectedItem = saved?.Kind ?? (optional ? "Omit" : matchingArguments.Length > 0 ? "Event argument" : "Default");
            if (saved?.Kind == "Event argument")
                Select<string>(options, saved.Value);
            else if (saved?.Kind == "Component")
                Select<XElement>(options, saved.Value);
            else if (saved?.Kind is SavedArgument.ComponentPropertyKind or SavedArgument.SupplierKind)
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
            UpdateNode();
        }

        private ComboBox Kind { get; }
        public TreeNode Node { get; }
        public TableLayoutPanel Settings { get; }

        public void Dispose()
        {
            foreach (var argument in constructorArguments)
                argument.Dispose();
            Settings.Dispose();
        }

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
                SavedArgument.ComponentPropertyKind or SavedArgument.SupplierKind => (propertyObject.SelectedItem as Choice<XElement>)?.Key,
                "Text" or "Integer" => literal.Text,
                _ => "",
            };
            if (kind == null || value == null)
                throw new InvalidOperationException("Select a value for each method parameter.");

            var useMember = kind is SavedArgument.ComponentPropertyKind or SavedArgument.SupplierKind;
            var propertyName = useMember ? property.SelectedItem as string : null;
            if (useMember && propertyName == null)
                throw new InvalidOperationException("Select a member for the method parameter.");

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
