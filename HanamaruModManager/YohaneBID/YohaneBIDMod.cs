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
                        Version = release.Version,
                        DownloadURLs = asset.Name != "" ? [Github.BuildReleaseArtifactURL(GitHubRepo, release.TagName, GitHubAsset)] : [release.ZipBallURL]
                    };
                }
            }
            return null;
        }
    }
}
