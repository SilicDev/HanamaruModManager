using System.Diagnostics;
using System.Reflection;

namespace HanamaruModManager
{
    public partial class AboutDialog : Form
    {
        public AboutDialog()
        {
            InitializeComponent();
            var version = FileVersionInfo.GetVersionInfo(Assembly.GetExecutingAssembly().Location);
            versionLabel.Text = $"Version {version.FileVersion}";
            this.Icon = Properties.Resources.ApplicationIcon;
        }
    }
}
