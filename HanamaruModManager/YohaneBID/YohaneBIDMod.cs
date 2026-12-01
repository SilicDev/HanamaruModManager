using HanamaruModManager.ModManager;
using HanamaruModManager.Properties;
using HanamaruModManager.Util;

namespace HanamaruModManager.YohaneBID
{
    internal sealed class YohaneBIDMod : Mod
    {
        // Update info
        public string GitHubRepo = string.Empty;
        public string GitHubAsset = string.Empty;

        public override bool CheckForUpdate()
        {
            var remote_version = new Version();
            if (GitHubRepo != string.Empty)
            {
                remote_version = Github.GetLatestReleaseVersion(GitHubRepo, Settings.Default.AllowPrereleases);
            }
            return Version < remote_version;
        }

        public override ReleaseInfo? GetLatestReleaseInfo()
        {
            if (GitHubRepo != string.Empty)
            {
                var rel = Github.GetLatestRelease(GitHubRepo, Settings.Default.AllowPrereleases);
                if (rel is Github.GithubRelease release)
                {
                    var asset = release.Assets.Find(a => a.Name == GitHubAsset);
                    return new ReleaseInfo()
                    {
                        Name = release.Name,
                        Description = release.Description,
                        DownloadURLs = asset.Name != "" ? [asset.URL] : [release.ZipBallURL]
                    };
                }
            }
            return null;
        }
    }
}
