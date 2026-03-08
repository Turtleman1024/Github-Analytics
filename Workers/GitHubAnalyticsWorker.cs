using GitHubAnalytics.Models;
using GitHubAnalytics.Services;
using Microsoft.Extensions.Options;

namespace GitHubAnalytics.Workers
{
    public class WorkerOptions
    {
        public int IntervalMinutes { get; set; } = 60;
    }

    public class GitHubAnalyticsWorker : BackgroundService
    {
        private readonly ILogger<GitHubAnalyticsWorker> _logger;
        private readonly IGitHubGraphQLService _service;
        private readonly IOptionsMonitor<WorkerOptions> _workerOptions;
        private readonly string _organization;

        public GitHubAnalyticsWorker(ILogger<GitHubAnalyticsWorker> logger,
            IGitHubGraphQLService service,
            IOptionsMonitor<WorkerOptions> workerOptions,
            Microsoft.Extensions.Configuration.IConfiguration configuration)
        {
            _logger = logger;
            _service = service;
            _workerOptions = workerOptions;
            _organization = configuration.GetValue<string>("GitHub:Organization") ?? string.Empty;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("GitHubAnalyticsWorker starting.");

            while (!stoppingToken.IsCancellationRequested)
            {
                var intervalMinutes = Math.Max(1, _workerOptions.CurrentValue.IntervalMinutes);
                _logger.LogInformation("Execution started at {Time}. IntervalMinutes={Interval}", DateTimeOffset.UtcNow, intervalMinutes);

                try
                {
                    var repos = await _service.GetOrganizationRepositoriesAsync(_organization, stoppingToken).ConfigureAwait(false);
                    _logger.LogInformation("Retrieved {Count} repositories for organization {Org}.", repos.Count, _organization);

                    // For now, we just log a summary. Persisting will be added later.
                    LogRepositorySummary(repos);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    // shutting down
                    _logger.LogInformation("Cancellation requested, stopping worker.");
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error during GitHub analytics collection.");
                }

                _logger.LogInformation("Execution completed at {Time}.", DateTimeOffset.UtcNow);

                try
                {
                    await Task.Delay(TimeSpan.FromMinutes(intervalMinutes), stoppingToken).ConfigureAwait(false);
                }
                catch (OperationCanceledException)
                {
                    // cancelled while waiting
                    break;
                }
            }

            _logger.LogInformation("GitHubAnalyticsWorker stopped.");
        }

        private void LogRepositorySummary(List<RepositoryNode> repos)
        {
            foreach (var r in repos)
            {
                _logger.LogInformation("Repo: {Name}, PRs: {PrCount}, Commits: {CommitCount}, Language: {Lang}",
                    r.Name, r.PullRequestCount, r.CommitCount, r.PrimaryLanguage ?? "(none)");
            }
        }
    }
}
