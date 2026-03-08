using System.Text.Json.Serialization;

namespace GitHubAnalytics.Models
{
    public class PullRequestInfo
    {
        [JsonPropertyName("totalCount")]
        public int TotalCount { get; set; }
    }
}
