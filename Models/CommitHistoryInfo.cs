using System.Text.Json.Serialization;

namespace GitHubAnalytics.Models
{
    public class CommitHistoryInfo
    {
        [JsonPropertyName("totalCount")]
        public int TotalCount { get; set; }
    }
}
