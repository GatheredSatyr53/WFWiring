using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq;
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
        applyButton.Click += (_, _) => Apply();
        saveButton.Click += (_, _) =>
        {
            ThreadHelper.ThrowIfNotOnUIThread();
            Save();
        };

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
            eventPicker.SelectedItem is Choice<XElement> descriptor)
        {
            var eventArguments = descriptor.Value.Elements("argument").ToArray();
            foreach (var parameter in selected.Value.ParameterList.Parameters)
            {
                var index = argumentEditors.Count;
                var editor = new ArgumentEditor(eventArguments, components, index,
                    parameter.Default != null, binding?.Arguments.ElementAtOrDefault(index));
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
        private readonly TextBox literal = new TextBox { Dock = DockStyle.Top };

        public ArgumentEditor(XElement[] eventArguments, Choice<XElement>[] components,
            int index, bool optional, SavedArgument saved)
        {
            Kind = Picker();
            Value = new Panel { Dock = DockStyle.Top, Height = options.PreferredHeight };
            Value.Controls.Add(options);
            Value.Controls.Add(literal);
            if (eventArguments.Length > 0)
                Kind.Items.Add("Event argument");
            Kind.Items.AddRange(new[] { "Component", "Text", "Integer", "True", "False", "Null", "Default" });
            if (optional)
                Kind.Items.Add("Omit");

            Kind.SelectedIndexChanged += (_, _) =>
            {
                options.Items.Clear();
                var kind = (string)Kind.SelectedItem;
                options.Visible = kind == "Event argument" || kind == "Component";
                literal.Visible = kind == "Text" || kind == "Integer";
                if (kind == "Event argument")
                {
                    options.Items.AddRange(eventArguments.Select((argument, position) =>
                        new Choice<string>((string)argument.Attribute("name") + " (" + (string)argument.Attribute("type") + ")", "", position.ToString())).ToArray());
                    options.SelectedIndex = Math.Min(index, options.Items.Count - 1);
                }
                else if (kind == "Component")
                {
                    options.Items.AddRange(components);
                    options.SelectedIndex = 0;
                }
            };

            Kind.SelectedItem = saved?.Kind ?? (optional ? "Omit" : eventArguments.Length > 0 ? "Event argument" : "Default");
            if (saved?.Kind == "Event argument")
                Select<string>(options, saved.Value);
            else if (saved?.Kind == "Component")
                Select<XElement>(options, saved.Value);
            else if (saved != null)
                literal.Text = saved.Value;
        }

        public ComboBox Kind { get; }
        public Panel Value { get; }

        public SavedArgument Read()
        {
            var kind = (string)Kind.SelectedItem;
            string value;
            switch (kind)
            {
                case "Event argument": value = (options.SelectedItem as Choice<string>)?.Key; break;
                case "Component": value = (options.SelectedItem as Choice<XElement>)?.Key; break;
                case "Text":
                case "Integer": value = literal.Text; break;
                default: value = ""; break;
            }

            if (kind == null || value == null)
                throw new InvalidOperationException("Select a value for each method parameter.");

            var argument = new SavedArgument(kind, value);
            if (kind != "Omit")
                _ = argument.Expression;
            return argument;
        }
    }

    private void BindingEditor_Load(object sender, EventArgs e)
    {

    }

    private void applyButton_Click(object sender, EventArgs e)
    {
        Apply();
        ThreadHelper.ThrowIfNotOnUIThread();
        Save();
    }
}
