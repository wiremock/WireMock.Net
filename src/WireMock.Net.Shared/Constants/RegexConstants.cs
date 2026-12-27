// Copyright © WireMock.Net

using System;

namespace WireMock.Constants;

/// <summary>
/// Some constants for Regex.
/// </summary>
internal static class RegexConstants
{
    /// <summary>
    /// The default timeout for regex operations, in milliseconds.
    /// </summary>
    public const int DefaultTimeoutMilliseconds = 10_000;

    /// <summary>
    /// The default timeout for regex operations.
    /// </summary>
    public static readonly TimeSpan DefaultTimeout = TimeSpan.FromMilliseconds(DefaultTimeoutMilliseconds);
}