// Copyright © WireMock.Net

using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;
using Moq;
using WireMock.Authentication;

namespace WireMock.Net.Tests.Authentication;

public class AzureADAuthenticationRegexTests
{
    [Theory]
    [InlineData("https://sts.windows.net/01234567-89ab-cdef-0123-456789abcdef/", true)]
    [InlineData("HTTPS://LOGIN.MICROSOFTONLINE.COM/01234567-89AB-CDEF-0123-456789ABCDEF/v2.0", true)]
    [InlineData("https://login.microsoftonline.com/other.example/v2.0", false)]
    [InlineData("https://example.com/01234567-89ab-cdef-0123-456789abcdef/", false)]
    public void IsMatch_ValidatesIssuerAndRemovesBearerPrefixes(string issuer, bool expected)
    {
        var handler = new IssuerValidatingTokenHandler(issuer);
        var manager = new Mock<IConfigurationManager<OpenIdConnectConfiguration>>();
        manager.Setup(m => m.GetConfigurationAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new OpenIdConnectConfiguration());
        var sut = new AzureADAuthenticationMatcher(handler, manager.Object, "01234567-89ab-cdef-0123-456789abcdef", "audience");

        var result = sut.IsMatch("bEaReR firstBEARER second");

        Assert.Equal("firstsecond", handler.Token);
        Assert.Equal(expected ? 1.0 : 0.0, result.Score);
        Assert.Equal(!expected, result.Exception != null);
    }

    [Theory]
    [InlineData("")]
    [InlineData("tr-TR")]
    public void IsMatch_RemovesBearerPrefixesInCurrentCulture(string cultureName)
    {
        var originalCulture = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(cultureName);
            var handler = new IssuerValidatingTokenHandler("https://sts.windows.net/01234567-89ab-cdef-0123-456789abcdef/");
            var manager = new Mock<IConfigurationManager<OpenIdConnectConfiguration>>();
            manager.Setup(m => m.GetConfigurationAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new OpenIdConnectConfiguration());
            var sut = new AzureADAuthenticationMatcher(handler, manager.Object, "01234567-89ab-cdef-0123-456789abcdef", "audience");

            var result = sut.IsMatch("bEaReR token");

            Assert.Equal("token", handler.Token);
            Assert.Equal(1.0, result.Score);
        }
        finally
        {
            CultureInfo.CurrentCulture = originalCulture;
        }
    }

    private sealed class IssuerValidatingTokenHandler(string issuer) : JwtSecurityTokenHandler
    {
        public string? Token { get; private set; }

        public override ClaimsPrincipal ValidateToken(string token, TokenValidationParameters validationParameters, out SecurityToken validatedToken)
        {
            Token = token;
            validatedToken = new JwtSecurityToken();
            validationParameters.IssuerValidator(issuer, validatedToken, validationParameters);
            return new ClaimsPrincipal();
        }
    }
}
