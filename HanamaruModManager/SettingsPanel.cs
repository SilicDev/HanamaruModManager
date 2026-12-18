using HanamaruModManager.Properties;

namespace HanamaruModManager
{
    public partial class SettingsPanel : UserControl
    {
        public SettingsPanel()
        {
            InitializeComponent();
        }

        private void UpdateData()
        {
            gameDirectoryTextBox.Text = MainWindow.Game?.GamePath;
            modUpdateToggle.Checked = Settings.Default.CheckModUpdates;
            modloaderUpdateToggle.Checked = Settings.Default.CheckModLoaderUpdates;
            modmanagerUpdateToggle.Checked = Settings.Default.CheckUpdates;
            if (MainWindow.Game?.IsModLoaderEnabled() ?? false)
                modLoaderToggle.Text = "Disable Modloader";
            else
                modLoaderToggle.Text = "Enable Modloader";
        }

        private void gameDirectoryButton_Click(object sender, EventArgs e)
        {
            if (MainWindow.Game is null)
                return;
            DialogResult res = folderBrowser.ShowDialog();
            if (res != DialogResult.Cancel)
            {
                string game_path = folderBrowser.SelectedPath;
                bool valid = false;
                try
                {
                    valid = MainWindow.Game.ValidateGamePath(game_path);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (!valid)
                {
                    MessageBox.Show("Selected path was not valid", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                Console.WriteLine($"Setting game path to {game_path}");
                MainWindow.Game.GamePath = game_path;
                gameDirectoryTextBox.Text = MainWindow.Game.GamePath;
            }
        }

        private void modLoaderToggle_Click(object sender, EventArgs e)
        {
            if (MainWindow.Game is null)
                return;
            MainWindow.Game.ToggleModLoader(!MainWindow.Game.IsModLoaderEnabled());
            if (MainWindow.Game?.IsModLoaderEnabled() ?? false)
                modLoaderToggle.Text = "Disable Modloader";
            else
                modLoaderToggle.Text = "Enable Modloader";
        }

        private void uninstallButton_Click(object sender, EventArgs e)
        {
            DialogResult res = MessageBox.Show("This will remove all files of the modloader. (Mods won't be removed)\nAre you sure?", "", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
            {
                MainWindow.Game?.UninstallModLoader();
                Application.Exit();
            }
        }

        private void gamehealthButton_Click(object sender, EventArgs e)
        {
            if (MainWindow.Game?.CheckGameHealth() ?? false)
            {
                MessageBox.Show("Game passed the health check.");
            }
            else
            {
                MessageBox.Show("Game is corrupted. Please verify the game integrity with Steam.");
            }
        }

        private void updateButton_Click(object sender, EventArgs e)
        {
            MainWindow.CheckModLoaderUpdate();
            MainWindow.CheckModUpdates();
        }

        private void modUpdateToggle_CheckedChanged(object sender, EventArgs e)
        {
            Settings.Default.CheckModUpdates = modUpdateToggle.Checked;
        }

        private void modloaderUpdateToggle_CheckedChanged(object sender, EventArgs e)
        {
            Settings.Default.CheckModLoaderUpdates = modloaderUpdateToggle.Checked;
        }

        private void modmanagerUpdateToggle_CheckedChanged(object sender, EventArgs e)
        {
            Settings.Default.CheckUpdates = modloaderUpdateToggle.Checked;
        }

        private void aboutButton_Click(object sender, EventArgs e)
        {
            new AboutDialog().ShowDialog();
        }

        private void openDirectoryButton_Click(object sender, EventArgs e)
        {
            MainWindow.Game?.OpenGameFolder();
        }

        private void SettingsPanel_VisibleChanged(object sender, EventArgs e)
        {
            UpdateData();
        }
    }
}
