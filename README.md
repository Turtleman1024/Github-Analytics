# GitHub Analytics Worker

A simple .NET Worker Service that queries the GitHub GraphQL API and logs repository statistics for an organization or user.

## Requirements

- .NET 10 SDK
- A GitHub Personal Access Token (PAT) with read access to the repositories you want to test

## Project files of interest

- `Program.cs` — application entry and DI configuration
- `Services/GitHubGraphQLService.cs` — GraphQL client and deserialization logic
- `Workers/GitHubAnalyticsWorker.cs` — background worker that runs the collection loop
- `Options/GitHubOptions.cs` — GitHub configuration model
- `appsettings.json` / `appsettings.Development.json` — configuration (do NOT commit secrets)
- `.gitignore` — included to exclude build artifacts and local secrets

## Configuration (recommended)

Do NOT put your PAT in a committed file. Use user-secrets or environment variables.

Using user-secrets (local development):

1. From the project folder:

```bash
dotnet user-secrets init
dotnet user-secrets set "GitHub:Token" "ghp_<your-token>"
dotnet user-secrets set "GitHub:Organization" "your-github-username-or-org"
```

2. Confirm values:

```bash
dotnet user-secrets list
```

Using environment variables (alternative):

- PowerShell:

```powershell
$Env:GitHub__Token = 'ghp_<your-token>'
$Env:GitHub__Organization = 'your-github-username'
```

- Bash:

```bash
export GitHub__Token='ghp_<your-token>'
export GitHub__Organization='your-github-username'
```

If you prefer a quick local file, use `appsettings.Development.json` but DO NOT commit it.

## Run

Restore, build and run:

```bash
dotnet restore
dotnet build
dotnet run
```

The worker logs start/stop messages and repository counts to the console.

## Test with personal repos

Two options were implemented in the project:

- The code uses `repositoryOwner(login: $org)` so you can set `GitHub:Organization` to your GitHub **username** to query your personal repositories.
- Alternatively you can change the code to use the `viewer` query to always use the authenticated user (not required with the current setup).

Make sure your PAT has at least read access to the repositories (fine-grained token: Repositories → Read-only).

## Contributing / Notes

- Keep tokens out of source control. If you accidentally commit a token, revoke it immediately on GitHub.
- Use `git commit --amend` to add staged changes to the last commit before pushing, and use `git push --force-with-lease` only when necessary.

## License

Choose a license before publishing the repository. This project has no license currently.
