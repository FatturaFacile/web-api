// <copyright file="ShopDomain.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;

namespace FatturaFacile.Application.Ecommerce.Common;

/// <summary>
/// Checks of the domain of a Shopify shop.
/// </summary>
public static partial class ShopDomain
{
    private const int MaxLength = 253;

    [GeneratedRegex(@"^[a-z0-9]([a-z0-9-]{0,61}[a-z0-9])?(\.[a-z0-9]([a-z0-9-]{0,61}[a-z0-9])?)+$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex BareHostPattern { get; }

    [GeneratedRegex(@"^[a-z0-9]([a-z0-9-]{0,61}[a-z0-9])?\.myshopify\.com$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex MyShopifyPattern { get; }

    /// <summary>
    /// Tells whether a value is a bare host name made of DNS labels only, such as "demo.myshopify.com": anything else
    /// (a path, credentials, a port) could move the request to another host.
    /// </summary>
    /// <param name="domain">The value.</param>
    /// <returns><see langword="true"/> for a bare host name.</returns>
    public static bool IsBareHost(string? domain) =>
        domain is { Length: > 0 and <= MaxLength } && BareHostPattern.IsMatch(domain);

    /// <summary>
    /// Tells whether a value is a "*.myshopify.com" domain, the address Shopify gives every shop.
    /// </summary>
    /// <param name="domain">The value.</param>
    /// <returns><see langword="true"/> for a myshopify.com domain.</returns>
    public static bool IsMyShopifyDomain(string? domain) =>
        domain is not null && MyShopifyPattern.IsMatch(domain);
}
