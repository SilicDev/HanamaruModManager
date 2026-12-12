using HanamaruModManager.ModManager;
using HanamaruModManager.Properties;
using HanamaruModManager.Util;
using HanamaruModManager.YohaneBID;
using System.Diagnostics;
using System.IO.Compression;
using System.Reflection;

namespace HanamaruModManager
{
    public partial class MainWindow : Form
    {

        private static Game? game;
        public static Game? Game
        {
            get
            {
                return game;
            }
            private set
            {
                game = value;
                GameChanged?.Invoke(null, EventArgs.Empty);
            }
        }

        private static readonly Icon ModErrorIcon = new(Resources.ModErrorIcon, 16, 16);

        private static event EventHandler? GameChanged;

        public MainWindow()
        {
            InitializeComponent();
            var version = FileVersionInfo.GetVersionInfo(Assembly.GetExecutingAssembly().Location);
#if DEBUG
            if (version.ProductVersion != null)
                this.Text = $"Hanamaru Mod Manager v{version.ProductVersion[..(version.ProductVersion.LastIndexOf('+') + 8)]}";
            else
                this.Text = $"Hanamaru Mod Manager v{version.FileVersion}";
#else
            this.Text = $"Hanamaru Mod Manager v{version.FileVersion}";
#endif
            this.Icon = Resources.ApplicationIcon;

            GameChanged += OnGameChanged;

        }

        private bool SelectGamePath(string path)
        {
            if (Game is null)
                return false;
            var game_path_select = new GamePathSelect();
            game_path_select.gamePathInput.Text = path;
            DialogResult res = game_path_select.ShowDialog();
            if (res != DialogResult.Cancel)
            {
                string game_path = game_path_select.gamePathInput.Text;
                try
                {
                    bool valid = Game.ValidateGamePath(game_path);
                    if (!valid)
                    {
                        return false;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
                Console.WriteLine($"Setting game path to {game_path}");
                Game.GamePath = game_path;
                return true;
            }
            return false;
        }

        private void SaveSettings()
        {
            Game?.SaveSettings();
            Settings.Default.Save();
        }

        private void OnGameChanged(object? sender, EventArgs e)
        {
            if (Game is null)
                throw new InvalidDataException($"{nameof(MainWindow)}.{nameof(Game)} was unexpectedly null!");
            bool valid_game = false;
            try
            {
                valid_game = Game.ValidateGamePath(Game.GamePath);
            }
            catch { }
            if (!valid_game)
            {
                Console.WriteLine("Couldn't find game path. Attempting to find the game automatically");
                var path = Game.LocateGame() ?? string.Empty;
                // Confirm game path
                bool path_selected = SelectGamePath(path);
                if (!path_selected)
                    return;
            }
            Game.ModListChanged += (s, a) =>
            {
                BuildModList();
            };
            if (!Game.IsGameModded())
            {
                DialogResult res = MessageBox.Show("Unmodded install detected. Download and install the modloader?", "", MessageBoxButtons.YesNo);
                switch (res)
                {
                    case DialogResult.No:
                        MessageBox.Show("The mod manager won't work without the mod loader.", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        break;
                    case DialogResult.Yes:
                        Game.InstallModLoader();
                        break;
                }
            }
            if (!Game.IsGameModded())
            {
                return;
            }
            if (Settings.Default.CheckModLoaderUpdates)
            {
                CheckModLoaderUpdate();
            }
            Game.Setup();
            Game.LoadPatches();
            patchList.Items.Clear();
            foreach (var patch in Game.Patches)
            {
                patchList.Items.Add(patch, patch.Enabled);
            }
            debugConsoleToggle.Checked = Game.LogToConsole;
            debugFileToggle.Checked = Game.LogToFile;
            crashReportToggle.Checked = Game.CreateCrashReports;
            LoadModDefinitions();
            if (Settings.Default.CheckModUpdates)
            {
                CheckModUpdates();
            }
            return;
        }

        public static void CheckModLoaderUpdate()
        {
            try
            {
                if (Game?.CheckModLoaderUpdate(out ReleaseInfo? info) ?? false)
                {
                    DialogResult res = MessageBox.Show($"Update for mod loader available.\n\n{info?.Name}\n\n{info?.Description}", "", MessageBoxButtons.YesNo);
                    if (res == DialogResult.Yes)
                    {
                        try
                        {
                            Game.UpdateModLoader();
                        }
                        catch (HttpRequestException he)
                        {
                            MessageBox.Show($"Failed to download mod loader update. Http Response Code: {he.StatusCode}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Error during Mod Loader Update\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
#if DEBUG
                MessageBox.Show($"Error during Check Mod Loader Update\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
#endif
            }
        }

        public static void CheckModUpdates()
        {
            var mods = new List<Mod>(Game?.Mods ?? []);
            foreach (var mod in mods)
            {
                try
                {
                    var info = mod.GetLatestReleaseInfo();
                    if (info is ReleaseInfo release)
                    {
                        if (mod.Version < release.Version)
                        {
                            DialogResult res = MessageBox.Show(release.Description, $"Mod update: {mod.Name} {release.Name}", MessageBoxButtons.YesNo);
                            if (res == DialogResult.Yes)
                            {
                                try
                                {
                                    Game?.UpdateMod(mod, release);
                                }
                                catch (HttpRequestException he)
                                {
                                    MessageBox.Show($"Failed to download mod update. Http Response Code: {he.StatusCode}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                                catch (Exception ex)
                                {
                                    MessageBox.Show($"Error during Mod Update\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
#if DEBUG
                    MessageBox.Show($"Error during Check Mod Update\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
#endif
                }
            }
        }

        public static void CheckUpdates()
        {
#if DEBUG
            // Don't update while debugging/working on newer versions
            return;
#endif
            try
            {
                var info = Github.GetLatestRelease("SilicDev/HanamaruModManager");
                if (info is Github.GithubRelease release)
                {
                    var version = FileVersionInfo.GetVersionInfo(Assembly.GetExecutingAssembly().Location);
                    if (new Version(version.FileVersion ?? "0.0.0") < release.Version)
                    {
                        DialogResult res = MessageBox.Show(release.Description, $"Mod Manager update: {release.Name}", MessageBoxButtons.YesNo);
                        if (res == DialogResult.Yes)
                        {
                            try
                            {
                                using var stream = Github.DownloadReleaseArtifact("SilicDev/HanamaruModManager", release.TagName, "HanamaruModManager.zip");
                                using var archive = new ZipArchive(stream, ZipArchiveMode.Read);
                                string temp = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? ".", "temp");
                                Directory.CreateDirectory(temp);
                                archive.ExtractToDirectorySafe(temp, 8L * 1024 * 1024, 256, 2L * 1024 * 1024);
                                File.WriteAllBytes(Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? ".", "update.bat"), Resources.updateScript);
                                Process.Start(new ProcessStartInfo()
                                {
                                    FileName = "update.bat",
                                    WorkingDirectory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location),
                                    UseShellExecute = true,
                                });
                                Application.Exit();
                            }
                            catch (HttpRequestException he)
                            {
                                MessageBox.Show($"Failed to download mod manager update. Http Response Code: {he.StatusCode}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show($"Error during Mod Manager Update\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
#if DEBUG
                MessageBox.Show($"Error during Check Mod Manager Update\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
#endif
            }
        }

        private static void LoadModDefinitions()
        {
            if (Game is null)
                return;
            Game.LoadModDefinitions();
        }

        private static void InstallModFromArchive(ZipArchive archive, string file)
        {
            bool valid;
            try
            {
                valid = Game?.ValidateModArchive(archive, file) ?? false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "", MessageBoxButtons.OK);
                return;
            }
            if (valid)
            {
                string? path = Game?.GetInstallPathForMod(archive, file);
                if (path != null && Directory.Exists(path))
                {
                    DialogResult res = MessageBox.Show($"Mod at path \"{path}\" already exists.\nOverwrite existing mod?", "", MessageBoxButtons.YesNo);
                    if (res == DialogResult.No)
                    {
                        return;
                    }
                }
                Game?.InstallModFromArchive(archive, file);
                LoadModDefinitions();
            }
        }

        private void InstallModFromURL(string url)
        {
            using var client = new HttpClient();
            try
            {
                var content = client.GetStreamAsync(url).Result;
                if (Path.GetExtension(url) == ".zip")
                {
                    try
                    {
                        // decompress and attempt install
                        using ZipArchive archive = new(content, ZipArchiveMode.Read);
                        InstallModFromArchive(archive, url);
                        return;
                    }
                    catch (Exception e) when (e is InvalidDataException || e is IOException)
                    {
                        MessageBox.Show($"Couldn't open zip archive at '{url}'");
                        return;
                    }
                }
                MessageBox.Show($"'{url}' was not a recognized archive.");
            }
            catch (InvalidOperationException)
            {
                MessageBox.Show($"'{url}' is not a valid URI.");
            }
        }

        private void InstallModFromArchive(string file)
        {
            if (Path.GetExtension(file) == ".zip")
            {
                try
                {
                    // decompress and attempt install
                    using FileStream filestream = new(file, FileMode.Open);
                    using ZipArchive archive = new(filestream, ZipArchiveMode.Read);
                    InstallModFromArchive(archive, file);
                    return;
                }
                catch (Exception e) when (e is InvalidDataException || e is IOException)
                {
                    MessageBox.Show($"Couldn't open zip archive {file}");
                    return;
                }
            }
            MessageBox.Show($"{file} was not a recognized archive.");
        }

        private void InstallModFromDirectory(string modDir)
        {
            if (Game is null)
                return;
            // attempt install
            bool valid;
            try
            {
                valid = Game.ValidateModDirectory(modDir);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "", MessageBoxButtons.OK);
                return;
            }
            if (valid)
            {
                try
                {
                    IniFile ini = IniFile.Open(Path.Combine(modDir, "mod.ini"));
                    string mod_name = ini.GetString("", "Name", "");
                    if (Directory.Exists(Path.Combine(Game.ModsPath, mod_name)))
                    {
                        DialogResult res = MessageBox.Show($"Mod with name \"{mod_name}\" already exists.\nOverwrite existing mod?", "", MessageBoxButtons.YesNo);
                        if (res == DialogResult.No)
                        {
                            return;
                        }
                    }
                    FileSystem.CopyDirectory(modDir, Path.Combine(Game.ModsPath, mod_name));
                    LoadModDefinitions();
                }
                catch
                {
                    return;
                }
            }
        }

        private void BuildModList()
        {
            modList.Rows.Clear();
            IReadOnlyList<Mod> mods = Game?.Mods ?? [];
            for (int i = 0; i < mods.Count; i++)
            {
                Mod? mod = mods[i];
                if (mod.Enabled)
                {
                    bool any_missing = false;
                    mod.LoadErrors.Clear();
                    foreach (var dep in mod.Dependencies)
                    {
                        bool found = false;
                        for (int j = 0; j < i; j++)
                        {
                            if (mods[j].ID == dep.ID)
                            {
                                found = true;
                                var passed = dep.TestDependency(mods[j], out var error);
                                if (!passed)
                                    mod.LoadErrors.Add(error);
                                break;
                            }
                        }
                        if (!found)
                        {
                            any_missing = true;
                            mod.LoadErrors.Add($"Couldn't find mod to match dependency {dep.ID}.");
                        }
                    }
                    if (any_missing)
                        mod.LoadErrors.Add($"Make sure all dependencies are loaded before this mod.");
                }
                modList.Rows.Add([mod.Directory, mod.LoadErrors.Count == 0 ? Resources.ModNoErrorIcon : ModErrorIcon, mod.Enabled, mod.Name, mod.Author, mod.Version]);
                if (mod.LoadErrors.Count != 0)
                    modList.Rows[^1].Cells[1].ToolTipText = mod.LoadErrors.Aggregate((s1, s2) => $"{s1}\n{s2}");
            }
        }

        private void MainWindow_Shown(object sender, EventArgs e)
        {
            if (Settings.Default.CheckUpdates)
                CheckUpdates();
            Game ??= new YohaneBIDGame();
        }

        private void MainWindow_FormClosed(object sender, FormClosedEventArgs e)
        {

        }

        private void MainWindow_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data is not null && e.Data.GetDataPresent(DataFormats.FileDrop)) e.Effect = DragDropEffects.Copy;
        }

        private void MainWindow_DragDrop(object sender, DragEventArgs e)
        {
            if (e.Data is null)
                return;
            string[] files = (string[])(e.Data.GetData(DataFormats.FileDrop) ?? Array.Empty<string>());
            foreach (string file in files)
            {
                if (Path.GetExtension(file) == ".zip")
                {
                    InstallModFromArchive(file);
                }
                else if (Directory.Exists(file))
                {
                    InstallModFromDirectory(file);
                }
            }
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            SaveSettings();
        }

        private void playButton_Click(object sender, EventArgs e)
        {
            if (Game is null)
                return;
            SaveSettings();
            Game.RunGame();
        }

        private void debugConsoleToggle_CheckedChanged(object sender, EventArgs e)
        {
            if (Game is null) return;
            Game.LogToConsole = debugConsoleToggle.Checked;
        }

        private void debugFileToggle_CheckedChanged(object sender, EventArgs e)
        {
            if (Game is null) return;
            Game.LogToFile = debugFileToggle.Checked;
        }

        private void crashReportToggle_CheckedChanged(object sender, EventArgs e)
        {
            if (Game is null) return;
            Game.CreateCrashReports = crashReportToggle.Checked;
        }

        private void patchList_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            Patch? patch = Game?.Patches[e.Index];
            if (patch != null)
                patch.Enabled = (e.NewValue == CheckState.Checked);
        }

        private void patchList_MouseMove(object sender, MouseEventArgs e)
        {
            Point point = patchList.PointToClient(Cursor.Position);
            int index = patchList.IndexFromPoint(point);
            if (index < 0)
                return;
            Patch? patch = Game?.Patches[index];
            if (patch != null)
            {
                authorLabel.Text = patch.Author;
                descriptionLabel.Text = patch.Description;
            }
        }

        private void refreshButton_Click(object sender, EventArgs e)
        {
            LoadModDefinitions();
        }

        private void configureButton_Click(object sender, EventArgs e)
        {
            if (modList.SelectedRows.Count == 0)
                return;
            string value = ((string?)modList.SelectedRows[0].Cells[0].Value) ?? "";
            Mod? mod = Game?.Mods.Find(m => m.Directory == value);
            if (mod != null)
            {
                new ConfigureModDialog(mod).ShowDialog();
            }
        }

        private void addModButton_Click(object sender, EventArgs e)
        {
            if (Game is null)
                return;
            var add_dialog = new AddModDialog();
            DialogResult res = add_dialog.ShowDialog();
            if (res == DialogResult.OK)
            {
                bool selected;
                switch (add_dialog.modSource)
                {
                    case AddModDialog.ModSource.CREATE:
                        var createDialog = new FolderBrowserDialog();
                        selected = createDialog.ShowDialog() == DialogResult.OK;
                        if (selected)
                        {
                            if (Directory.GetFiles(createDialog.SelectedPath).Length != 0)
                            {
                                MessageBox.Show("Selected directory is not empty!");
                                return;
                            }
                            var createModDialog = new CreateModDialog();
                            if (DialogResult.OK == createModDialog.ShowDialog())
                            {
                                Game?.CreateMod(createDialog.SelectedPath, createModDialog.modConfig);
                                Process.Start(new ProcessStartInfo()
                                {
                                    FileName = $"{createDialog.SelectedPath}\\",
                                    UseShellExecute = true,
                                    Verb = "explore"
                                });
                            }
                        }
                        break;
                    case AddModDialog.ModSource.FOLDER:
                        var folderDialog = new FolderBrowserDialog
                        {
                            Multiselect = true
                        };
                        selected = folderDialog.ShowDialog() == DialogResult.OK;
                        if (selected)
                            foreach (var mod in folderDialog.SelectedPaths)
                                InstallModFromDirectory(mod);
                        break;
                    case AddModDialog.ModSource.ARCHIVE:
                        var fileDialog = new OpenFileDialog
                        {
                            Multiselect = true,
                            Filter = "Zip Archive (*.zip)|*.zip|All files (*.*)|*.*"
                        };
                        selected = fileDialog.ShowDialog() == DialogResult.OK;
                        if (selected)
                            foreach (var mod in fileDialog.FileNames)
                                InstallModFromArchive(mod);
                        break;
                    case AddModDialog.ModSource.URL:
                        var textInput = new TextInputDialog("Enter Mod URL", "Enter mod url");
                        selected = textInput.ShowDialog() == DialogResult.OK;
                        if (selected)
                            InstallModFromURL(textInput.EnteredText);
                        break;
                }
            }
        }

        private void modList_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            var row = modList.Rows[e.RowIndex];
            if (e.ColumnIndex == 2)
            {
                row.Cells[2].Value = !(bool)(row.Cells[2].Value ?? false);
                Mod? mod = Game?.Mods.Find(m => m.Directory == ((string?)row.Cells[0].Value ?? ""));
                if (mod != null)
                    mod.Enabled = (bool)(row.Cells[2].Value ?? false);
            }
            row.Selected = true;
            configureButton.Enabled = true;
        }

        private void toTopButton_Click(object sender, EventArgs e)
        {
            if (Game == null)
                return;
            if (modList.SelectedRows.Count == 0)
                return;
            string value = ((string?)modList.SelectedRows[0].Cells[0].Value) ?? "";
            Mod? mod = Game.Mods.Find(m => m.Directory == value);
            if (mod != null)
            {
                Game.MoveModToPosition(0, mod);
                modList.Rows[0].Selected = true;
            }
        }

        private void moveUpButton_Click(object sender, EventArgs e)
        {
            if (Game == null)
                return;
            if (modList.SelectedRows.Count == 0)
                return;
            string value = ((string?)modList.SelectedRows[0].Cells[0].Value) ?? "";
            Mod? mod = Game.Mods.Find(m => m.Directory == value);
            if (mod != null)
            {
                var index = Game.Mods.IndexOf(mod);
                if (index >= 0 && index != 0)
                {
                    Game.MoveModToPosition(index - 1, mod);
                    modList.Rows[index - 1].Selected = true;
                }
            }
        }

        private void moveDownButton_Click(object sender, EventArgs e)
        {
            if (Game == null)
                return;
            if (modList.SelectedRows.Count == 0)
                return;
            string value = ((string?)modList.SelectedRows[0].Cells[0].Value) ?? "";
            Mod? mod = Game.Mods.Find(m => m.Directory == value);
            if (mod != null)
            {
                var index = Game.Mods.IndexOf(mod);
                if (index >= 0 && index != Game.Mods.Count - 1)
                {
                    Game.MoveModToPosition(index + 1, mod);
                    modList.Rows[index + 1].Selected = true;
                }
            }
        }

        private void toBottomButton_Click(object sender, EventArgs e)
        {
            if (Game == null)
                return;
            if (modList.SelectedRows.Count == 0)
                return;
            string value = ((string?)modList.SelectedRows[0].Cells[0].Value) ?? "";
            Mod? mod = Game.Mods.Find(m => m.Directory == value);
            if (mod != null)
            {
                Game.MoveModToPosition(Game.Mods.Count - 1, mod);
                modList.Rows[^1].Selected = true;
            }
        }
    }
}
