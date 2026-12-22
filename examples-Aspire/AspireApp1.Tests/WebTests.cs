using System.Net;
using Aspire.Hosting.ApplicationModel;

namespace AspireApp1.Tests;

public class WebTests
{
    [Fact]
    public async Task AppHostRegistersWireMockAndWebFrontend()
    {
        var appHost = await DistributedApplicationTestingBuilder.CreateAsync<Projects.AspireApp1_AppHost>();

        Assert.Contains(appHost.Resources, resource => resource.Name == "apiservice" && resource is WireMockServerResource);
        Assert.Contains(appHost.Resources, resource => resource.Name == "webfrontend" && resource is Aspire.Hosting.Dotnet.DotnetProjectResource);
    }

    [Fact]
    public async Task GetWebResourceRootReturnsOkStatusCode()
    {
        // Arrange
        var appHost = await DistributedApplicationTestingBuilder.CreateAsync<Projects.AspireApp1_AppHost>();
        await using var app = await appHost.BuildAsync();
        await app.StartAsync();

        // Act
        var httpClient = app.CreateHttpClient("webfrontend");
        var response = await httpClient.GetAsync("/");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
