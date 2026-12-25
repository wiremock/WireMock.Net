using AspireApp1.AppHost;

var builder = DistributedApplication.CreateBuilder(args);

// var apiService = builder.AddDotnetProject("apiservice", "../AspireApp1.ApiService/AspireApp1.ApiService.csproj");

var mappingsPath = Path.Combine(Directory.GetCurrentDirectory(), "__admin", "mappings");

//IResourceBuilder<WireMockServerResource> apiService1 = builder
//    //.AddWireMock("apiservice", WireMockServerArguments.DefaultPort)
//    .AddWireMock("apiservice1", "http://*:8081", "grpc://*:9091")
//    .AsHttp2Service()
//    .WithMappingsPath(mappingsPath)
//    .WithReadStaticMappings()
//    .WithWatchStaticMappings()
//    .WithApiMappingBuilder(WeatherForecastApiMock.BuildAsync);

IResourceBuilder<WireMockServerResource> apiService2 = builder
    .AddWireMock("apiservice", async args =>
    {
        args.WithAdditionalUrls("http://*:8081", "grpc://*:9093");
        args.WithProtoDefinition("my-greeter", await File.ReadAllTextAsync(Path.Combine(mappingsPath, "greet.proto")));
    })
    .AsHttp2Service()
    .WithMappingsPath(mappingsPath)
    .WithWatchStaticMappings()
    .WithApiMappingBuilder(WeatherForecastApiMock.BuildAsync)
    .WithOpenTelemetry(); // Enable OpenTelemetry tracing for Aspire dashboard

//var apiServiceUsedForDocs = builder
//    .AddWireMock("apiservice1", WireMockServerArguments.DefaultPort)
//    .WithApiMappingBuilder(adminApiBuilder =>
//    {
//        var summaries = new[]
//        {
//            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
//        };

//        adminApiBuilder.Given(b => b
//            .WithRequest(request => request
//                .UsingGet()
//                .WithPath("/weatherforecast2")
//            )
//            .WithResponse(response => response
//                .WithHeaders(h => h.Add("Content-Type", "application/json"))
//                .WithBodyAsJson(() => Enumerable.Range(1, 5).Select(index =>
//                        new WeatherForecast
//                        (
//                            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
//                            Random.Shared.Next(-20, 55),
//                            "WireMock.Net : " + summaries[Random.Shared.Next(summaries.Length)]
//                        ))
//                    .ToArray())
//            )
//        );

//        return Task.CompletedTask;
//    });

builder.AddDotnetProject("webfrontend", "../AspireApp1.Web/AspireApp1.Web.csproj")
    .WithExternalHttpEndpoints()
    .WithReference(apiService2)
    .WaitFor(apiService2);

await builder.Build().RunAsync();