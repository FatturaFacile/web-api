// <copyright file="SsoValidationRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;

namespace FatturaFacile.Application.Iam.Sso;

/// <summary>
/// Field rules shared by the single sign-on and SAML settings validators.
/// </summary>
public static partial class SsoValidationRules
{
    [GeneratedRegex(@"^(?!-)[A-Za-z0-9-]+(\.[A-Za-z0-9-]+)+$", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 250)]
    private static partial Regex DomainPattern { get; }

    /// <summary>
    /// Determines whether a value is a DNS domain such as "example.com".
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> for a domain with at least two labels.</returns>
    public static bool IsDomain(string? value) => value?.Length is <= 253 && DomainPattern.IsMatch(value);

    /// <summary>
    /// Determines whether a value is an absolute HTTPS URL (plain HTTP is accepted for loopback hosts only).
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> when the URL is acceptable.</returns>
    public static bool IsSecureUrl(string? value) =>
        Uri.TryCreate(value, UriKind.Absolute, out var uri)
        && string.IsNullOrEmpty(uri.UserInfo)
        && HasSecureScheme(uri);

    /// <summary>
    /// Determines whether a scope list contains the "openid" scope.
    /// </summary>
    /// <param name="scopes">The space separated scopes.</param>
    /// <returns><see langword="true"/> when "openid" is present.</returns>
    public static bool HasOpenIdScope(string? scopes) =>
        scopes?.Split(' ', StringSplitOptions.RemoveEmptyEntries).Contains("openid", StringComparer.Ordinal) == true;

    private static bool HasSecureScheme(Uri uri) =>
        string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.Ordinal)
        || (string.Equals(uri.Scheme, Uri.UriSchemeHttp, StringComparison.Ordinal) && uri.IsLoopback);
}
