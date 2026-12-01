using HanamaruModManager.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HanamaruModManager.ModManager
{
    public struct ReleaseInfo
    {
        public string Name;
        public string Description;
        public Version Version;
        public string[] DownloadURLs;

        public static ReleaseInfo? FromGithubRelease(Github.GithubRelease? release)
        {
            if (release is Github.GithubRelease rel)
                return new()
                {
                    Name = rel.Name,
                    Description = rel.Description,
                    Version = rel.Version,
                    DownloadURLs = [..rel.Assets.Select(x => x.URL)]
                };
            return null;
        }
    }
}
