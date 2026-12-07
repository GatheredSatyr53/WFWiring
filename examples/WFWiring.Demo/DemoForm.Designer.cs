namespace WFWiring.Demo
{
    partial class DemoForm
    {
        private System.ComponentModel.IContainer components;
        private System.Windows.Forms.Button runButton;
        private System.Windows.Forms.Button clearButton;
        private System.Windows.Forms.Label result;
        private WFWiring.WinForms.EventBindingComponent eventBindings;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                components?.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            runButton = new System.Windows.Forms.Button();
            clearButton = new System.Windows.Forms.Button();
            result = new System.Windows.Forms.Label();
            eventBindings = new WFWiring.WinForms.EventBindingComponent(components);
            tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            textBox1 = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)eventBindings).BeginInit();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // runButton
            // 
            runButton.Location = new System.Drawing.Point(104, 3);
            runButton.Name = "runButton";
            runButton.Size = new System.Drawing.Size(96, 78);
            runButton.TabIndex = 0;
            runButton.Text = "Run";
            // 
            // clearButton
            // 
            clearButton.Location = new System.Drawing.Point(104, 87);
            clearButton.Name = "clearButton";
            clearButton.Size = new System.Drawing.Size(96, 79);
            clearButton.TabIndex = 1;
            clearButton.Text = "Clear";
            // 
            // result
            // 
            result.AutoSize = true;
            result.Dock = System.Windows.Forms.DockStyle.Fill;
            result.Location = new System.Drawing.Point(6, 90);
            result.Margin = new System.Windows.Forms.Padding(6);
            result.Name = "result";
            result.Size = new System.Drawing.Size(89, 73);
            result.TabIndex = 2;
            result.Text = "Ready";
            result.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // eventBindings
            // 
            eventBindings.Owner = this;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(clearButton, 1, 1);
            tableLayoutPanel1.Controls.Add(runButton, 1, 0);
            tableLayoutPanel1.Controls.Add(result, 0, 1);
            tableLayoutPanel1.Controls.Add(textBox1, 0, 0);
            tableLayoutPanel1.GrowStyle = System.Windows.Forms.TableLayoutPanelGrowStyle.FixedSize;
            tableLayoutPanel1.Location = new System.Drawing.Point(12, 12);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new System.Drawing.Size(203, 169);
            tableLayoutPanel1.TabIndex = 3;
            // 
            // textBox1
            // 
            textBox1.Location = new System.Drawing.Point(3, 3);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new System.Drawing.Size(95, 78);
            textBox1.TabIndex = 3;
            // 
            // DemoForm
            // 
            ClientSize = new System.Drawing.Size(227, 193);
            Controls.Add(tableLayoutPanel1);
            Name = "DemoForm";
            Text = "WFWiring";
            ((System.ComponentModel.ISupportInitialize)eventBindings).EndInit();
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ResumeLayout(false);
        }

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TextBox textBox1;
    }
}
