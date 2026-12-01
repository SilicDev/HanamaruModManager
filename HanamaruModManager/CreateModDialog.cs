using HanamaruModManager.Util;
using System.Text.RegularExpressions;

namespace HanamaruModManager
{
    public partial class CreateModDialog : Form
    {
        internal readonly IniFile modConfig = new();
        private readonly Regex rValidID = new("^[a-zA-Z0-9]*$");
        private bool ModNameValid => modNameBox.Text != string.Empty;
        private bool ModAuthorValid => modAuthorBox.Text != string.Empty;
        private bool ModIDValid => modIDBox.Text == string.Empty || rValidID.IsMatch(modIDBox.Text);

        public CreateModDialog()
        {
            InitializeComponent();
            this.Icon = Properties.Resources.ApplicationIcon;
        }

        private void createButton_Click(object sender, EventArgs e)
        {
            if (!ModNameValid)
            {
                MessageBox.Show("Mod name has to be set to a valid name.");
                return;
            }
            if (!ModAuthorValid)
            {
                MessageBox.Show("Mod author has to be set to a valid name.");
                return;
            }
            if (!ModIDValid)
            {
                MessageBox.Show("Mod ID has to be set to a valid identifier.");
                return;
            }
            this.DialogResult = DialogResult.OK;
            modConfig.SetString("", "Version", "0.0.0");
            Close();
        }

        private void modNameBox_TextChanged(object sender, EventArgs e)
        {
            modNameLabel.ForeColor = ModNameValid ? SystemColors.ControlText: Color.IndianRed;
            modConfig.SetString("", "Name", modNameBox.Text);
        }

        private void modAuthorBox_TextChanged(object sender, EventArgs e)
        {
            modAuthorLabel.ForeColor = ModAuthorValid ? SystemColors.ControlText : Color.IndianRed;
            modConfig.SetString("", "Author", modAuthorBox.Text);
        }

        private void modIDBox_TextChanged(object sender, EventArgs e)
        {
            modIDLabel.ForeColor = ModIDValid ? SystemColors.ControlText : Color.IndianRed;
            modConfig.SetString("", "ID", modIDBox.Text);
        }

        private void modDescriptionBox_TextChanged(object sender, EventArgs e)
        {
            modConfig.SetString("", "Description", modDescriptionBox.Text);
        }
    }
}
