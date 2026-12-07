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
            this.components = new System.ComponentModel.Container();
            this.runButton = new System.Windows.Forms.Button();
            this.clearButton = new System.Windows.Forms.Button();
            this.result = new System.Windows.Forms.Label();
            this.eventBindings = new WFWiring.WinForms.EventBindingComponent(this.components);
            ((System.ComponentModel.ISupportInitialize)this.eventBindings).BeginInit();
            this.SuspendLayout();
            this.runButton.Location = new System.Drawing.Point(16, 16);
            this.runButton.Name = "runButton";
            this.runButton.Text = "Run";
            this.clearButton.Location = new System.Drawing.Point(100, 16);
            this.clearButton.Name = "clearButton";
            this.clearButton.Text = "Clear";
            this.result.AutoSize = true;
            this.result.Location = new System.Drawing.Point(16, 56);
            this.result.Name = "result";
            this.result.Text = "Ready";
            this.eventBindings.Owner = this;
            this.ClientSize = new System.Drawing.Size(320, 100);
            this.Controls.Add(this.runButton);
            this.Controls.Add(this.clearButton);
            this.Controls.Add(this.result);
            this.Name = "DemoForm";
            this.Text = "WFWiring";
            ((System.ComponentModel.ISupportInitialize)this.eventBindings).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
