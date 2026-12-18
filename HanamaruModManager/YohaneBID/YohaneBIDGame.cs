using HanamaruModManager.ModManager;
using HanamaruModManager.Properties;
using HanamaruModManager.Util;
using System.Diagnostics;
using System.IO.Compression;

namespace HanamaruModManager.YohaneBID
{
    internal sealed class YohaneBIDGame : Game
    {
        public override string Name => "YOHANE THE PARHELION -BLAZE in the DEEPBLUE-";

        public override string GamePath
        {
            get
            {
                return Settings.Default.GamePath;
            }
            set
            {
                Settings.Default.GamePath = value;
            }
        }

        public override string ModsPath => Path.Combine(GamePath, ".mods");
        public override string ModLoaderPath => Path.Combine(ModsPath, ".modloader");

        public override bool LogToConsole { get => ModLoaderConfig.GetBool("DEBUG", "console"); set => ModLoaderConfig.SetBool("DEBUG", "console", value); }
        public override bool LogToFile { get => ModLoaderConfig.GetBool("DEBUG", "log"); set => ModLoaderConfig.SetBool("DEBUG", "log", value); }
        public override bool CreateCrashReports { get => ModLoaderConfig.GetBool("DEBUG", "crash"); set => ModLoaderConfig.SetBool("DEBUG", "crash", value); }

        private const string DEFAULT_GAME_PATH = "steamapps\\common\\YOHANE THE PARHELION -BLAZE in the DEEPBLUE-\\game.exe";
        private const string GAME_MD5 = "f3130d45e3c85e1d7647c7e774673a4a";
        private const string STEAM_APPID = "2404370";

        private const long ZIP_ARCHIVE_MAX_TOTAL = 1L * 1024 * 1024 * 1024;
        private const int ZIP_ARCHIVE_MAX_FILES = 2048;
        private const long ZIP_ENTRY_MAX_SIZE = 128L * 1024 * 1024;

        private IniFile ModLoaderConfig = new();

        public override string LocateGame()
        {
            string test_path = Path.Combine("C:\\Program Files (x86)\\Steam", DEFAULT_GAME_PATH);
            if (File.Exists(test_path))
            {
                Console.WriteLine("Found game in default steam directory.");
                return Path.GetDirectoryName(test_path) ?? throw new Exception("Path had no directory.");
            }
            else
            {
                Console.WriteLine("Game not found in default steam directory, searching drives.");
                var drives = DriveInfo.GetDrives();
                foreach (var drive in drives)
                {
                    test_path = Path.Combine(drive.Name, "SteamLibrary", DEFAULT_GAME_PATH);
                    if (File.Exists(test_path))
                    {
                        Console.WriteLine($"Found game at {test_path}");
                        return Path.GetDirectoryName(test_path) ?? throw new Exception("Path had no directory.");
                    }
                }
            }
            return string.Empty;
        }

        public override bool ValidateGamePath(string gameFolder)
        {
            var folder = Path.GetFullPath(gameFolder);
            if (gameFolder != folder)
            {
                throw new ArgumentException("Path to game folder must be absolute.");
            }
            if (!Directory.Exists(folder))
            {
                throw new DirectoryNotFoundException($"Game directory '{folder}' does not exist.");
            }
            var game_path = Path.Combine(folder, "game.exe");
            if (!File.Exists(game_path))
            {
                throw new FileNotFoundException($"Game file '{game_path}' does not exist.");
            }
            if (CalculateMD5(game_path) != GAME_MD5)
            {
                throw new InvalidDataException($"Game file '{game_path}' doesn't match the expected hash.");
            }

            return true;
        }

        public override void Setup()
        {
            if (File.Exists(Path.Combine(ModLoaderPath, "config.ini")))
            {
                ModLoaderConfig = IniFile.Open(Path.Combine(ModLoaderPath, "config.ini"));
            }
        }

        public override void SaveSettings()
        {
            if (ActiveMods.Count == 0)
                ModLoaderConfig.SetString("Profile", "active_mods", "");
            else
                ModLoaderConfig.SetString("Profile", "active_mods", ActiveMods.Select(mod => Path.GetFileNameWithoutExtension(mod.Directory) ?? "").Aggregate((s1, s2) => $"{s1},{s2}"));
            ModLoaderConfig.Save(Path.Combine(ModLoaderPath, "config.ini"));
            var patches = new IniFile();
            if (File.Exists(Path.Combine(ModLoaderPath, "patches.ini")))
                patches = IniFile.Open(Path.Combine(ModLoaderPath, "patches.ini"));
            foreach (var pat in Patches)
            {
                if (!patches.HasSection(pat.ID))
                {
                    patches.CreateSection(pat.ID);
                    patches.SetString(pat.ID, "Name", pat.Name);
                    patches.SetString(pat.ID, "Author", pat.Author);
                    patches.SetString(pat.ID, "Description", pat.Description);
                }
                patches.SetBool(pat.ID, "Enabled", pat.Enabled);
            }
            patches.Save(Path.Combine(ModLoaderPath, "patches.ini"));
            var appid_path = Path.Combine(GamePath, "steam_appid.txt");
            if (!File.Exists(appid_path))
                File.WriteAllText(Path.Combine(GamePath, "steam_appid.txt"), STEAM_APPID);
        }

        public override void RunGame()
        {
            // steam://rungameid/2404370
            Process.Start(new ProcessStartInfo
            {
                FileName = Path.Combine(GamePath, "game.exe"),
                WorkingDirectory = GamePath
            });
        }

        public override void OpenGameFolder()
        {
            Process.Start(new ProcessStartInfo()
            {
                FileName = $"{GamePath}\\",
                UseShellExecute = true,
                Verb = "explore"
            });
        }

        public override bool IsGameModded()
        {
            return Directory.Exists(ModsPath)
                && File.Exists(Path.Combine(ModLoaderPath, "YohaneBIDModLoader.dll"))
                && File.Exists(Path.Combine(ModLoaderPath, "modloader.ini"));
        }

        public override bool CheckGameHealth()
        {
            if (CalculateMD5(Path.Combine(GamePath, "game.exe")) != GAME_MD5)
            {
                // Game md5 doesn't match expected hash. Please verify the integrity with Steam.
                return false;
            }
            var files = Directory.EnumerateFiles(Path.Combine(GamePath, "Data"), "*", SearchOption.AllDirectories);
            var count = files.Count();
            if (count < 1070)
            {
                // Game data directory is missing files. Please verify the integrity with Steam.
                return false;
            }
            // Game passed the health check.
            return true;
        }

        public override void InstallModLoader()
        {
            Directory.CreateDirectory(ModLoaderPath);
            DownloadModLoader();
            ModLoaderConfig.CreateSection("DEBUG");
            ModLoaderConfig.SetBool("DEBUG", "console", true);
            ModLoaderConfig.SetBool("DEBUG", "log", true);
            ModLoaderConfig.SetBool("DEBUG", "crash", true);
            ModLoaderConfig.CreateSection("Profile");
            ModLoaderConfig.SetString("Profile", "active_mods", "");
            ModLoaderConfig.Save(Path.Combine(ModLoaderPath, "config.ini"));
        }

        public override void UninstallModLoader()
        {
            Directory.Delete(ModLoaderPath, true);
        }

        public override void ToggleModLoader(bool enabled)
        {
            if (enabled)
            {
                File.Copy(Path.Combine(ModLoaderPath, "YohaneBIDModLoader.dll"), Path.Combine(GamePath, "dinput8.dll"), true);
            }
            else
            {
                File.Delete(Path.Combine(GamePath, "dinput8.dll"));
            }
        }

        public override bool IsModLoaderEnabled()
        {
            return File.Exists(Path.Combine(GamePath, "dinput8.dll"));
        }

        public override bool CheckModLoaderUpdate(out ReleaseInfo? releaseInfo)
        {
            if (!File.Exists(Path.Combine(ModLoaderPath, "modloader.ini")))
            {
                releaseInfo = null;
                return false;
            }
            var ini = IniFile.Open(Path.Combine(ModLoaderPath, "modloader.ini"));
            var local_version = new Version(ini.GetString("", "version"));
            var release = Github.GetLatestRelease("SilicDev/YohaneBIDModLoader", Settings.Default.AllowPrereleases);
            var asset = release?.Assets.Find(a => a.Name == "YohaneBIDModLoader_release.dll") ?? null;
            releaseInfo = new()
            {
                Name = release?.Name ?? string.Empty,
                Description = release?.Description ?? string.Empty,
                Version = release?.Version ?? new(),
                DownloadURLs = asset is Github.GithubReleaseAsset a && a.Name != "" ? [a.URL] : [Github.BuildReleaseArtifactURL("SilicDev/YohaneBIDModLoader", release?.TagName ?? "", "YohaneBIDModLoader_release.dll")]
            };
            return local_version < (release?.Version ?? new());
        }

        public override void UpdateModLoader()
        {
            DownloadModLoader();
        }

        public override void LoadModDefinitions()
        {
            mods.Clear();
            List<string> active_mods = [.. ModLoaderConfig.GetString("Profile", "active_mods").Split([','], StringSplitOptions.RemoveEmptyEntries).Select(s => s.Trim())];
            foreach (string dir in Directory.EnumerateDirectories(ModsPath))
            {
                var directory_name = dir[(dir.LastIndexOf(Path.DirectorySeparatorChar) + 1)..];
                if (!directory_name.StartsWith('.'))
                {
                    if (File.Exists(Path.Combine(dir, "mod.ini")))
                    {
                        IniFile mod_ini = IniFile.Open(Path.Combine(dir, "mod.ini"));
                        var mod_name = mod_ini.GetString("", "Name");
                        List<ModDependency> dependencies = [];
                        mod_ini.EnumerateKeys("").Where(s => s.StartsWith("Dependency")).ToList().ForEach(s =>
                        {
                            try
                            {
                                var dep = ModDependency.Parse(mod_ini.GetString("", s));
                                if (dep is ModDependency d)
                                    dependencies.Add(d);
                            }
                            catch
                            {

                            }
                        });
                        YohaneBIDMod mod = new()
                        {
                            Enabled = active_mods.Contains(directory_name),
                            Name = mod_ini.GetString("", "Name"),
                            Author = mod_ini.GetString("", "Author"),
                            Description = mod_ini.GetString("", "Description"),
                            Version = new Version(mod_ini.GetString("", "Version", "0.0")),
                            ID = mod_ini.GetString("", "ModID", mod_name),
                            Directory = dir,
                            GitHubRepo = mod_ini.GetString("", "GitHubRepo"),
                            GitHubAsset = mod_ini.GetString("", "GitHubAsset"),
                            Dependencies = dependencies
                        };
                        if (!File.Exists(Path.Combine(dir, "config.ini")) && File.Exists(Path.Combine(dir, "configscheme.ini")))
                        {
                            var config = new IniFile();
                            var configscheme = IniFile.Open(Path.Combine(dir, "configscheme.ini"));
                            foreach (var section in configscheme.GetSections())
                            {
                                var keys = configscheme.GetSection(section)?.GetKeys();
                                if (keys is not null && keys.Length != 0)
                                {
                                    config.CreateSection(section);
                                    foreach (var key in configscheme.GetSection(section)?.GetKeys() ?? [])
                                    {
                                        var config_data = configscheme.GetString(section, key).Split([';']);
                                        if (config_data.Length >= 4) // has default value
                                        {
                                            config.SetString(section, key, config_data[3]);
                                        }
                                    }
                                }
                            }
                            config.Save(Path.Combine(dir, "config.ini"));
                        }
                        if (mod.Enabled)
                            mods.Insert(Math.Min(active_mods.IndexOf(directory_name), Mods.Count), mod);
                        else
                            mods.Add(mod);
                    }
                }
            }
            mods.Sort((m1, m2) => m1.Enabled ? m2.Enabled ? 0 : -1 : 1);
            OnModListChanged();
        }

        public override void LoadPatches()
        {
            Patches.Clear();
            if (File.Exists(Path.Combine(ModLoaderPath, "patches.ini")))
            {
                var patches_ini = IniFile.Open(Path.Combine(ModLoaderPath, "patches.ini"));
                foreach (var pat in patches_ini.GetSections())
                {
                    if (pat == "")
                        continue;
                    var patch = new Patch
                    {
                        ID = pat,
                        Name = patches_ini.GetString(pat, "Name"),
                        Author = patches_ini.GetString(pat, "Author"),
                        Description = patches_ini.GetString(pat, "Description"),
                        Enabled = patches_ini.GetBool(pat, "Enabled"),
                    };
                    Patches.Add(patch);
                }
            }
        }

        public override bool ValidateModDirectory(string modDir)
        {
            var mod_ini_path = Path.Combine(modDir, "mod.ini");
            if (!File.Exists(mod_ini_path))
                throw new FileNotFoundException($"Couldn't find mod.ini for '{modDir}'");
            try
            {
                IniFile ini = IniFile.Open(mod_ini_path);
                if (!IsValidModIni(ini))
                {
                    throw new InvalidDataException($"'{mod_ini_path}' is not a valid mod.ini file.");
                }
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Couldn't open mod.ini. Cause: {ex.GetType()}", ex);
            }
        }

        public override void InstallModFromDirectory(string modDir)
        {
            FileSystem.CopyDirectory(modDir, Path.Combine(ModsPath, Path.GetFileName(modDir)), true);
        }

        public override bool ValidateModArchive(ZipArchive archive, string fileName)
        {
            ZipArchiveEntry? entry = archive.GetEntry("mod.ini");
            if (entry == null)
            {

                var sub_dir = Path.GetFileNameWithoutExtension(fileName);
                entry = archive.GetEntry(Path.Combine(sub_dir, "mod.ini"));
                if (entry == null)
                {
                    throw new FileNotFoundException($"Couldn't find mod.ini for '{fileName}'");
                }
            }
            // this could be a mod
            using StreamReader reader = new(entry.Open());
            var text = reader.ReadToEnd();
            IniFile ini = new(text);
            if (!IsValidModIni(ini))
            {
                throw new InvalidDataException($"'{Path.Combine(fileName, entry.FullName)}' is not a valid mod.ini file.");
            }
            return true;
        }

        public override void InstallModFromArchive(ZipArchive archive, string fileName)
        {
            var sub_dir = "";
            ZipArchiveEntry? entry = archive.GetEntry("mod.ini");
            if (entry == null)
            {
                sub_dir = Path.GetFileNameWithoutExtension(fileName);
                entry = archive.GetEntry(Path.Combine(sub_dir, "mod.ini"));
                if (entry == null)
                {
                    throw new FileNotFoundException($"Couldn't find mod.ini for '{fileName}'");
                }
            }
            IniFile ini = new(entry.Open());
            var mod_name = ini.GetString("", "Name");
            var mod_id = ini.GetString("", "ID", mod_name);
            var temp_path = Path.Combine(ModLoaderPath, "temp");
            Directory.CreateDirectory(temp_path);
            archive.ExtractToDirectorySafe(temp_path, ZIP_ARCHIVE_MAX_TOTAL, ZIP_ARCHIVE_MAX_FILES, ZIP_ENTRY_MAX_SIZE);
            var mod_path = sub_dir != "" ? temp_path : Path.Combine(temp_path, sub_dir);
            FileSystem.CopyDirectory(mod_path, Path.Combine(ModsPath, mod_id), true);
            if (Directory.Exists(temp_path))
                Directory.Delete(temp_path, true);
            OnModListChanged();
        }

        public override string GetInstallPathForMod(string directory)
        {
            return Path.Combine(ModLoaderPath, Path.GetFileName(directory));
        }

        public override string GetInstallPathForMod(ZipArchive archive, string fileName)
        {
            ZipArchiveEntry? entry = archive.GetEntry("mod.ini");
            if (entry == null)
            {
                entry = archive.GetEntry(Path.Combine(Path.GetFileNameWithoutExtension(fileName), "mod.ini"));
                if (entry == null)
                {
                    throw new FileNotFoundException($"Couldn't find mod.ini for '{fileName}'");
                }
            }
            IniFile ini = new(entry.Open());
            var mod_name = ini.GetString("", "Name");
            var mod_id = ini.GetString("", "ID", mod_name);
            return Path.Combine(ModsPath, mod_id);
        }

        public override void UpdateMod(Mod mod, ReleaseInfo release)
        {
            using var client = new HttpClient();
            var stream = client.GetStreamAsync(release.DownloadURLs[0]).Result;
            InstallModFromArchive(new ZipArchive(stream, ZipArchiveMode.Read), release.DownloadURLs[0]);
        }

        public override void CreateMod(string path, IniFile config)
        {
            var info = Github.GetLatestRelease("SilicDev/YohaneBIDModLoader") ?? throw new Exception("Couldn't find mod loader release tag!");
            var stream = Github.DownloadSourceArchive("SilicDev/YohaneBIDModLoader", info.TagName);
            var temp_directory = Path.Combine(ModLoaderPath, "temp");
            Directory.CreateDirectory(temp_directory);
            using (ZipArchive archive = new(stream))
            {
                archive.ExtractToDirectorySafe(temp_directory, 1L * 1024 * 1024 * 1024, 2048, 128L * 1024 * 1024);
                var directory = Directory.GetDirectories(temp_directory)[0];
                directory = directory.Substring(directory.LastIndexOf("/") + 1);
                var src_directory = Path.Combine(path, "src");
                Directory.CreateDirectory(src_directory);
                FileSystem.CopyDirectory(Path.Combine(temp_directory, directory, "src", "ModLoader"), Path.Combine(src_directory, "ModLoader"));
                FileSystem.CopyDirectory(Path.Combine(temp_directory, directory, "src", "YOHANE_BID"), Path.Combine(src_directory, "YOHANE_BID"));
                var cmake = YohaneBIDResources.CreateModYHNBID_CMakeList.Replace("%%PROJECT_NAME%%", config.GetString("", "Name"));
                File.WriteAllText(Path.Combine(path, "CMakeLists.txt"), cmake);
                var entry_points = YohaneBIDResources.CreateModYHNBID_EntryPoints.Replace("%%PROJECT_NAME%%", config.GetString("", "Name"));
                File.WriteAllText(Path.Combine(src_directory, "EntryPoints.cpp"), entry_points);
                File.WriteAllText(Path.Combine(src_directory, "dllmain.cpp"), YohaneBIDResources.CreateModYHNBID_dllmain);
                File.WriteAllText(Path.Combine(src_directory, "stdafx.h"), YohaneBIDResources.CreateModYHNBID_stdafx);
                var data_directory = Path.Combine(path, "data");
                Directory.CreateDirectory(data_directory);
                config.Save(Path.Combine(data_directory, "mod.ini"));
                File.WriteAllLines(Path.Combine(data_directory, "configscheme.ini"),
                [
                    "; Use this file to define your mod's config options",
                                        "; [sections] are used to group your options together",
                                        "; Options are key value pairs in sections following this scheme:",
                                        ";     option_id=Display Name;Description;Type;Default",
                                        "; all of these values can be empty, but Type will assume a text input if left empty",
                                        "; The following types are available:",
                                        ";     Bool => A checkbox",
                                        ";     Int => An integer number input",
                                        ";     Float => A decimal number input",
                                        ";     String => Normal text input",
                                        ";     Enum => A predefined list of values with names (stored as an integer number)",
                                        ";         Enums are defined as Enum{Option1|Value1,Option2|Value2,...}",
                                        ";         The values are optional and can be omitted, the generator will increment ",
                                        ";         the index automatically (starting from 0)",
                                        "; To refresh your config file simply delete the config.ini file and refresh the mod manager.",
                                        "; If you don't need config options you can simply not provide this file with your mod."
                ]);
            }
            Directory.Delete(temp_directory, true);
        }

        private void DownloadModLoader()
        {
            var info = Github.GetLatestRelease("SilicDev/YohaneBIDModloader", Settings.Default.AllowPrereleases) ?? throw new Exception("Unable to find mod loader release tag!");
            var artifact = Github.DownloadReleaseArtifact("SilicDev/YohaneBIDModLoader", info.TagName, "YohaneBIDModLoader_release.zip");
            using ZipArchive archive = new(artifact, ZipArchiveMode.Read);
            archive.ExtractToDirectorySafe(ModLoaderPath, 1L * 1024 * 1024 * 1024, 2048, 128L * 1024 * 1024);
            File.Copy(Path.Combine(ModLoaderPath, "YohaneBIDModLoader.dll"), Path.Combine(GamePath, "dinput8.dll"), true);
            var ini = new IniFile();
            var modloader_config_path = Path.Combine(ModLoaderPath, "modloader.ini");
            if (File.Exists(modloader_config_path))
            {
                ini = IniFile.Open(modloader_config_path);
            }
            ini.SetString("", "version", info.TagName[1..]);
            ini.Save(modloader_config_path);
        }

        private static bool IsValidModIni(IniFile ini)
        {
            if (ini == null)
                return false;
            if (!ini.HasKey("", "Name"))
                return false;
            if (!ini.HasKey("", "Author"))
                return false;
            if (!ini.HasKey("", "Version"))
                return false;
            return true;
        }
    }
}
