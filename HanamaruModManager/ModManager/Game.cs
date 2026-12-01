using HanamaruModManager.Util;
using System.IO.Compression;
using System.Security.Cryptography;

namespace HanamaruModManager.ModManager
{
    public abstract class Game
    {

        public abstract string Name { get; }
        public abstract string GamePath { get; set; }
        public abstract string ModsPath { get; }
        public abstract string ModLoaderPath { get; }
        public abstract bool LogToConsole { get; set; }
        public abstract bool LogToFile { get; set; }
        public abstract bool CreateCrashReports { get; set; }

        protected List<Mod> mods = [];
        public IReadOnlyList<Mod> Mods => mods;
        public IReadOnlyList<Mod> ActiveMods => [.. Mods.Where(mod => mod.Enabled)];

        public List<Patch> Patches = [];

        public event EventHandler? ModListChanged;


        public abstract string LocateGame();
        public abstract bool ValidateGamePath(string gameFolder);
        public abstract void Setup();
        public abstract void SaveSettings();
        public abstract void RunGame();
        public abstract void OpenGameFolder();
        public abstract bool IsGameModded();
        public abstract bool CheckGameHealth();
        public abstract void InstallModLoader();
        public abstract void UninstallModLoader();
        public abstract void ToggleModLoader(bool enabled);
        public abstract bool IsModLoaderEnabled();
        public abstract bool CheckModLoaderUpdate(out ReleaseInfo? releaseInfo);
        public abstract void UpdateModLoader();
        public abstract void LoadModDefinitions();
        public abstract void LoadPatches();
        public abstract bool ValidateModDirectory(string modDir);
        public abstract void InstallModFromDirectory(string modDir);
        public abstract bool ValidateModArchive(ZipArchive archive, string fileName);
        public abstract void InstallModFromArchive(ZipArchive archive, string fileName);
        public abstract string GetInstallPathForMod(string directory);
        public abstract string GetInstallPathForMod(ZipArchive archive, string fileName);
        public abstract void UpdateMod(Mod mod, ReleaseInfo release);
        public abstract void CreateMod(string path, IniFile config);

        protected virtual void OnModListChanged()
        {
            ModListChanged?.Invoke(this, EventArgs.Empty);
        }

        public void MoveModToPosition(int index, Mod mod)
        {
            if (index < 0 || index >= mods.Count)
                throw new ArgumentOutOfRangeException(nameof(index));
            ArgumentNullException.ThrowIfNull(mod);
            mods.Remove(mod);
            mods.Insert(index, mod);
            ModListChanged?.Invoke(this, EventArgs.Empty);
        }

        internal string CalculateMD5(string file)
        {
            var full_path = Path.GetFullPath(file);
            if (GamePath != "" && !full_path.StartsWith(GamePath + Path.DirectorySeparatorChar)
                && !full_path.StartsWith(ModsPath + Path.DirectorySeparatorChar)
                && !full_path.StartsWith(ModLoaderPath + Path.DirectorySeparatorChar))
            {
                throw new ArgumentException($"Access to file {full_path} is not allowed for game {Name}");
            }
            using var stream = File.OpenRead(full_path);
            using var md5 = MD5.Create();
            return Convert.ToHexStringLower(md5.ComputeHash(stream));
        }
    }
}
