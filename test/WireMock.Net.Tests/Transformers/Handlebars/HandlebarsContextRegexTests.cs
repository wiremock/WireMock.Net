// Copyright © WireMock.Net

using Moq;
using WireMock.Handlers;
using WireMock.Settings;
using WireMock.Transformers.Handlebars;

namespace WireMock.Net.Tests.Transformers.Handlebars;

public class HandlebarsContextRegexTests
{
    [Theory]
    [InlineData("{{value}}", 42)]
    [InlineData("{{value}} {{value}}", "42 42")]
    [InlineData("plain text", "plain text")]
    [InlineData("before {{value}} after", "before 42 after")]
    public void ParseAndEvaluate_PreservesEvaluationAndRendering(string text, object expected)
    {
        var settings = new WireMockServerSettings { FileSystemHandler = Mock.Of<IFileSystemHandler>() };
        var context = new HandlebarsContextFactory(settings).Create();

        context.ParseAndEvaluate(text, new { value = 42 }).Should().Be(expected);
    }
}
