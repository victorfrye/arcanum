var builder = DistributedApplication.CreateBuilder(args);

var db = builder.AddPostgres("arcanum-db")
    .WithPgAdmin();

var dataLoader = builder.AddProject<Projects.DataLoader>("data-loader")
    .WithReference(db)
    .WaitFor(db);

var tomeApi = builder.AddProject<Projects.TomeApi>("tome-api")
    .WithReference(db)
    .WaitForCompletion(dataLoader)
    .WithHttpHealthCheck("/alive");

await builder.Build().RunAsync();
