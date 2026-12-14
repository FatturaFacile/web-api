// <copyright file="EcommerceSupportTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Ecommerce.Channels;
using FatturaFacile.Application.Ecommerce.Common;
using FatturaFacile.Application.Ecommerce.Sync;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Ecommerce;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.Application.Ecommerce;

/// <summary>
/// The small building blocks of the e-commerce integration: status mapping, domains, errors, sync filters and order extras.
/// </summary>
public sealed class EcommerceSupportTests
{
    [Theory]
    [InlineData(CanonicalOrderStatuses.Processing, SalesOrderStatus.Confirmed)]
    [InlineData(CanonicalOrderStatuses.Completed, SalesOrderStatus.Completed)]
    [InlineData(CanonicalOrderStatuses.Cancelled, SalesOrderStatus.Cancelled)]
    [InlineData(CanonicalOrderStatuses.Pending, SalesOrderStatus.Draft)]
    [InlineData("anything", SalesOrderStatus.Draft)]
    public void LocalStatus_FollowsTheCanonicalStatus(string canonical, string expected) =>
        Assert.Equal(expected, EcommerceOrderStatusMap.LocalStatus(Settings("{}"), Order("paid", canonical)));

    [Fact]
    public void LocalStatus_PrefersTheCustomMap()
    {
        var settings = Settings(/*lang=json,strict*/ """{"order_status_map":{"paid":"shipped","odd":"bogus","num":4}}""");

        Assert.Equal(SalesOrderStatus.Shipped, EcommerceOrderStatusMap.LocalStatus(settings, Order("paid", CanonicalOrderStatuses.Pending)));
        Assert.Equal(SalesOrderStatus.Draft, EcommerceOrderStatusMap.LocalStatus(settings, Order("odd", CanonicalOrderStatuses.Pending)));
        Assert.Equal(SalesOrderStatus.Draft, EcommerceOrderStatusMap.LocalStatus(settings, Order("num", CanonicalOrderStatuses.Pending)));
        Assert.Equal(SalesOrderStatus.Confirmed, EcommerceOrderStatusMap.LocalStatus(settings, Order("unmapped", CanonicalOrderStatuses.Processing)));
    }

    [Fact]
    public void LocalStatus_IgnoresAMapThatIsNotAnObject() =>
        Assert.Equal(SalesOrderStatus.Confirmed, EcommerceOrderStatusMap.LocalStatus(Settings(/*lang=json,strict*/ """{"order_status_map":"x"}"""), Order("paid", CanonicalOrderStatuses.Processing)));

    [Theory]
    [InlineData("demo.myshopify.com", true, true)]
    [InlineData("DEMO.MyShopify.com", true, true)]
    [InlineData("shop.example.com", true, false)]
    [InlineData("example", false, false)]
    [InlineData("-bad.example.com", false, false)]
    [InlineData("exa mple.com", false, false)]
    [InlineData("https://shop.example.com", false, false)]
    [InlineData("", false, false)]
    [InlineData(null, false, false)]
    public void ShopDomain_RecognisesBareHostsAndShopifyDomains(string? domain, bool bare, bool shopify)
    {
        Assert.Equal(bare, ShopDomain.IsBareHost(domain));
        Assert.Equal(shopify, ShopDomain.IsMyShopifyDomain(domain));
    }

    [Fact]
    public void ShopDomain_RefusesAnOverlongHost() =>
        Assert.False(ShopDomain.IsBareHost(new string('a', 250) + ".example.com"));

    [Fact]
    public void Exception_DescribesEveryReason()
    {
        var context = new Dictionary<string, object?>(StringComparer.Ordinal) { ["driver"] = "x", ["field"] = "api_url", ["status"] = 503, ["operation"] = "orders" };

        Assert.Contains("\"x\"", new EcommerceException(EcommerceException.UnsupportedDriver, context).Message, StringComparison.Ordinal);
        Assert.Contains("api_url", new EcommerceException(EcommerceException.MissingConfiguration, context).Message, StringComparison.Ordinal);
        Assert.Contains("503", new EcommerceException(EcommerceException.HttpError, context).Message, StringComparison.Ordinal);
        Assert.Contains("public", new EcommerceException(EcommerceException.InvalidUrl, context).Message, StringComparison.Ordinal);
        Assert.Contains("orders", new EcommerceException(EcommerceException.ConnectionFailed, context).Message, StringComparison.Ordinal);
        Assert.Contains("orders", new EcommerceException(EcommerceException.InvalidResponse, context).Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Exception_BecomesAnUpstreamFailureWithATranslatableCode()
    {
        var failure = EcommerceException.Because(EcommerceException.HttpError, "status", 500).ToUpstreamFailure();

        Assert.Equal("ecommerce_http_error", failure.Code);
        Assert.Empty(EcommerceException.Because(EcommerceException.InvalidUrl).Context);
        Assert.Equal(EcommerceException.InvalidResponse, new EcommerceException().Reason);
    }

    [Fact]
    public void Errors_CarryStableCodes()
    {
        Assert.Equal(EcommerceErrors.ChannelNotFound, EcommerceErrors.Channel().Code);
        Assert.Equal(EcommerceErrors.UnknownChannel, EcommerceErrors.Unknown().Code);
        Assert.Equal(EcommerceErrors.InvalidSignature, EcommerceErrors.BadSignature().Code);
        Assert.Equal(EcommerceErrors.WebhookExpired, EcommerceErrors.Expired().Code);
        Assert.Equal(EcommerceErrors.ChannelNameTaken, EcommerceErrors.ChannelName().Code);
        Assert.Equal(EcommerceErrors.ChannelInactive, EcommerceErrors.Inactive().Code);
    }

    [Fact]
    public void SyncFilters_DefaultToOrdersAndStock()
    {
        Assert.Equal(["orders", "stock"], new SyncEcommerceChannelCommand(Guid.NewGuid()).Effective());
        Assert.Equal(["products", "orders"], new SyncEcommerceChannelCommand(Guid.NewGuid()) { Filters = new Optional<IReadOnlyList<string>?>(["products", "orders", "products"]) }.Effective());
        Assert.Empty(new SyncEcommerceChannelCommand(Guid.NewGuid()) { Filters = new Optional<IReadOnlyList<string>?>(value: null) }.Effective());
    }

    [Theory]
    [InlineData(new string[0], false)]
    [InlineData(new[] { "orders" }, true)]
    [InlineData(new[] { "orders", "warp" }, false)]
    public void SyncValidator_OnlyAcceptsKnownFilters(string[] filters, bool valid)
    {
        var command = new SyncEcommerceChannelCommand(Guid.NewGuid()) { Filters = new Optional<IReadOnlyList<string>?>(filters) };

        Assert.Equal(valid, new SyncEcommerceChannelCommandValidator().Validate(command).IsValid);
    }

    [Fact]
    public void SyncValidator_AcceptsAMissingFilterList() =>
        Assert.True(new SyncEcommerceChannelCommandValidator().Validate(new SyncEcommerceChannelCommand(Guid.NewGuid())).IsValid);

    [Fact]
    public void OrderExtra_RemembersTheShopStatusAndUnresolvedLines()
    {
        var mapping = new EcommerceMapping(Guid.NewGuid(), EcommerceEntityTypes.Order, Guid.NewGuid(), "7")
        {
            ExtraDataJson = EcommerceOrderExtra.Write(previous: null, Order("paid", CanonicalOrderStatuses.Processing), unresolved: 2),
        };

        Assert.Equal("paid", EcommerceOrderExtra.Read(mapping, "status"));
        Assert.Equal("#7", EcommerceOrderExtra.Read(mapping, "number"));
        Assert.Null(EcommerceOrderExtra.Read(mapping, "unresolved_lines"));
        mapping.ExtraDataJson = EcommerceOrderExtra.Write(mapping, Order("shipped", CanonicalOrderStatuses.Completed), unresolved: 9);
        Assert.Equal("shipped", EcommerceOrderExtra.Read(mapping, "status"));
        Assert.Contains("\"unresolved_lines\":2", mapping.ExtraDataJson, StringComparison.Ordinal);
        Assert.Null(EcommerceOrderExtra.Read(new EcommerceMapping(Guid.NewGuid(), EcommerceEntityTypes.Order, Guid.NewGuid(), "8"), "status"));
    }

    [Fact]
    public void ChannelContext_ReadsCredentialsSettingsAndTheApiRoot()
    {
        var context = new EcommerceChannelContext(
            Guid.NewGuid(),
            EcommerceDrivers.WooCommerce,
            "https://shop.test/api/",
            new Dictionary<string, string>(StringComparer.Ordinal) { ["key"] = "v", ["blank"] = string.Empty },
            Settings(/*lang=json,strict*/ """{"s":"text","n":5,"b":true,"e":"","o":{}}"""),
            WebhookSecret: null);

        Assert.Equal("v", context.Credential("key"));
        _ = Assert.Throws<EcommerceException>(() => context.Credential("blank"));
        _ = Assert.Throws<EcommerceException>(() => context.Credential("absent"));
        Assert.Equal("text", context.Setting("s"));
        Assert.Equal("5", context.Setting("n"));
        Assert.Null(context.Setting("b"));
        Assert.Null(context.Setting("e"));
        Assert.Null(context.Setting("o"));
        Assert.Null(context.Setting("absent"));
        Assert.Equal("https://shop.test/api", context.RequireApiRoot());
        _ = Assert.Throws<EcommerceException>(() => (context with { ApiUrl = null }).RequireApiRoot());
    }

    [Fact]
    public void WebhookCall_ReadsHeadersWithoutRegardToCase()
    {
        var call = new EcommerceWebhookCall(new byte[] { 1, 2, 3 }, new Dictionary<string, string>(StringComparer.Ordinal) { ["X-Sig"] = "abc", ["X-Empty"] = string.Empty });

        Assert.Equal("abc", call.Header("x-sig"));
        Assert.Null(call.Header("x-empty"));
        Assert.Null(call.Header("x-none"));
        Assert.Equal(3, call.Body.Length);
    }

    [Fact]
    public void GeneratedSecrets_AreLongAndDifferent()
    {
        var first = EcommerceChannelSecrets.GenerateWebhookSecret();

        Assert.True(first.Length >= 32);
        Assert.NotEqual(first, EcommerceChannelSecrets.GenerateWebhookSecret());
    }

    private static Dictionary<string, JsonElement> Settings(string json) =>
        JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(json)!;

    private static RemoteOrder Order(string status, string canonical) =>
        new(
            "7",
            "#7",
            status,
            canonical,
            "EUR",
            new DateOnly(2026, 3, 1),
            new RemoteCustomer(RemoteId: null, "a@b.test", "A", "B", string.Empty, string.Empty, new RemoteAddress(string.Empty, string.Empty, string.Empty, string.Empty, string.Empty)),
            []);
}
