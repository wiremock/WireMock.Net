// Copyright © WireMock.Net

using WireMock.Models;
using WireMock.Util;

namespace WireMock.Net.Tests;

public class RequestMessageTests
{
    private const string ClientIp = "::1";

    [Fact]
    public void RequestMessage_Method_Should_BeSame()
    {
        // given
        var request = new RequestMessage(new UrlDetails("http://localhost/foo"), "posT", ClientIp);

        // then
        request.Method.Should().Be("posT");
    }

    [Fact]
    public void RequestMessage_ParseQuery_NoKeys()
    {
        // given
        var request = new RequestMessage(new UrlDetails("http://localhost/foo"), "POST", ClientIp);

        // then
        request.GetParameter("not_there").Should().BeNull();
    }

    [Fact]
    public void RequestMessage_ParseQuery_SingleKey_SingleValue()
    {
        // Assign
        var request = new RequestMessage(new UrlDetails("http://localhost?foo=bar"), "POST", ClientIp);

        // Assert
        request.GetParameter("foo").Should().ContainSingle("bar");
    }

    [Fact]
    public void RequestMessage_ParseQuery_SingleKey_SingleValue_WithIgnoreCase()
    {
        // Assign
        var request = new RequestMessage(new UrlDetails("http://localhost?foo=bar"), "POST", ClientIp);

        // Assert
        request.GetParameter("FoO", true).Should().ContainSingle("bar");
    }

    [Fact]
    public void RequestMessage_ParseQuery_MultipleKeys_MultipleValues()
    {
        // Assign
        var request = new RequestMessage(new UrlDetails("http://localhost?key=1&key=2"), "POST", ClientIp);

        // Assert
        request.GetParameter("key").Should().Contain("1");
        request.GetParameter("key").Should().Contain("2");
    }

    [Fact]
    public void RequestMessage_ParseQuery_SingleKey_MultipleValuesCommaSeparated()
    {
        // Assign
        var request = new RequestMessage(new UrlDetails("http://localhost?key=1,2,3"), "POST", ClientIp);

        // Assert
        request.GetParameter("key").Should().Contain("1");
        request.GetParameter("key").Should().Contain("2");
        request.GetParameter("key").Should().Contain("3");
    }

    [Fact]
    public void RequestMessage_ParseQuery_SingleKey_MultipleValues()
    {
        // Assign
        var request = new RequestMessage(new UrlDetails("http://localhost?key=1,2&foo=bar&key=3"), "POST", ClientIp);

        // Assert
        request.GetParameter("key").Should().Contain("1");
        request.GetParameter("key").Should().Contain("2");
        request.GetParameter("key").Should().Contain("3");
    }

    [Fact]
    public void RequestMessage_TryGetMultipartMimeHeader_WithMultipartContentType()
    {
        // Arrange
        var contentType = "  MULTIPART/form-data; boundary=boundary";
        var body = new BodyData();
        var headers = new Dictionary<string, string[]> { { "Content-Type", [contentType] } };
        var request = new RequestMessage(new UrlDetails("http://localhost/foo"), "POST", ClientIp, body, headers);

        // Act
        var result = request.TryGetMultipartMimeHeader(out var contentTypeHeader);

        // Assert
        result.Should().BeTrue();
        contentTypeHeader.Should().ContainSingle(contentType);
    }

    [Fact]
    public void RequestMessage_TryGetMultipartMimeHeader_WithNonMultipartContentType()
    {
        // Arrange
        var body = new BodyData();
        var headers = new Dictionary<string, string[]> { { "Content-Type", ["application/json"] } };
        var request = new RequestMessage(new UrlDetails("http://localhost/foo"), "POST", ClientIp, body, headers);

        // Act
        var result = request.TryGetMultipartMimeHeader(out var contentTypeHeader);

        // Assert
        result.Should().BeFalse();
        contentTypeHeader.Should().BeNull();
    }
}