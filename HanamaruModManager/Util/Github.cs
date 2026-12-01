using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace HanamaruModManager.Util
{
    public class Github
    {
        public struct GithubRelease
        {
            [JsonPropertyName("name")]
            public string Name { get; set; }
            [JsonPropertyName("tag_name")]
            public string TagName { get; set; }
            [JsonPropertyName("tarball_url")]
            public string TarBallURL { get; set; }
            [JsonPropertyName("zipball_url")]
            public string ZipBallURL { get; set; }
            [JsonPropertyName("id")]
            public int Id { get; set; }
            [JsonPropertyName("body")]
            public string Description { get; set; }
            [JsonPropertyName("prerelease")]
            public bool IsPrerelease { get; set; }
            [JsonPropertyName("assets")]
            public List<GithubReleaseAsset> Assets { get; set; }
            public string Repo;
        }

        public struct GithubReleaseAsset
        {
            [JsonPropertyName("name")]
            public string Name { get; set; }
            [JsonPropertyName("id")]
            public int Id { get; set; }
            [JsonPropertyName("url")]
            public string URL { get; set; }
        }

        public static GithubRelease? GetLatestRelease(string repo, bool allowPrerelease = false)
        {
            using var client = new HttpClient();
            using var requestMessage = new HttpRequestMessage(HttpMethod.Get, $"https://api.github.com/repos/{repo}/releases");
            requestMessage.Headers.Add("User-Agent", "SilicDev");
            var response = client.SendAsync(requestMessage).Result;
            response.EnsureSuccessStatusCode();
            var content = response.Content;
            var text = content.ReadAsStringAsync().Result;
            var releases = content.ReadFromJsonAsync<List<GithubRelease>>().Result;
            if (releases is null || releases.Count == 0)
                return null;
            releases.ForEach(release =>
            {
                release.Repo = repo;
            });
            if (allowPrerelease)
                return releases[0];
            var non_prereleases = releases.Where(r => !r.IsPrerelease).ToList();
            return non_prereleases.Count != 0 ? non_prereleases.First() : releases[0];
        }

        public static Version? GetLatestReleaseVersion(string repo, bool allowPrerelease = false)
        {
            using var client = new HttpClient();
            using var requestMessage = new HttpRequestMessage(HttpMethod.Get, $"https://api.github.com/repos/{repo}/releases");
            requestMessage.Headers.Add("User-Agent", "SilicDev");
            var response = client.SendAsync(requestMessage).Result;
            response.EnsureSuccessStatusCode();
            var content = response.Content;
            var text = content.ReadAsStringAsync().Result;
            var releases = content.ReadFromJsonAsync<List<GithubRelease>>().Result;
            if (releases is null || releases.Count == 0)
                return null;
            releases.ForEach(release =>
            {
                release.Repo = repo;
            });
            if (allowPrerelease)
                return new Version(releases[0].TagName.ToLowerInvariant().Replace("v", "").Replace("version", "").Trim());
            var non_prereleases = releases.Where(r => !r.IsPrerelease).ToList();
            var release = non_prereleases.Count != 0 ? non_prereleases.First() : releases[0];
            return GetVersionForRelease(release);
        }

        public static Version? GetVersionForRelease(GithubRelease? release)
        {
            if (release == null)
                return null;
            return new Version(release?.TagName.ToLowerInvariant().Replace("v", "").Replace("version", "").Trim() ?? "0.0.0");
        }

        public static string? GetLatestReleaseTag(string repo, bool allowPrerelease = false)
        {
            using var client = new HttpClient();
            using var requestMessage = new HttpRequestMessage(HttpMethod.Get, $"https://api.github.com/repos/{repo}/releases");
            requestMessage.Headers.Add("User-Agent", "SilicDev");
            var response = client.SendAsync(requestMessage).Result;
            response.EnsureSuccessStatusCode();
            var content = response.Content;
            var text = content.ReadAsStringAsync().Result;
            var releases = content.ReadFromJsonAsync<List<GithubRelease>>().Result;
            if (releases is null || releases.Count == 0)
                return null;
            releases.ForEach(release =>
            {
                release.Repo = repo;
            });
            if (allowPrerelease)
                return releases[0].TagName;
            var non_prereleases = releases.Where(r => !r.IsPrerelease).ToList();
            var release = non_prereleases.Count != 0 ? non_prereleases.First() : releases[0];
            return release.TagName;
        }

        public static string BuildReleaseArtifactURL(string repo, string tag, string artifact)
        {
            return $"https://github.com/{repo}/releases/download/{tag}/{artifact}";
        }

        public static Stream DownloadReleaseArtifact(string repo, string tag, string artifact)
        {
            using var client = new HttpClient();
            return client.GetStreamAsync($"https://github.com/{repo}/releases/download/{tag}/{artifact}").Result;
        }

        public static void DownloadReleaseArtifactToFile(string destination, string repo, string tag, string artifact)
        {
            using var client = new HttpClient();
            var contents = client.GetByteArrayAsync($"https://github.com/{repo}/releases/download/{tag}/{artifact}").Result;
            File.WriteAllBytes(destination, contents);
        }

        public static Stream DownloadReleaseArchive(string repo, string tag)
        {
            using var client = new HttpClient();
            return client.GetStreamAsync($"https://github.com/{repo}/archive/refs/tags/{tag}.zip").Result;
        }

        public static Stream DownloadSourceArchive(string repo, string ref_tag)
        {
            using var client = new HttpClient();
            using var requestMessage = new HttpRequestMessage(HttpMethod.Get, $"https://api.github.com/repos/{repo}/zipball/{ref_tag}");
            requestMessage.Headers.Add("User-Agent", "SilicDev");
            var response = client.SendAsync(requestMessage).Result;
            response.EnsureSuccessStatusCode();
            return response.Content.ReadAsStream();
        }
    }
}
