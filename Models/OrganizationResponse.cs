using System.Text.Json.Serialization;

namespace GitHubAnalytics.Models
{
    // Root of GraphQL response
    public class OrganizationResponse
    {
        [JsonPropertyName("data")]
        public Data? Data { get; set; }

        [JsonPropertyName("errors")]
        public GraphQLError[]? Errors { get; set; }
    }

    public class Data
    {
        // repositoryOwner is used so the same response works for User or Organization owners
        [JsonPropertyName("repositoryOwner")]
        public Organization? Organization { get; set; }
    }

    public class Organization
    {
        [JsonPropertyName("repositories")]
        public Repositories? Repositories { get; set; }
    }

    public class Repositories
    {
        [JsonPropertyName("nodes")]
        public GraphQLRepositoryNode[]? Nodes { get; set; }
    }

    public class GraphQLRepositoryNode
    {
        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("createdAt")]
        public DateTimeOffset CreatedAt { get; set; }

        [JsonPropertyName("updatedAt")]
        public DateTimeOffset UpdatedAt { get; set; }

        [JsonPropertyName("primaryLanguage")]
        public PrimaryLanguage? PrimaryLanguage { get; set; }

        [JsonPropertyName("pullRequests")]
        public PullRequests? PullRequests { get; set; }

        [JsonPropertyName("defaultBranchRef")]
        public DefaultBranchRef? DefaultBranchRef { get; set; }
    }

    public class PrimaryLanguage
    {
        [JsonPropertyName("name")]
        public string? Name { get; set; }
    }

    public class PullRequests
    {
        [JsonPropertyName("totalCount")]
        public int TotalCount { get; set; }
    }

    public class DefaultBranchRef
    {
        [JsonPropertyName("target")]
        public Target? Target { get; set; }
    }

    public class Target
    {
        // ... on Commit
        [JsonPropertyName("history")]
        public History? History { get; set; }
    }

    public class History
    {
        [JsonPropertyName("totalCount")]
        public int TotalCount { get; set; }
    }

    public class GraphQLError
    {
        [JsonPropertyName("message")]
        public string? Message { get; set; }
    }
}
