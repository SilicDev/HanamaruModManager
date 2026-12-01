namespace HanamaruModManager
{
    public partial class GamePathSelect : Form
    {
        public GamePathSelect()
        {
            InitializeComponent();
            this.Icon = Properties.Resources.ApplicationIcon;
        }

        private void fileDialogButton_Click(object sender, EventArgs e)
        {
            DialogResult res = this.folderBrowser.ShowDialog();
            if (res == DialogResult.OK)
            {
                this.gamePathInput.Text = this.folderBrowser.SelectedPath;
            }
        }

        private void confirmButton_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
