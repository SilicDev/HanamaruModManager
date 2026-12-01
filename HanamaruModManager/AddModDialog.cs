namespace HanamaruModManager
{
    public partial class AddModDialog : Form
    {
        public enum ModSource
        {
            CREATE,
            FOLDER,
            ARCHIVE,
            URL
        }

        public ModSource modSource = ModSource.ARCHIVE;

        public AddModDialog()
        {
            InitializeComponent();
            this.Icon = Properties.Resources.ApplicationIcon;
        }

        private void createModBox_CheckedChanged(object sender, EventArgs e)
        {
            if (createModBox.Checked)
            {
                modSource = ModSource.CREATE;
                folderBox.Checked = false;
                archiveBox.Checked = false;
                urlBox.Checked = false;
            }
        }

        private void folderBox_CheckedChanged(object sender, EventArgs e)
        {
            if (folderBox.Checked)
            {
                modSource = ModSource.FOLDER;
                createModBox.Checked = false;
                archiveBox.Checked = false;
                urlBox.Checked = false;
            }
        }

        private void archiveBox_CheckedChanged(object sender, EventArgs e)
        {
            if (archiveBox.Checked)
            {
                modSource = ModSource.ARCHIVE;
                createModBox.Checked = false;
                folderBox.Checked = false;
                urlBox.Checked = false;
            }
        }

        private void urlBox_CheckedChanged(object sender, EventArgs e)
        {
            if (urlBox.Checked)
            {
                modSource = ModSource.URL;
                createModBox.Checked = false;
                folderBox.Checked = false;
                archiveBox.Checked = false;
            }
        }

        private void createModBox_Click(object sender, EventArgs e)
        {
            if (!createModBox.Checked)
            {
                createModBox.Checked = true;
            }
        }

        private void folderBox_Click(object sender, EventArgs e)
        {
            if (!folderBox.Checked)
            {
                folderBox.Checked = true;
            }
        }

        private void archiveBox_Click(object sender, EventArgs e)
        {
            if (!archiveBox.Checked)
            {
                archiveBox.Checked = true;
            }
        }

        private void urlBox_Click(object sender, EventArgs e)
        {
            if (!urlBox.Checked)
            {
                urlBox.Checked = true;
            }
        }

        private void okButton_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
