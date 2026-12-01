namespace HanamaruModManager.ModManager
{
    public abstract class Mod
    {
        public bool Enabled = false;
        public List<string> LoadErrors = [];
        public string ID = string.Empty;
        public string Name = string.Empty;
        public string Author = string.Empty;
        public string Description = string.Empty;
        public Version Version = new();
        /**
         * <summary>The directory this mod was loaded from.</summary>
         */
        public string Directory = string.Empty;
        public required IReadOnlyList<ModDependency> Dependencies;

        public abstract bool CheckForUpdate();
        public abstract ReleaseInfo? GetLatestReleaseInfo();
    }
}
