namespace HanamaruModManager.ModManager
{
    public struct ModDependency
    {
        public string ID;
        public string Name;
        public string Repository;
        public Version MinVersion;
        public Version MaxVersion;
        public bool MinInclusive;
        public bool MaxInclusive;

        public bool TestDependency(Mod mod, out string error)
        {
            error = string.Empty;
            if (mod == null)
                return false;
            if (mod.ID != ID)
                return false;
            if (MinVersion != new Version())
            {
                if (MinInclusive && mod.Version < MinVersion)
                {
                    error = $"{mod.ID} ({mod.Version}) does not satisfy requirement '{mod.ID}>={MinVersion}'";
                    return false;
                }
                else if (mod.Version <= MinVersion)
                {
                    error = $"{mod.ID} ({mod.Version}) does not satisfy requirement '{mod.ID}>{MinVersion}'";
                    return false;
                }
            }
            if (MaxVersion != new Version())
            {
                if (MaxInclusive && mod.Version > MaxVersion)
                {
                    error = $"{mod.ID} ({mod.Version}) does not satisfy requirement '{mod.ID}<={MaxVersion}'";
                    return false;
                }
                else if (mod.Version >= MaxVersion)
                {
                    error = $"{mod.ID} ({mod.Version}) does not satisfy requirement '{mod.ID}<{MaxVersion}'";
                    return false;
                }
            }
            return true;
        }

        public static ModDependency? Parse(string text)
        {
            string[] parts = text.Split(';');
            if (parts.Length >= 1)
            {
                var id = parts[0].Trim();
                var name = id;
                var min = new Version();
                var min_inclusive = false;
                var max = new Version();
                var max_inclusive = false;
                var repo = "";
                if (parts.Length >= 2)
                {
                    name = parts[1].Trim();
                }
                if (parts.Length >= 3)
                {
                    //version
                    var version = parts[2].Trim();
                    if (version.StartsWith(">="))
                    {
                        min_inclusive = true;
                        min = new Version(version[2..]);
                    }
                    else if (version.StartsWith("<="))
                    {
                        max_inclusive = true;
                        max = new Version(version[2..]);
                    }
                    else if (version.Contains('<'))
                    {
                        max = new Version(version[1..]);
                    }
                    else if (version.Contains('>'))
                    {
                        min = new Version(version[1..]);
                    }
                    else if (version != "")
                    {
                        min_inclusive = true;
                        min = Version.Parse(version);
                    }
                }
                if (parts.Length >= 4)
                {
                    //version
                    var version = parts[2].Trim();
                    if (version.StartsWith(">="))
                    {
                        min_inclusive = true;
                        min = new Version(version[2..]);
                    }
                    else if (version.StartsWith("<="))
                    {
                        max_inclusive = true;
                        max = new Version(version[2..]);
                    }
                    else if (version.Contains('<'))
                    {
                        max = new Version(version[1..]);
                    }
                    else if (version.Contains('>'))
                    {
                        min = new Version(version[1..]);
                    }
                    else if (version != "")
                    {
                        max_inclusive = true;
                        max = Version.Parse(version);
                    }
                }
                if (parts.Length >= 5)
                {
                    repo = parts[3].Trim();
                }
                return new()
                {
                    ID = id,
                    Name = name,
                    MinVersion = min,
                    MaxVersion = max,
                    MinInclusive = min_inclusive,
                    MaxInclusive = max_inclusive,
                    Repository = repo,
                };
            }
            return null;
        }
    }
}
