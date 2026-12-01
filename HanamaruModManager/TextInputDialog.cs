namespace HanamaruModManager
{
    public partial class TextInputDialog : Form
    {
        public string EnteredText
        {
            get
            {
                return textInput.Text;
            }
        }

        public TextInputDialog(string title, string hint)
        {
            InitializeComponent();
            this.Text = title;
            hintLabel.Text = hint;
            this.Icon = Properties.Resources.ApplicationIcon;
        }

        private void button_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            Close();
        }
    }
}
