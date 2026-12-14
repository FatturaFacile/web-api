// <copyright file="EcommerceChannelWriterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Ecommerce.Channels;
using FatturaFacile.Application.Exceptions;

namespace FatturaFacile.UnitTests.Application.Ecommerce;

/// <summary>
/// The merge of credentials and settings and the check that a channel can work.
/// </summary>
public sealed class EcommerceChannelWriterTests
{
    private static readonly IReadOnlyDictionary<string, string> Stored = new Dictionary<string, string>(StringComparer.Ordinal) { ["consumer_key"] = "k", ["consumer_secret"] = "s" };

    [Fact]
    public void MergeCredentials_KeepsStoredValuesAndAppliesTheSentOnes()
    {
        var sent = new Dictionary<string, string?>(StringComparer.Ordinal) { ["consumer_key"] = "new", ["extra"] = "x", ["consumer_secret"] = null };

        var merged = EcommerceChannelWriter.MergeCredentials(Stored, sent);

        Assert.Equal("new", merged["consumer_key"]);
        Assert.Equal("x", merged["extra"]);
        Assert.False(merged.ContainsKey("consumer_secret"));
        Assert.Equal(2, Stored.Count);
    }

    [Fact]
    public void MergeCredentials_WithoutAnythingSent_ReturnsTheStoredValues() =>
        Assert.Equal(Stored, EcommerceChannelWriter.MergeCredentials(Stored, sent: null));

    [Theory]
    [InlineData("woocommerce", "https://shop.test", "consumer_key,consumer_secret", true)]
    [InlineData("woocommerce", null, "consumer_key,consumer_secret", false)]
    [InlineData("woocommerce", "https://shop.test", "consumer_key", false)]
    [InlineData("prestashop", "https://shop.test", "api_key", true)]
    [InlineData("prestashop", "https://shop.test", "", false)]
    [InlineData("prestashop", null, "api_key", false)]
    [InlineData("shopify", null, "access_token,shop_domain", true)]
    [InlineData("shopify", "https://demo.myshopify.com", "access_token", true)]
    [InlineData("shopify", null, "access_token", false)]
    [InlineData("shopify", "https://demo.myshopify.com", "", false)]
    public void RequireWorkingConfiguration_ChecksTheCredentialsOfTheDriver(string driver, string? apiUrl, string keys, bool works)
    {
        var credentials = keys.Split(',', StringSplitOptions.RemoveEmptyEntries).ToDictionary(k => k, _ => "value", StringComparer.Ordinal);

        if (works)
        {
            EcommerceChannelWriter.RequireWorkingConfiguration(driver, credentials, apiUrl);
        }
        else
        {
            _ = Assert.Throws<RequestValidationException>(() => EcommerceChannelWriter.RequireWorkingConfiguration(driver, credentials, apiUrl));
        }
    }

    [Fact]
    public void RequireWorkingConfiguration_TreatsBlankCredentialsAsMissing()
    {
        var credentials = new Dictionary<string, string>(StringComparer.Ordinal) { ["api_key"] = string.Empty };

        var error = Assert.Throws<RequestValidationException>(() => EcommerceChannelWriter.RequireWorkingConfiguration("prestashop", credentials, "https://shop.test"));

        Assert.Contains("credentials.api_key", error.Errors.Keys);
    }

    [Fact]
    public void MergeSettings_OverlaysTheSentKeys()
    {
        var stored = Settings(/*lang=json,strict*/ """{"currency":"EUR","language_id":1}""");
        var sent = Settings(/*lang=json,strict*/ """{"currency":"CHF","location_id":"a"}""");

        var json = EcommerceChannelWriter.MergeSettings(stored, sent);

        var merged = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(json!)!;
        Assert.Equal("CHF", merged["currency"].GetString());
        Assert.Equal(1, merged["language_id"].GetInt32());
        Assert.Equal("a", merged["location_id"].GetString());
    }

    [Fact]
    public void MergeSettings_OfNothing_IsNull() =>
        Assert.Null(EcommerceChannelWriter.MergeSettings(Settings("{}"), sent: null));

    [Fact]
    public void MergeSettings_WithoutAnUpdate_KeepsTheStoredOnes()
    {
        var json = EcommerceChannelWriter.MergeSettings(Settings(/*lang=json,strict*/ """{"currency":"EUR"}"""), sent: null);

        Assert.Contains("EUR", json, StringComparison.Ordinal);
    }

    private static Dictionary<string, JsonElement> Settings(string json) =>
        JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(json)!;
}
