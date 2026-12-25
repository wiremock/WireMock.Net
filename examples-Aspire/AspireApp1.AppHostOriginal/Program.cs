var builder = DistributedApplication.CreateBuilder(args);

var apiService = builder.AddDotnetProject("apiservice", "../AspireApp1.ApiService/AspireApp1.ApiService.csproj");

builder.AddDotnetProject("webfrontend", "../AspireApp1.Web/AspireApp1.Web.csproj")
    .WithExternalHttpEndpoints()
    .WithReference(apiService);

await builder.Build().RunAsync();