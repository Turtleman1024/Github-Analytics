using System.Text;
using System.Text.Json;
using GitHubAnalytics.Models;

namespace GitHubAnalytics.Services
{
    public interface IGitHubGraphQLService
    {
        Task<List<RepositoryNode>> GetOrganizationRepositoriesAsync(string organization, CancellationToken cancellationToken);
    }

    public class GitHubGraphQLService : IGitHubGraphQLService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<GitHubGraphQLService> _logger;
        private readonly JsonSerializerOptions _jsonOptions;

        private const string GraphQLEndpoint = "graphql";

        private const string Query = @"query($org: String!) {
  repositoryOwner(login: $org) {
    repositories(first: 50) {
      nodes {
        name
        createdAt
        updatedAt
        primaryLanguage {
          name
        }
        pullRequests {
          totalCount
        }
        defaultBranchRef {
          target {
            ... on Commit {
              history(first: 1) {
                totalCount
              }
            }
          }
        }
      }
    }
  }
}";

        public GitHubGraphQLService(IHttpClientFactory httpClientFactory, ILogger<GitHubGraphQLService> logger)
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
        }

        public async Task<List<RepositoryNode>> GetOrganizationRepositoriesAsync(string organization, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(organization))
                throw new ArgumentException("Organization must be provided", nameof(organization));

            // Use the named client registered in Program.cs
            var client = _httpClientFactory.CreateClient("github");

            var payload = new
            {
                query = Query,
                variables = new { org = organization }
            };

            var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

            using var resp = await client.PostAsync(GraphQLEndpoint, content, cancellationToken).ConfigureAwait(false);
            var body = await resp.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);

            if (!resp.IsSuccessStatusCode)
            {
                _logger.LogError("GitHub GraphQL request failed. Status: {Status}. Body: {Body}", resp.StatusCode, body);
                throw new HttpRequestException($"GraphQL request failed with status {resp.StatusCode}");
            }

            var orgResponse = JsonSerializer.Deserialize<OrganizationResponse>(body, _jsonOptions);

            if (orgResponse?.Errors != null && orgResponse.Errors.Length > 0)
            {
                foreach (var err in orgResponse.Errors)
                {
                    _logger.LogWarning("GraphQL error: {Message}", err?.Message);
                }
            }

            var nodes = orgResponse?.Data?.Organization?.Repositories?.Nodes;

            var result = new List<RepositoryNode>();

            if (nodes == null)
                return result;

            foreach (var n in nodes)
            {
                if (n == null)
                    continue;

                var repo = new RepositoryNode
                {
                    Name = n.Name ?? string.Empty,
                    CreatedAt = n.CreatedAt,
                    UpdatedAt = n.UpdatedAt,
                    PrimaryLanguage = n.PrimaryLanguage?.Name,
                    PullRequestCount = n.PullRequests?.TotalCount ?? 0,
                    CommitCount = n.DefaultBranchRef?.Target?.History?.TotalCount ?? 0
                };

                result.Add(repo);
            }

            return result;
        }
    }
}
