using System;

namespace GitHubAnalytics.Models
{
    public class RepositoryNode
    {
        public string Name { get; set; } = string.Empty;
        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset UpdatedAt { get; set; }
        public string? PrimaryLanguage { get; set; }
        public int PullRequestCount { get; set; }
        public int CommitCount { get; set; }
    }
}
