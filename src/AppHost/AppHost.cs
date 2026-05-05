using Microsoft.Extensions.DependencyInjection;

var builder = DistributedApplication.CreateBuilder(args);

// PostgreSQL database
var db = builder.AddPostgres("arcanum-db")
    .WithPgAdmin();

// Demo #1 + #3: In development, the DataLoader project applies migrations and seeds data.
// In publish mode, swap to the EF Bundle Dockerfile — a self-contained efbundle container.
// https://aspire.dev/integrations/databases/efcore/migrations/#option-1-separate-migration-services-recommended
// https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/applying#bundles
if (builder.ExecutionContext.IsPublishMode)
{
    var dataLoader = builder.AddDockerfile("data-loader", "src/DataBundle")
        .WithReference(db)
        .WaitFor(db);

    builder.AddProject<Projects.TomeApi>("tome-api")
        .WithReference(db)
        .WaitForCompletion(dataLoader)
        .WithHttpHealthCheck("/alive");
}
else
{
    var dataLoader = builder.AddProject<Projects.DataLoader>("data-loader")
        .WithReference(db)
        .WaitFor(db);

    builder.AddProject<Projects.TomeApi>("tome-api")
        .WithReference(db)
        .WaitForCompletion(dataLoader)
        .WithHttpHealthCheck("/alive");

    // Demo #2: Custom dashboard command using IInteractionService to add a new EF Core migration
    dataLoader.WithCommand(
        name: "add-migration",
        displayName: "Add Migration",
        executeCommand: async context =>
        {
            IInteractionService interactionService = context.ServiceProvider
                .GetRequiredService<IInteractionService>();

            if (!interactionService.IsAvailable)
            {
                return CommandResults.Failure("Interaction service is not available.");
            }

            var result = await interactionService.PromptInputsAsync(
                title: "📜 Add EF Core Migration",
                message: "Enter a name for the new migration. It will be added to the Core project using DataLoader as the startup project.",
                inputs:
                [
                    new()
                    {
                        Name = "Migration Name",
                        InputType = InputType.Text,
                        Required = true,
                        Placeholder = "e.g. AddSpellDamageProperty"
                    }
                ]);

            if (result.Canceled)
            {
                return CommandResults.Failure("Migration canceled.");
            }

            var migrationName = result.Data[0].Value;
            if (string.IsNullOrWhiteSpace(migrationName))
            {
                return CommandResults.Failure("Migration name cannot be empty.");
            }

            var process = new System.Diagnostics.Process
            {
                StartInfo = new System.Diagnostics.ProcessStartInfo
                {
                    FileName = "dotnet",
                    Arguments = $"ef migrations add {migrationName} --project src/Core --startup-project src/DataLoader --context TomesDbContext",
                    WorkingDirectory = System.IO.Path.GetFullPath(
                        System.IO.Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..")),
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true
                }
            };

            process.Start();
            await process.WaitForExitAsync();

            return process.ExitCode == 0
                ? CommandResults.Success()
                : CommandResults.Failure($"dotnet ef migrations add failed with exit code {process.ExitCode}.");
        },
        commandOptions: new CommandOptions
        {
            IconName = "DocumentAdd",
            IconVariant = IconVariant.Filled,
            IsHighlighted = true
        });
}

await builder.Build().RunAsync();
