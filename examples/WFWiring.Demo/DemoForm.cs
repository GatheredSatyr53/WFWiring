using System;
using System.Windows.Forms;

namespace WFWiring.Demo
{
    public partial class DemoForm : Form
    {
        public DemoForm()
        {
            InitializeComponent();
        }

        private void Report(string action, EventArgs details)
        {
            result.Text = action + " (" + details.GetType().Name + ")";
        }

        private void ClearResult()
        {
            result.Text = "Ready";
        }

        private string ReadCurrentText() => textBox1.Text;

        private Func<string> CurrentTextSupplier => ReadCurrentText;

        private void FieldTextChanged(string newText)
        {
            result.Text = "TextChanged (" + newText + ")";
        }
    }
}
