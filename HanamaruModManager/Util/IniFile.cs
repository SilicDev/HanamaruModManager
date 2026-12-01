using System.Text;

namespace HanamaruModManager.Util
{
    public sealed class IniFile
    {
        private readonly Dictionary<string, IniSection> sections = [];

        public IniFile() {
            this.CreateSection("");
        }

        public IniFile(string text)
        {
            Parse(text);
        }

        public IniFile(Stream stream)
        {
            using StreamReader reader = new(stream);
            var text = reader.ReadToEnd();
            Parse(text);
        }

        public static IniFile Open(string path)
        {
            var file = new IniFile();
            file.Parse(File.ReadAllText(path));
            return file;
        }

        private void Parse(string text)
        {
            var current_section = new IniSection();
            sections[""] = current_section;

            foreach (var line in text.Split(['\n'], StringSplitOptions.RemoveEmptyEntries).Where(s => !string.IsNullOrWhiteSpace(s)).Select(s => s.Trim()))
            {
                if (line.StartsWith(';') || line.StartsWith('#'))
                    continue;

                if (line.StartsWith('[') && line.EndsWith(']'))
                {
                    current_section = new IniSection();
                    sections[line[1..^1]] = current_section;
                    continue;
                }

                var idx = line.IndexOf('=');
                if (idx == -1)
                    current_section.SetString(line, "");
                else
                    current_section.SetString(line[..idx], line[(idx + 1)..]);
            }
        }

        public void Save(string path)
        {
            List<Tuple<string, IniSection>> list = [];
            foreach (var section in sections)
            {
                if (section.Key == "")
                    list.Insert(0, new Tuple<string, IniSection>(section.Key, section.Value));
                else
                    list.Add(new Tuple<string, IniSection>(section.Key, section.Value));
            }
            var text = new StringBuilder();
            foreach (var section in list)
            {
                if (section.Item1 != "")
                {
                    text.Append($"[{section.Item1}]\n");
                }

                foreach(var entry in section.Item2.entries)
                {
                    text.Append($"{entry.Key}={entry.Value}\n");
                }
                if (section.Item1 != "")
                {
                    text.Append('\n');
                }
            }
            File.WriteAllText(path, text.ToString());
        }

        public bool HasSection(string section)
        {
            return sections.ContainsKey(section);
        }

        public IniSection? GetSection(string section)
        {
            return sections.TryGetValue(section, out IniSection? value) ? value : null;
        }

        public void CreateSection(string section)
        {
            if (!sections.ContainsKey(section))
                sections.Add(section, new IniSection());
        }

        public void RemoveSection(string section)
        {
            sections.Remove(section);
        }

        public string[] GetSections()
        {
            return [.. sections.Keys];
        }

        public IEnumerable<string> EnumerateSections()
        {
            return [..sections.Keys];
        }

        public bool HasKey(string section, string key)
        {
            return sections.ContainsKey(section) && sections[section].HasKey(key);
        }

        public void RemoveKey(string section, string key)
        {
            if (sections.TryGetValue(section, out IniSection? value))
                value.RemoveKey(key);
        }

        public string[] GetKeys(string section)
        {
            return sections.TryGetValue(section, out IniSection? value) ? value.GetKeys() : [];
        }

        public IEnumerable<string> EnumerateKeys(string section)
        {
            return sections.TryGetValue(section, out IniSection? value) ? value.EnumerateKeys() : [];
        }

        public string GetString(string section, string key, string defaultValue = "")
        {
            return sections.TryGetValue(section, out IniSection? value) ? value.GetString(key, defaultValue) : defaultValue;
        }

        public void SetString(string section, string key, string value)
        {
            if (sections.TryGetValue(section, out IniSection? found))
            {
                found.SetString(key, value);
            }
        }

        public bool GetBool(string section, string key, bool defaultValue = false)
        {
            return sections.TryGetValue(section, out IniSection? value) ? value.GetBool(key, defaultValue) : defaultValue;
        }

        public void SetBool(string section, string key, bool value)
        {
            if (sections.TryGetValue(section, out IniSection? found))
            {
                found.SetBool(key, value);
            }
        }

        public int GetInt(string section, string key, int defaultValue = 0)
        {
            return sections.TryGetValue(section, out IniSection? value) ? value.GetInt(key, defaultValue) : defaultValue;
        }

        public void SetInt(string section, string key, int value)
        {
            if (sections.TryGetValue(section, out IniSection? found))
            {
                found.SetInt(key, value);
            }
        }

        public float GetFloat(string section, string key, float defaultValue = 0f)
        {
            return sections.TryGetValue(section, out IniSection? value) ? value.GetFloat(key, defaultValue) : defaultValue;
        }

        public void SetFloat(string section, string key, float value)
        {
            if (sections.TryGetValue(section, out IniSection? found))
            {
                found.SetFloat(key, value);
            }
        }

        public sealed class IniSection
        {
            internal readonly Dictionary<string, string> entries = [];

            public IniSection()
            {
            }

            public bool HasKey(string key)
            {
                return entries.ContainsKey(key);
            }

            public void RemoveKey(string key)
            {
                entries.Remove(key);
            }

            public string[] GetKeys()
            {
                return [.. entries.Keys];
            }

            public IEnumerable<string> EnumerateKeys()
            {
                return [.. entries.Keys];
            }

            public string GetString(string key, string defaultValue = "")
            {
                return entries.TryGetValue(key, out string? value) ? value : defaultValue;
            }

            public void SetString(string key, string value)
            {
                entries[key] = value;
            }

            public bool GetBool(string key, bool defaultValue = false)
            {
                return entries.TryGetValue(key, out string? value) ? value.Equals("true", StringComparison.InvariantCultureIgnoreCase) : defaultValue;
            }

            public void SetBool(string key, bool value)
            {
                entries[key] = value.ToString();
            }

            public int GetInt(string key, int defaultValue = 0)
            {
                if (!entries.TryGetValue(key, out string? value))
                    return defaultValue;
                bool success = int.TryParse(value, out int result);
                return success ? result : defaultValue;
            }

            public void SetInt(string key, int value)
            {
                entries[key] = value.ToString();
            }

            public float GetFloat(string key, float defaultValue = 0f)
            {
                if (!entries.TryGetValue(key, out string? value))
                    return defaultValue;
                bool success = float.TryParse(value, out float result);
                return success ? result : defaultValue;
            }

            public void SetFloat(string key, float value)
            {
                entries[key] = value.ToString();
            }
        }
    }
}
