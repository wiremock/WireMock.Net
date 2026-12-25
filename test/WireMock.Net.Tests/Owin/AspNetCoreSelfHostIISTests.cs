// Copyright © WireMock.Net

#if !NET48
using System.Net.Http;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;
using WireMock.Server;
using WireMock.Settings;
using WireMock.Util;

namespace WireMock.Net.Tests.Owin;

// The environment variables apply to the whole process, so no other server may start meanwhile.
[CollectionDefinition(nameof(AspNetCoreSelfHostIISTests), DisableParallelization = true)]
[Collection(nameof(AspNetCoreSelfHostIISTests))]
public class AspNetCoreSelfHostIISTests : IDisposable
{
    private const string Token = "8c5f7c0e-0f43-4a4e-9f0d-2f3f1f6a7b1c";

    private readonly int _assignedPort = PortUtils.FindFreeTcpPort();
    private readonly Dictionary<string, string?> _previousValues = [];

    public AspNetCoreSelfHostIISTests()
    {
        // What the ASP.NET Core Module in IIS sets when it starts an out-of-process application.
        SetEnvironmentVariable("ASPNETCORE_PORT", _assignedPort.ToString());
        SetEnvironmentVariable("ASPNETCORE_APPL_PATH", "/");
        SetEnvironmentVariable("ASPNETCORE_TOKEN", Token);
        SetEnvironmentVariable("ASPNETCORE_HOSTINGSTARTUPASSEMBLIES", "Microsoft.AspNetCore.Server.IISIntegration");
    }

    [Fact]
    public async Task WireMockServer_BehindIIS_ShouldListenOnTheAssignedPort()
    {
        // Arrange
        using var server = WireMockServer.Start(new WireMockServerSettings { Urls = ["http://localhost:0"] });
        server.Given(Request.Create().WithPath("/test").UsingGet()).RespondWith(Response.Create().WithBody("OK"));

        using var client = new HttpClient();
        client.DefaultRequestHeaders.Add("MS-ASPNETCORE-TOKEN", Token);

        // Act
        var port = server.Port;
        var body = await client.GetStringAsync($"http://127.0.0.1:{port}/test", TestContext.Current.CancellationToken);

        // Assert
        port.Should().Be(_assignedPort);
        body.Should().Be("OK");
    }

    public void Dispose()
    {
        foreach (var (name, value) in _previousValues)
        {
            Environment.SetEnvironmentVariable(name, value);
        }
    }

    private void SetEnvironmentVariable(string name, string value)
    {
        _previousValues[name] = Environment.GetEnvironmentVariable(name);
        Environment.SetEnvironmentVariable(name, value);
    }
}
#endif
