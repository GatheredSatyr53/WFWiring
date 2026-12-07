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
        private Button cancelButton;

        private void InitializeComponent()
        {
            this.layout = new System.Windows.Forms.TableLayoutPanel();
            this.bindingListLayout = new System.Windows.Forms.TableLayoutPanel();
            this.existing = new System.Windows.Forms.ListBox();
            this.listActions = new System.Windows.Forms.FlowLayoutPanel();
            this.newButton = new System.Windows.Forms.Button();
            this.removeButton = new System.Windows.Forms.Button();
            this.fields = new System.Windows.Forms.TableLayoutPanel();
            this.sourceLabel = new System.Windows.Forms.Label();
            this.source = new System.Windows.Forms.ComboBox();
            this.eventLabel = new System.Windows.Forms.Label();
            this.eventPicker = new System.Windows.Forms.ComboBox();
            this.methodLabel = new System.Windows.Forms.Label();
            this.method = new System.Windows.Forms.ComboBox();
            this.parametersLabel = new System.Windows.Forms.Label();
            this.argumentViewport = new System.Windows.Forms.Panel();
            this.parameters = new System.Windows.Forms.TableLayoutPanel();
            this.actions = new System.Windows.Forms.FlowLayoutPanel();
            this.cancelButton = new System.Windows.Forms.Button();
            this.applyButton = new System.Windows.Forms.Button();
            this.layout.SuspendLayout();
            this.bindingListLayout.SuspendLayout();
            this.listActions.SuspendLayout();
            this.fields.SuspendLayout();
            this.argumentViewport.SuspendLayout();
            this.actions.SuspendLayout();
            this.SuspendLayout();
            // 
            // layout
            // 
            this.layout.ColumnCount = 2;
            this.layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 250F));
            this.layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layout.Controls.Add(this.bindingListLayout, 0, 0);
            this.layout.Controls.Add(this.fields, 1, 0);
            this.layout.Controls.Add(this.actions, 0, 1);
            this.layout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layout.Location = new System.Drawing.Point(0, 0);
            this.layout.Name = "layout";
            this.layout.Padding = new System.Windows.Forms.Padding(12);
            this.layout.RowCount = 2;
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.layout.Size = new System.Drawing.Size(800, 490);
            this.layout.TabIndex = 0;
            // 
            // bindingListLayout
            // 
            this.bindingListLayout.ColumnCount = 1;
            this.bindingListLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.bindingListLayout.Controls.Add(this.existing, 0, 0);
            this.bindingListLayout.Controls.Add(this.listActions, 0, 1);
            this.bindingListLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bindingListLayout.Location = new System.Drawing.Point(15, 15);
            this.bindingListLayout.Name = "bindingListLayout";
            this.bindingListLayout.RowCount = 2;
            this.bindingListLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.bindingListLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.bindingListLayout.Size = new System.Drawing.Size(244, 425);
            this.bindingListLayout.TabIndex = 0;
            // 
            // existing
            // 
            this.existing.Dock = System.Windows.Forms.DockStyle.Fill;
            this.existing.Location = new System.Drawing.Point(3, 3);
            this.existing.Name = "existing";
            this.existing.Size = new System.Drawing.Size(238, 384);
            this.existing.TabIndex = 0;
            // 
            // listActions
            // 
            this.listActions.AutoSize = true;
            this.listActions.Controls.Add(this.newButton);
            this.listActions.Controls.Add(this.removeButton);
            this.listActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listActions.Location = new System.Drawing.Point(3, 393);
            this.listActions.Name = "listActions";
            this.listActions.Size = new System.Drawing.Size(238, 29);
            this.listActions.TabIndex = 1;
            this.listActions.WrapContents = false;
            // 
            // newButton
            // 
            this.newButton.AutoSize = true;
            this.newButton.Location = new System.Drawing.Point(3, 3);
            this.newButton.Name = "newButton";
            this.newButton.Size = new System.Drawing.Size(75, 23);
            this.newButton.TabIndex = 0;
            this.newButton.Text = "New";
            // 
            // removeButton
            // 
            this.removeButton.AutoSize = true;
            this.removeButton.Location = new System.Drawing.Point(84, 3);
            this.removeButton.Name = "removeButton";
            this.removeButton.Size = new System.Drawing.Size(75, 23);
            this.removeButton.TabIndex = 1;
            this.removeButton.Text = "Remove";
            // 
            // fields
            // 
            this.fields.ColumnCount = 2;
            this.fields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.fields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.fields.Controls.Add(this.sourceLabel, 0, 0);
            this.fields.Controls.Add(this.source, 1, 0);
            this.fields.Controls.Add(this.eventLabel, 0, 1);
            this.fields.Controls.Add(this.eventPicker, 1, 1);
            this.fields.Controls.Add(this.methodLabel, 0, 2);
            this.fields.Controls.Add(this.method, 1, 2);
            this.fields.Controls.Add(this.parametersLabel, 0, 3);
            this.fields.Controls.Add(this.argumentViewport, 0, 4);
            this.fields.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fields.Location = new System.Drawing.Point(265, 15);
            this.fields.Name = "fields";
            this.fields.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.fields.RowCount = 6;
            this.fields.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.fields.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.fields.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.fields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.fields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.fields.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.fields.Size = new System.Drawing.Size(520, 425);
            this.fields.TabIndex = 1;
            // 
            // sourceLabel
            // 
            this.sourceLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.sourceLabel.AutoSize = true;
            this.sourceLabel.Location = new System.Drawing.Point(15, 7);
            this.sourceLabel.Name = "sourceLabel";
            this.sourceLabel.Size = new System.Drawing.Size(41, 13);
            this.sourceLabel.TabIndex = 0;
            this.sourceLabel.Text = "Source";
            // 
            // source
            // 
            this.source.Dock = System.Windows.Forms.DockStyle.Top;
            this.source.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.source.Location = new System.Drawing.Point(64, 3);
            this.source.Name = "source";
            this.source.Size = new System.Drawing.Size(453, 21);
            this.source.TabIndex = 1;
            // 
            // eventLabel
            // 
            this.eventLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.eventLabel.AutoSize = true;
            this.eventLabel.Location = new System.Drawing.Point(15, 34);
            this.eventLabel.Name = "eventLabel";
            this.eventLabel.Size = new System.Drawing.Size(35, 13);
            this.eventLabel.TabIndex = 2;
            this.eventLabel.Text = "Event";
            // 
            // eventPicker
            // 
            this.eventPicker.Dock = System.Windows.Forms.DockStyle.Top;
            this.eventPicker.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.eventPicker.Location = new System.Drawing.Point(64, 30);
            this.eventPicker.Name = "eventPicker";
            this.eventPicker.Size = new System.Drawing.Size(453, 21);
            this.eventPicker.TabIndex = 3;
            // 
            // methodLabel
            // 
            this.methodLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.methodLabel.AutoSize = true;
            this.methodLabel.Location = new System.Drawing.Point(15, 61);
            this.methodLabel.Name = "methodLabel";
            this.methodLabel.Size = new System.Drawing.Size(43, 13);
            this.methodLabel.TabIndex = 4;
            this.methodLabel.Text = "Method";
            // 
            // method
            // 
            this.method.Dock = System.Windows.Forms.DockStyle.Top;
            this.method.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.method.Location = new System.Drawing.Point(64, 57);
            this.method.Name = "method";
            this.method.Size = new System.Drawing.Size(453, 21);
            this.method.TabIndex = 5;
            // 
            // parametersLabel
            // 
            this.parametersLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.parametersLabel.AutoSize = true;
            this.fields.SetColumnSpan(this.parametersLabel, 2);
            this.parametersLabel.Location = new System.Drawing.Point(15, 87);
            this.parametersLabel.Name = "parametersLabel";
            this.parametersLabel.Size = new System.Drawing.Size(95, 13);
            this.parametersLabel.TabIndex = 6;
            this.parametersLabel.Text = "Method arguments";
            // 
            // argumentViewport
            // 
            this.argumentViewport.AutoScroll = true;
            this.fields.SetColumnSpan(this.argumentViewport, 2);
            this.argumentViewport.Controls.Add(this.parameters);
            this.argumentViewport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.argumentViewport.Location = new System.Drawing.Point(15, 109);
            this.argumentViewport.Name = "argumentViewport";
            this.argumentViewport.Size = new System.Drawing.Size(502, 313);
            this.argumentViewport.TabIndex = 7;
            // 
            // parameters
            // 
            this.parameters.AutoSize = true;
            this.parameters.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.parameters.ColumnCount = 3;
            this.parameters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 34F));
            this.parameters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.parameters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 36F));
            this.parameters.Dock = System.Windows.Forms.DockStyle.Top;
            this.parameters.Location = new System.Drawing.Point(0, 0);
            this.parameters.Name = "parameters";
            this.parameters.Size = new System.Drawing.Size(502, 0);
            this.parameters.TabIndex = 0;
            // 
            // actions
            // 
            this.actions.AutoSize = true;
            this.layout.SetColumnSpan(this.actions, 2);
            this.actions.Controls.Add(this.cancelButton);
            this.actions.Controls.Add(this.applyButton);
            this.actions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.actions.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.actions.Location = new System.Drawing.Point(15, 446);
            this.actions.Name = "actions";
            this.actions.Size = new System.Drawing.Size(770, 29);
            this.actions.TabIndex = 2;
            this.actions.WrapContents = false;
            // 
            // cancelButton
            // 
            this.cancelButton.AutoSize = true;
            this.cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.cancelButton.Location = new System.Drawing.Point(692, 3);
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.Size = new System.Drawing.Size(75, 23);
            this.cancelButton.TabIndex = 0;
            this.cancelButton.Text = "Cancel";
            // 
            // applyButton
            // 
            this.applyButton.AutoSize = true;
            this.applyButton.Location = new System.Drawing.Point(595, 3);
            this.applyButton.Name = "applyButton";
            this.applyButton.Size = new System.Drawing.Size(91, 23);
            this.applyButton.TabIndex = 1;
            this.applyButton.Text = "Apply";
            this.applyButton.Click += new System.EventHandler(this.ApplyButton_Click);
            // 
            // BindingEditor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.cancelButton;
            this.ClientSize = new System.Drawing.Size(800, 490);
            this.Controls.Add(this.layout);
            this.MinimumSize = new System.Drawing.Size(720, 440);
            this.Name = "BindingEditor";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Event Bindings";
            this.layout.ResumeLayout(false);
            this.layout.PerformLayout();
            this.bindingListLayout.ResumeLayout(false);
            this.bindingListLayout.PerformLayout();
            this.listActions.ResumeLayout(false);
            this.listActions.PerformLayout();
            this.fields.ResumeLayout(false);
            this.fields.PerformLayout();
            this.argumentViewport.ResumeLayout(false);
            this.argumentViewport.PerformLayout();
            this.actions.ResumeLayout(false);
            this.actions.PerformLayout();
            this.ResumeLayout(false);

        }
    }
}
