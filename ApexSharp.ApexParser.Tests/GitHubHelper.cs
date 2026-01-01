using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using RestSharp;

namespace ApexSharp.ApexParser.Tests
{
#pragma warning disable IDE1006 // Naming Styles

    public class GitHubFile
    {
        public string Name { get; set; }
        public string download_url { get; set; }
    }

#pragma warning restore IDE1006 // Naming Styles

    public class GitHubHelper
    {
        public static Dictionary<string, string> GetCodeFromGitFolder(string gitResource, string extension)
        {
            Dictionary<string, string> codeFromGit = new Dictionary<string, string>();

            var options = new RestClientOptions("https://api.github.com/");
            var client = new RestClient(options);
            var request = new RestRequest(gitResource, Method.Get);
            var response = client.ExecuteAsync<List<GitHubFile>>(request).GetAwaiter().GetResult();

            if (response.StatusCode != System.Net.HttpStatusCode.OK)
            {
                Assert.Warn($"Cannot download the code from url: {gitResource}. Error code: {response.StatusCode}");
                return codeFromGit;
            }

            List<GitHubFile> newFilteredList = response.Data?.Where(x => x?.Name?.EndsWith(extension) ?? false).ToList() ?? new List<GitHubFile>();

            foreach (var gitHubFile in newFilteredList)
            {
                var fileRequest = new RestRequest(gitHubFile.download_url, Method.Get);
                var fileResponse = client.ExecuteAsync(fileRequest).GetAwaiter().GetResult();


                if (fileResponse.IsSuccessful)
                {
                    codeFromGit.Add(gitHubFile.download_url, fileResponse.Content);
                }
            }

            return codeFromGit;
        }
    }
}