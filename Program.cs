using System.Net.Http.Headers;
using GitHubAnalytics;
using GitHubAnalytics.Services;
using GitHubAnalytics.Workers;
using Microsoft.Extensions.Options;

var host = Host.CreateDefaultBuilder(args)
    .ConfigureAppConfiguration((context, config) =>
    {
        // default configuration includes appsettings.json
    })
    .ConfigureServices(static (context, services) =>
    {
        var configuration = context.Configuration;

        services.Configure<GitHubOptions>(configuration.GetSection("GitHub"));
        services.Configure<WorkerOptions>(configuration.GetSection("Worker"));

        // Register GitHubGraphQLService
        services.AddHttpClient("github")
            .ConfigureHttpClient((sp, client) =>
            {
                var opts = sp.GetRequiredService<IOptions<GitHubOptions>>().Value;
                client.BaseAddress = new Uri("https://api.github.com/");
                client.DefaultRequestHeaders.UserAgent.ParseAdd("GitHubAnalyticsWorker/1.0");
                if (!string.IsNullOrWhiteSpace(opts.Token))
                {
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", opts.Token);
                }
            });

        services.AddSingleton<IGitHubGraphQLService, GitHubGraphQLService>();
        services.AddHostedService<GitHubAnalyticsWorker>();
    })
    .Build();

await host.RunAsync();

