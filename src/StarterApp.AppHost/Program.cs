var builder = DistributedApplication.CreateBuilder(args);

var apiService = builder.AddProject<Projects.StarterApp_ApiService>("apiservice")
    .WithHttpHealthCheck("/health");

builder.AddProject<Projects.StarterApp_Web>("webfrontend")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health")
    .WithReference(apiService)
    .WaitFor(apiService);

await builder
    .Build()
    .RunAsync()
    .ConfigureAwait(false);
