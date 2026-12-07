using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.VisualStudio.Shell;

namespace WFWiring.Designer.Client;

internal sealed class BindingEditor : Form
{
    private readonly BindingFiles files;
    private readonly List<SavedBinding> bindings;
    private readonly Choice<XElement>[] components;
    private readonly ListBox existing = new ListBox { Dock = DockStyle.Fill };
    private readonly ComboBox source = Picker();
    private readonly ComboBox eventPicker = Picker();
    private readonly ComboBox method = Picker();
    private readonly TableLayoutPanel parameters = new TableLayoutPanel
    {
        AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Dock = DockStyle.Top,
        ColumnCount = 3, GrowStyle = TableLayoutPanelGrowStyle.AddRows
    };
    private readonly List<ArgumentEditor> argumentEditors = new List<ArgumentEditor>();

    public BindingEditor(BindingFiles files, XElement catalog)
    {
        this.files = files;
        bindings = files.Read();
        components = catalog.Elements("source").Select(item =>
        {
            var name = (string)item.Attribute("name");
            return new Choice<XElement>(name.Length == 0 ? "This control" : name, item, name);
        }).ToArray();

        Text = "Event Bindings";
        ClientSize = new Size(800, 490);
        MinimumSize = new Size(720, 440);
        StartPosition = FormStartPosition.CenterParent;
        ShowInTaskbar = false;

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), ColumnCount = 2, RowCount = 2 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 250));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        Controls.Add(layout);

        var left = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1 };
        left.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        left.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        left.Controls.Add(existing, 0, 0);
        left.Controls.Add(Buttons(Button("New", (_, _) => NewBinding()), Button("Remove", (_, _) => Remove())), 0, 1);
        layout.Controls.Add(left, 0, 0);

        var fields = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 6, Padding = new Padding(12, 0, 0, 0) };
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (var index = 0; index < 4; index++)
            fields.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        fields.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        fields.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        AddField(fields, 0, "Source", source);
        AddField(fields, 1, "Event", eventPicker);
        AddField(fields, 2, "Method", method);
        fields.Controls.Add(Caption("Method arguments"), 0, 3);
        var argumentViewport = new Panel { AutoScroll = true, Dock = DockStyle.Fill };
        argumentViewport.Controls.Add(parameters);
        fields.Controls.Add(argumentViewport, 0, 4);
        fields.SetColumnSpan(argumentViewport, 2);
        parameters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34));
        parameters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));
        parameters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36));
        var apply = Buttons(Button("Add or update", (_, _) => Apply()));
        fields.Controls.Add(apply, 0, 5);
        fields.SetColumnSpan(apply, 2);
        layout.Controls.Add(fields, 1, 0);

        var save = Button("Save and close", (_, _) =>
        {
            ThreadHelper.ThrowIfNotOnUIThread();
            Save();
        });
        var cancel = new Button { AutoSize = true, Text = "Cancel", DialogResult = DialogResult.Cancel };
        var actions = Buttons(cancel, save);
        actions.FlowDirection = FlowDirection.RightToLeft;
        layout.Controls.Add(actions, 0, 1);
        layout.SetColumnSpan(actions, 2);
        CancelButton = cancel;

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
    private static Button Button(string text, EventHandler click)
    {
        var button = new Button { Text = text, AutoSize = true };
        button.Click += click;
        return button;
    }

    private static FlowLayoutPanel Buttons(params Button[] buttons)
    {
        var panel = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill, WrapContents = false };
        panel.Controls.AddRange(buttons);
        return panel;
    }

    private static void AddField(TableLayoutPanel panel, int row, string label, Control field)
    {
        panel.Controls.Add(Caption(label), 0, row);
        panel.Controls.Add(field, 1, row);
    }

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
}
