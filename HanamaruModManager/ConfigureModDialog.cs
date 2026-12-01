using HanamaruModManager.ModManager;
using HanamaruModManager.Util;
using System.Data;

namespace HanamaruModManager
{
    public partial class ConfigureModDialog : Form
    {
        private readonly Mod Mod;

        internal class ConfigScheme
        {
            public Dictionary<string, List<ConfigVariableScheme>> variables = [];
        }

        internal enum ConfigType
        {
            STRING,
            INT,
            FLOAT,
            BOOL,
            ENUM
        }

        internal class ConfigVariableScheme
        {
            public required string ID;
            public string Name = string.Empty;
            public string Description = string.Empty;
            public ConfigType Type;
            public Dictionary<string, int> EnumValues = [];
            public string Default = string.Empty;
            public string Value = string.Empty;
        }

        private readonly ConfigScheme configScheme;

        private const int LABEL_WIDTH = 150;
        private const int DATA_WIDTH = 150;
        private const int MARGIN_WIDTH = 10;

        public ConfigureModDialog(Mod mod)
        {
            InitializeComponent();
            Mod = mod;
            this.Icon = Properties.Resources.ApplicationIcon;
            this.Text = $"Configure {mod.Name}";
            configScheme = new ConfigScheme();
            SetupModConfig();
        }

        private void SetupModConfig()
        {
            var mod_path = Path.Combine(MainWindow.Game.GamePath, ".mods", Mod.Directory);
            if (!File.Exists(Path.Combine(mod_path, "configscheme.ini")))
                return;
            var configscheme_ini = IniFile.Open(Path.Combine(mod_path, "configscheme.ini"));
            var config_ini = IniFile.Open(Path.Combine(mod_path, "config.ini"));
            foreach (var section in configscheme_ini.GetSections())
            {
                var keys = configscheme_ini.GetKeys(section);
                if (keys.Length != 0)
                {
                    configScheme.variables[section] = [];
                    var title = section == "" ? "General Config" : section;
                    var label = new Label
                    {
                        Text = title,
                        AutoSize = false,
                        Width = 350,
                        AutoEllipsis = true
                    };
                    flowLayoutPanel1.Controls.Add(label);
                    var flowLayout = new FlowLayoutPanel
                    {
                        AutoSize = true,
                        Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top,
                        BorderStyle = BorderStyle.FixedSingle
                    };
                    flowLayoutPanel1.Controls.Add(flowLayout);
                    var tooltip = new ToolTip();

                    foreach (var key in keys)
                    {
                        var config_data = configscheme_ini.GetString(section, key).Split(';').Select(s => s.Trim()).ToArray();
                        var variable = new ConfigVariableScheme
                        {
                            ID = key,
                            Name = config_data.Length >= 1 && config_data[0] != "" ? config_data[0] : key.Replace('_', ' '),
                            Description = config_data.Length >= 2 ? config_data[1] : "",
                            Default = config_data.Length >= 4 ? config_data[3] : "",
                        };
                        variable.Value = config_ini.GetString(section, key, variable.Default);
                        var key_label = new Label
                        {
                            Text = variable.Name,
                            AutoSize = false,
                            Width = LABEL_WIDTH,
                            AutoEllipsis = true
                        };
                        if (variable.Description != "")
                        {
                            tooltip.SetToolTip(key_label, $"{variable.Name}\n{variable.Description}");
                        }
                        flowLayout.Controls.Add(key_label);
                        if (config_data.Length >= 3)
                        {
                            var type_info = config_data[2];
                            var test = type_info.ToLowerInvariant().Trim();
                            if (test.StartsWith("enum{") && test.EndsWith('}') && test.Length > 6)
                            {
                                //enum
                                variable.Type = ConfigType.ENUM;
                                var enum_values = type_info[5..type_info.LastIndexOf('}')].Split(',');
                                var current_index = 0;
                                foreach(var enum_value in enum_values)
                                {
                                    var enum_value_data = enum_value.Split('|').Select(s => s.Trim()).ToArray();
                                    if (enum_value_data.Length == 1)
                                    {
                                        variable.EnumValues[enum_value_data[0]] = current_index;
                                    }
                                    else
                                    {
                                        int requested_index = 0;
                                        if (int.TryParse(enum_value_data[1], out requested_index) && !variable.EnumValues.ContainsValue(requested_index))
                                        {
                                            variable.EnumValues[enum_value_data[0]] = requested_index;
                                            current_index = requested_index;
                                        }
                                        else
                                        {
                                            variable.EnumValues[enum_value_data[0]] = current_index;
                                        }
                                    }
                                    current_index++;
                                }
                                var menu_button = new MenuButton();
                                var menu = new ContextMenuStrip();
                                foreach (var item in variable.EnumValues)
                                {
                                    menu.Items.Add(item.Key);
                                }
                                menu_button.Menu = menu;
                                menu_button.Width = 100;
                                menu_button.Text = variable.EnumValues.First((kvp) => kvp.Value == config_ini.GetInt(section, key)).Key;
                                menu.ItemClicked += (s, a) =>
                                {
                                    menu_button.Text = a.ClickedItem?.Text;
                                    variable.Value = menu_button.Text;
                                };
                                flowLayout.Controls.Add(menu_button);
                                var bpanel = new Panel
                                {
                                    Width = DATA_WIDTH - (100 + MARGIN_WIDTH),
                                    Height = 20
                                };
                                flowLayout.Controls.Add(bpanel);
                            }
                            else
                            {
                                switch (test)
                                {
                                    case "int":
                                        variable.Type = ConfigType.INT;
                                        var int_button = new NumericUpDown
                                        {
                                            Minimum = int.MinValue,
                                            Maximum = int.MaxValue,
                                            Width = 100
                                        };
                                        int_button.ValueChanged += (s, a) =>
                                        {
                                            variable.Value = int_button.Value.ToString();
                                        };
                                        int_button.Value = config_ini.GetInt(section, key);
                                        flowLayout.Controls.Add(int_button);
                                        var ipanel = new Panel
                                        {
                                            Width = DATA_WIDTH - (100 + MARGIN_WIDTH),
                                            Height = 20
                                        };
                                        flowLayout.Controls.Add(ipanel);
                                        break;
                                    case "float":
                                        variable.Type = ConfigType.FLOAT;
                                        var float_button = new NumericUpDown
                                        {
                                            Increment = 0.001m,
                                            Minimum = decimal.MinValue,
                                            Maximum = decimal.MaxValue,
                                            Width = 100,
                                            DecimalPlaces = 3
                                        };
                                        float_button.ValueChanged += (s, a) =>
                                        {
                                            variable.Value = float_button.Value.ToString();
                                        };
                                        float_button.Value = (decimal)config_ini.GetFloat(section, key);
                                        flowLayout.Controls.Add(float_button);
                                        var fpanel = new Panel
                                        {
                                            Width = DATA_WIDTH - (100 + MARGIN_WIDTH),
                                            Height = 20
                                        };
                                        flowLayout.Controls.Add(fpanel);
                                        break;
                                    case "bool":
                                        variable.Type = ConfigType.BOOL;
                                        var bool_button = new CheckBox
                                        {
                                            Width = 20
                                        };
                                        bool_button.CheckedChanged += (s, a) =>
                                        {
                                            variable.Value = bool_button.Checked.ToString();
                                        };
                                        bool_button.Checked = config_ini.GetBool(section, key);
                                        flowLayout.Controls.Add(bool_button);
                                        var bpanel = new Panel
                                        {
                                            Width = DATA_WIDTH - (20 + MARGIN_WIDTH),
                                            Height = 20
                                        };
                                        flowLayout.Controls.Add(bpanel);
                                        break;
                                    case "string":
                                    default:
                                        variable.Type = ConfigType.STRING;
                                        var text_input = new TextBox
                                        {
                                            Width = DATA_WIDTH,
                                            WordWrap = false
                                        };
                                        text_input.TextChanged += (s, a) =>
                                        {
                                            variable.Value = text_input.Text;
                                        };
                                        text_input.Text = variable.Value;
                                        flowLayout.Controls.Add(text_input);
                                        break;
                                }
                            }
                        } else
                        {
                            variable.Type = ConfigType.STRING;
                            var text_input = new TextBox
                            {
                                Width = DATA_WIDTH,
                                WordWrap = false
                            };
                            text_input.TextChanged += (s, a) =>
                            {
                                variable.Value = text_input.Text;
                            };
                            text_input.Text = variable.Value;
                            flowLayout.Controls.Add(text_input);
                        }
                        configScheme.variables[section].Add(variable);
                    }
                }
            }
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            if (configScheme != null) {
                var mod_path = Path.Combine(MainWindow.Game.GamePath, ".mods", Mod.Directory);
                var config_ini = IniFile.Open(Path.Combine(mod_path, "config.ini"));
                foreach (var section in configScheme.variables)
                {
                    foreach (var variable in section.Value)
                    {
                        switch(variable.Type)
                        {
                            case ConfigType.STRING:
                                config_ini.SetString(section.Key, variable.ID, variable.Value);
                                break;
                            case ConfigType.INT:
                                int ivalue;
                                _ = int.TryParse(variable.Value, out ivalue);
                                config_ini.SetInt(section.Key, variable.ID, ivalue);
                                break;
                            case ConfigType.FLOAT:
                                float fvalue;
                                _ = float.TryParse(variable.Value, out fvalue);
                                config_ini.SetFloat(section.Key, variable.ID, fvalue);
                                break;
                            case ConfigType.BOOL:
                                bool bvalue;
                                _ = bool.TryParse(variable.Value, out bvalue);
                                config_ini.SetBool(section.Key, variable.ID, bvalue);
                                break;
                            case ConfigType.ENUM:
                                config_ini.SetInt(section.Key, variable.ID, variable.EnumValues[variable.Value]);
                                break;
                        }
                    }
                }
                config_ini.Save(Path.Combine(mod_path, "config.ini"));
            }
            Close();
        }
    }
}
