// <copyright file="EcommerceChannelValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Ecommerce.Channels;
using FatturaFacile.Application.Ecommerce.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.UnitTests.Application.Ecommerce;

/// <summary>
/// The field rules of a created or changed e-commerce channel.
/// </summary>
public sealed class EcommerceChannelValidatorTests
{
    private readonly Mock<IOutboundHostChecker> _hosts = new();
    private readonly CreateEcommerceChannelCommandValidator _create;
    private readonly UpdateEcommerceChannelCommandValidator _update;

    public EcommerceChannelValidatorTests()
    {
        _ = _hosts.Setup(h => h.IsPublicHostAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);
        _create = new CreateEcommerceChannelCommandValidator(_hosts.Object);
        _update = new UpdateEcommerceChannelCommandValidator(_hosts.Object);
    }

    [Fact]
    public async Task Create_AcceptsACompleteChannel()
    {
        var result = await _create.ValidateAsync(ValidCreate());

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Create_RequiresNameDriverAndCredentials()
    {
        var result = await _create.ValidateAsync(new CreateEcommerceChannelCommand());

        Assert.Equal(["credentials", "driver", "name"], result.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Update_DoesNotRequireAnything()
    {
        var result = await _update.ValidateAsync(new UpdateEcommerceChannelCommand(Guid.NewGuid()));

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Name_MustBeFilledAndShort()
    {
        var blank = await _update.ValidateAsync(new UpdateEcommerceChannelCommand(Guid.NewGuid()) { Name = new Optional<string?>("  ") });
        var nullName = await _update.ValidateAsync(new UpdateEcommerceChannelCommand(Guid.NewGuid()) { Name = new Optional<string?>(value: null) });
        var tooLong = await _update.ValidateAsync(new UpdateEcommerceChannelCommand(Guid.NewGuid()) { Name = new Optional<string?>(new string('n', 101)) });

        Assert.Contains(blank.Errors, e => string.Equals(e.PropertyName, "name", StringComparison.Ordinal));
        Assert.Contains(nullName.Errors, e => string.Equals(e.PropertyName, "name", StringComparison.Ordinal));
        Assert.Contains(tooLong.Errors, e => string.Equals(e.PropertyName, "name", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData(null, false)]
    [InlineData("magento", false)]
    [InlineData("woocommerce", true)]
    [InlineData("shopify", true)]
    [InlineData("prestashop", true)]
    public async Task Driver_MustBeSupported(string? driver, bool valid)
    {
        var result = await _update.ValidateAsync(new UpdateEcommerceChannelCommand(Guid.NewGuid()) { Driver = new Optional<string?>(driver) });

        Assert.Equal(valid, result.IsValid);
    }

    [Fact]
    public async Task Switches_MustBeBooleans()
    {
        var command = new UpdateEcommerceChannelCommand(Guid.NewGuid())
        {
            IsActive = new Optional<bool?>(value: null),
            SyncStockEnabled = new Optional<bool?>(value: null),
            SyncOrdersEnabled = new Optional<bool?>(value: null),
        };

        var result = await _update.ValidateAsync(command);

        Assert.Equal(["is_active", "sync_orders_enabled", "sync_stock_enabled"], result.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
    }

    [Theory]
    [InlineData("short", false)]
    [InlineData("0123456789abcdef", true)]
    public async Task WebhookSecret_NeedsEnoughCharacters(string secret, bool valid)
    {
        var result = await _update.ValidateAsync(new UpdateEcommerceChannelCommand(Guid.NewGuid()) { WebhookSecret = new Optional<string?>(secret) });

        Assert.Equal(valid, result.IsValid);
    }

    [Fact]
    public async Task WebhookSecret_HasAnUpperBound()
    {
        var result = await _update.ValidateAsync(new UpdateEcommerceChannelCommand(Guid.NewGuid()) { WebhookSecret = new Optional<string?>(new string('s', 129)) });

        Assert.Contains(result.Errors, e => string.Equals(e.PropertyName, "webhook_secret", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("https://shop.example.com", true, true)]
    [InlineData("http://shop.example.com", true, false)]
    [InlineData("https://user:pw@shop.example.com", true, false)]
    [InlineData("https://shop example.com", true, false)]
    [InlineData("ftp://shop.example.com", true, false)]
    [InlineData("not a url", true, false)]
    [InlineData("https://intranet.local", false, false)]
    public async Task ApiUrl_MustBeAPublicHttpsAddress(string url, bool publicHost, bool valid)
    {
        _ = _hosts.Setup(h => h.IsPublicHostAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(publicHost);

        var result = await _update.ValidateAsync(new UpdateEcommerceChannelCommand(Guid.NewGuid()) { ApiUrl = new Optional<string?>(url) });

        Assert.Equal(valid, result.IsValid);
    }

    [Fact]
    public async Task ApiUrl_HasALengthLimit()
    {
        var url = "https://shop.example.com/" + new string('a', 300);

        var result = await _update.ValidateAsync(new UpdateEcommerceChannelCommand(Guid.NewGuid()) { ApiUrl = new Optional<string?>(url) });

        Assert.Contains(result.Errors, e => string.Equals(e.PropertyName, "api_url", StringComparison.Ordinal));
    }

    [Fact]
    public async Task ClearingTheApiUrl_IsAllowed()
    {
        var result = await _update.ValidateAsync(new UpdateEcommerceChannelCommand(Guid.NewGuid()) { ApiUrl = new Optional<string?>(value: null) });

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Credentials_AreLimitedInLength_AndNeedAnObject()
    {
        var long500 = new Dictionary<string, string?>(StringComparer.Ordinal) { ["consumer_key"] = new string('k', 501) };
        var tooLong = await _update.ValidateAsync(new UpdateEcommerceChannelCommand(Guid.NewGuid()) { Credentials = new Optional<IReadOnlyDictionary<string, string?>?>(long500) });
        var nullCredentials = await _update.ValidateAsync(new UpdateEcommerceChannelCommand(Guid.NewGuid()) { Credentials = new Optional<IReadOnlyDictionary<string, string?>?>(value: null) });

        Assert.Contains(tooLong.Errors, e => string.Equals(e.PropertyName, "credentials.consumer_key", StringComparison.Ordinal));
        Assert.Contains(nullCredentials.Errors, e => string.Equals(e.PropertyName, "credentials", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("demo.myshopify.com", true, true)]
    [InlineData("shop.example.com", true, true)]
    [InlineData("shop.example.com", false, false)]
    [InlineData("localhost", true, false)]
    [InlineData("https://demo.myshopify.com", true, false)]
    public async Task ShopDomain_MustBeAPublicHost(string domain, bool publicHost, bool valid)
    {
        _ = _hosts.Setup(h => h.IsPublicHostAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(publicHost);
        var credentials = new Dictionary<string, string?>(StringComparer.Ordinal) { ["shop_domain"] = domain };

        var result = await _update.ValidateAsync(new UpdateEcommerceChannelCommand(Guid.NewGuid()) { Credentials = new Optional<IReadOnlyDictionary<string, string?>?>(credentials) });

        Assert.Equal(valid, result.IsValid);
    }

    [Theory]
    [InlineData(/*lang=json,strict*/ """{"order_status_map":{"paid":"confirmed"}}""", true)]
    [InlineData(/*lang=json,strict*/ """{"order_status_map":{"paid":"bogus"}}""", false)]
    [InlineData(/*lang=json,strict*/ """{"order_status_map":{"paid":3}}""", false)]
    [InlineData(/*lang=json,strict*/ """{"order_status_map":[]}""", false)]
    [InlineData(/*lang=json,strict*/ """{"order_status_map":null}""", true)]
    [InlineData(/*lang=json,strict*/ """{"api_version":"2025-01"}""", true)]
    [InlineData(/*lang=json,strict*/ """{"api_version":"2025"}""", false)]
    [InlineData(/*lang=json,strict*/ """{"api_version":5}""", false)]
    [InlineData(/*lang=json,strict*/ """{"currency":"EUR"}""", true)]
    [InlineData(/*lang=json,strict*/ """{"currency":"EURO"}""", false)]
    [InlineData(/*lang=json,strict*/ """{"currency":1}""", false)]
    [InlineData(/*lang=json,strict*/ """{"location_id":"abc"}""", true)]
    [InlineData(/*lang=json,strict*/ """{"location_id":5}""", false)]
    [InlineData(/*lang=json,strict*/ """{"location_id":"0123456789012345678901234567890"}""", false)]
    [InlineData(/*lang=json,strict*/ """{"language_id":2}""", true)]
    [InlineData(/*lang=json,strict*/ """{"language_id":0}""", false)]
    [InlineData(/*lang=json,strict*/ """{"language_id":"x"}""", false)]
    [InlineData(/*lang=json,strict*/ """{"category_id":-3}""", false)]
    [InlineData(/*lang=json,strict*/ """{"custom":"free"}""", true)]
    public async Task Settings_AreCheckedByKey(string json, bool valid)
    {
        var settings = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(json)!;

        var result = await _update.ValidateAsync(new UpdateEcommerceChannelCommand(Guid.NewGuid()) { Settings = new Optional<IReadOnlyDictionary<string, JsonElement>?>(settings) });

        Assert.Equal(valid, result.IsValid);
    }

    [Fact]
    public async Task Settings_MayBeCleared()
    {
        var result = await _update.ValidateAsync(new UpdateEcommerceChannelCommand(Guid.NewGuid()) { Settings = new Optional<IReadOnlyDictionary<string, JsonElement>?>(value: null) });

        Assert.True(result.IsValid);
    }

    private static CreateEcommerceChannelCommand ValidCreate() => new()
    {
        Name = new Optional<string?>("Shop"),
        Driver = new Optional<string?>("woocommerce"),
        ApiUrl = new Optional<string?>("https://shop.example.com"),
        Credentials = new Optional<IReadOnlyDictionary<string, string?>?>(new Dictionary<string, string?>(StringComparer.Ordinal) { ["consumer_key"] = "k", ["consumer_secret"] = "s" }),
    };
}
