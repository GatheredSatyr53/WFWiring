using System.Drawing;
using System.Windows.Forms;

namespace WFWiring.Designer.Client
{
    partial class BindingEditor
    {
        private TableLayoutPanel layout;
        private TableLayoutPanel bindingListLayout;
        private TableLayoutPanel fields;
        private TableLayoutPanel parameters;
        private Panel argumentViewport;
        private FlowLayoutPanel listActions;
        private FlowLayoutPanel actions;
        private Label sourceLabel;
        private Label eventLabel;
        private Label methodLabel;
        private Label parametersLabel;
        private ListBox existing;
        private ComboBox source;
        private ComboBox eventPicker;
        private ComboBox method;
        private Button newButton;
        private Button removeButton;
        private Button applyButton;
        private Button saveButton;
        private Button cancelButton;

        private void InitializeComponent()
        {
            this.layout = new TableLayoutPanel();
            this.bindingListLayout = new TableLayoutPanel();
            this.fields = new TableLayoutPanel();
            this.parameters = new TableLayoutPanel();
            this.argumentViewport = new Panel();
            this.listActions = new FlowLayoutPanel();
            this.actions = new FlowLayoutPanel();
            this.sourceLabel = new Label();
            this.eventLabel = new Label();
            this.methodLabel = new Label();
            this.parametersLabel = new Label();
            this.existing = new ListBox();
            this.source = new ComboBox();
            this.eventPicker = new ComboBox();
            this.method = new ComboBox();
            this.newButton = new Button();
            this.removeButton = new Button();
            this.applyButton = new Button();
            this.saveButton = new Button();
            this.cancelButton = new Button();
            this.SuspendLayout();

            this.layout.ColumnCount = 2;
            this.layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 250F));
            this.layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.layout.RowCount = 2;
            this.layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.layout.Dock = DockStyle.Fill;
            this.layout.Padding = new Padding(12);
            this.layout.Controls.Add(this.bindingListLayout, 0, 0);
            this.layout.Controls.Add(this.fields, 1, 0);
            this.layout.Controls.Add(this.actions, 0, 1);
            this.layout.SetColumnSpan(this.actions, 2);

            this.bindingListLayout.ColumnCount = 1;
            this.bindingListLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.bindingListLayout.RowCount = 2;
            this.bindingListLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.bindingListLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.bindingListLayout.Dock = DockStyle.Fill;
            this.bindingListLayout.Controls.Add(this.existing, 0, 0);
            this.bindingListLayout.Controls.Add(this.listActions, 0, 1);

            this.existing.Dock = DockStyle.Fill;
            this.listActions.AutoSize = true;
            this.listActions.Dock = DockStyle.Fill;
            this.listActions.WrapContents = false;
            this.listActions.Controls.Add(this.newButton);
            this.listActions.Controls.Add(this.removeButton);
            this.newButton.AutoSize = true;
            this.newButton.Text = "New";
            this.removeButton.AutoSize = true;
            this.removeButton.Text = "Remove";

            this.fields.ColumnCount = 2;
            this.fields.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            this.fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.fields.RowCount = 6;
            this.fields.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.fields.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.fields.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.fields.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.fields.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.fields.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.fields.Dock = DockStyle.Fill;
            this.fields.Padding = new Padding(12, 0, 0, 0);
            this.fields.Controls.Add(this.sourceLabel, 0, 0);
            this.fields.Controls.Add(this.source, 1, 0);
            this.fields.Controls.Add(this.eventLabel, 0, 1);
            this.fields.Controls.Add(this.eventPicker, 1, 1);
            this.fields.Controls.Add(this.methodLabel, 0, 2);
            this.fields.Controls.Add(this.method, 1, 2);
            this.fields.Controls.Add(this.parametersLabel, 0, 3);
            this.fields.SetColumnSpan(this.parametersLabel, 2);
            this.fields.Controls.Add(this.argumentViewport, 0, 4);
            this.fields.SetColumnSpan(this.argumentViewport, 2);
            this.fields.Controls.Add(this.applyButton, 0, 5);
            this.fields.SetColumnSpan(this.applyButton, 2);

            this.sourceLabel.Anchor = AnchorStyles.Left;
            this.sourceLabel.AutoSize = true;
            this.sourceLabel.Text = "Source";
            this.eventLabel.Anchor = AnchorStyles.Left;
            this.eventLabel.AutoSize = true;
            this.eventLabel.Text = "Event";
            this.methodLabel.Anchor = AnchorStyles.Left;
            this.methodLabel.AutoSize = true;
            this.methodLabel.Text = "Method";
            this.parametersLabel.Anchor = AnchorStyles.Left;
            this.parametersLabel.AutoSize = true;
            this.parametersLabel.Text = "Method arguments";

            this.source.Dock = DockStyle.Top;
            this.source.DropDownStyle = ComboBoxStyle.DropDownList;
            this.eventPicker.Dock = DockStyle.Top;
            this.eventPicker.DropDownStyle = ComboBoxStyle.DropDownList;
            this.method.Dock = DockStyle.Top;
            this.method.DropDownStyle = ComboBoxStyle.DropDownList;

            this.argumentViewport.AutoScroll = true;
            this.argumentViewport.Dock = DockStyle.Fill;
            this.argumentViewport.Controls.Add(this.parameters);
            this.parameters.AutoSize = true;
            this.parameters.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.parameters.Dock = DockStyle.Top;
            this.parameters.ColumnCount = 3;
            this.parameters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
            this.parameters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            this.parameters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
            this.parameters.GrowStyle = TableLayoutPanelGrowStyle.AddRows;
            this.applyButton.Anchor = AnchorStyles.Left;
            this.applyButton.AutoSize = true;
            this.applyButton.Text = "Add or update";

            this.actions.AutoSize = true;
            this.actions.Dock = DockStyle.Fill;
            this.actions.FlowDirection = FlowDirection.RightToLeft;
            this.actions.WrapContents = false;
            this.actions.Controls.Add(this.cancelButton);
            this.actions.Controls.Add(this.saveButton);
            this.cancelButton.AutoSize = true;
            this.cancelButton.DialogResult = DialogResult.Cancel;
            this.cancelButton.Text = "Cancel";
            this.saveButton.AutoSize = true;
            this.saveButton.Text = "Save and close";

            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.CancelButton = this.cancelButton;
            this.ClientSize = new Size(800, 490);
            this.Controls.Add(this.layout);
            this.MinimumSize = new Size(720, 440);
            this.Name = "BindingEditor";
            this.StartPosition = FormStartPosition.CenterParent;
            this.ShowInTaskbar = false;
            this.Text = "Event Bindings";
            this.ResumeLayout(false);
        }
    }
}
