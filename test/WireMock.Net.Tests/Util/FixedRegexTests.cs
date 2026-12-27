// Copyright © WireMock.Net

using System.Reflection;
using System.Text.RegularExpressions;
using WireMock.Authentication;
using WireMock.Transformers.Handlebars;
using WireMock.Util;

namespace WireMock.Net.Tests.Util;

public class FixedRegexTests
{
    [Fact]
    public void FixedExpressions_HaveFiniteTimeouts()
    {
        var tenantRegex = (Regex)typeof(AzureADAuthenticationMatcher)
            .GetField("ExtractTenantIdRegex", BindingFlags.NonPublic | BindingFlags.Static)!.GetValue(null)!;
        var wildcardRegex = GetRegex(typeof(HttpStatusRangeParser), "WildcardRegex");
        var handlebarsRegex = GetRegex(typeof(HandlebarsContext), "TryEvaluateRegex");

        foreach (var regex in new[] { tenantRegex, wildcardRegex, handlebarsRegex })
        {
            Assert.Equal(TimeSpan.FromSeconds(10), regex.MatchTimeout);
        }
    }

#if NET8_0_OR_GREATER
    [Theory]
    [InlineData(typeof(AzureADAuthenticationMatcher), "GeneratedTenantIdRegex")]
    [InlineData(typeof(AzureADAuthenticationMatcher), "GeneratedBearerPrefixRegex")]
    [InlineData(typeof(HttpStatusRangeParser), "WildcardRegex")]
    [InlineData(typeof(HandlebarsContext), "TryEvaluateRegex")]
    public void ModernFrameworks_UseGeneratedExpressionsWithTimeout(Type type, string method)
    {
        var regex = GetRegex(type, method);

        Assert.NotEqual(typeof(Regex), regex.GetType());
        Assert.Equal(TimeSpan.FromSeconds(10), regex.MatchTimeout);
    }
#endif

    private static Regex GetRegex(Type type, string method)
    {
        return (Regex)type.GetMethod(method, BindingFlags.NonPublic | BindingFlags.Static)!.Invoke(null, null)!;
    }
}
