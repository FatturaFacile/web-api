// <copyright file="ShopFixtures.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using FatturaFacile.Application.Ecommerce.Common;

namespace FatturaFacile.IntegrationTests.Ecommerce;

/// <summary>Builds the channel contexts, deliveries and products of the driver tests.</summary>
internal static class ShopFixtures
{
    /// <summary>The webhook secret of the channels.</summary>
    public const string Secret = "0123456789abcdef0123456789abcdef";

    /// <summary>The moment of the test clock.</summary>
    public static readonly DateTimeOffset Now = new(2026, 5, 6, 12, 0, 0, TimeSpan.Zero);

    public static Dictionary<string, string> Credentials() => new(StringComparer.Ordinal)
    {
        ["consumer_key"] = "ck",
        ["consumer_secret"] = "cs",
        ["access_token"] = "token",
        ["shop_domain"] = "Demo.MyShopify.com",
        ["api_key"] = "key",
    };

    public static EcommerceChannelContext Context(
        string driver,
        string? apiUrl,
        IReadOnlyDictionary<string, string>? credentials = null,
        params (string Name, string Value)[] settings) =>
        new(
            Guid.NewGuid(),
            driver,
            apiUrl,
            credentials ?? Credentials(),
            settings.ToDictionary(s => s.Name, s => JsonSerializer.SerializeToElement(s.Value), StringComparer.Ordinal),
            Secret);

    public static EcommerceWebhookCall Call(string body, params (string Name, string Value)[] headers) =>
        new(Encoding.UTF8.GetBytes(body), headers.ToDictionary(h => h.Name, h => h.Value, StringComparer.Ordinal));

    public static string Base64Signature(string body) =>
        Convert.ToBase64String(HMACSHA256.HashData(Encoding.UTF8.GetBytes(Secret), Encoding.UTF8.GetBytes(body)));

    public static Dictionary<string, string?> Extra(params (string Name, string? Value)[] values) =>
        values.ToDictionary(v => v.Name, v => v.Value, StringComparer.Ordinal);

    public static PushVariant Variant(string sku, decimal price, decimal stock, params (string Name, string Value)[] attributes) =>
        new(Guid.NewGuid(), sku, price, stock, attributes.ToDictionary(a => a.Name, a => a.Value, StringComparer.Ordinal));

    public static PushProduct Product(string sku, decimal price, decimal stock, params PushVariant[] variants) =>
        new(Guid.NewGuid(), sku, "Name " + sku, "About " + sku, price, stock, variants);
}
