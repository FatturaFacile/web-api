// <copyright file="EcommerceDomainTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Dashboard;
using FatturaFacile.Domain.Ecommerce;

namespace FatturaFacile.UnitTests.Domain.Ecommerce;

/// <summary>
/// The e-commerce channel, its mappings and the dashboard layout.
/// </summary>
public sealed class EcommerceDomainTests
{
    [Fact]
    public void Channel_StartsActiveAndSyncing()
    {
        var channel = new EcommerceChannel("  Main  ", EcommerceDrivers.Shopify, "protected");

        Assert.Equal("Main", channel.Name);
        Assert.Equal(EcommerceDrivers.Shopify, channel.Driver);
        Assert.True(channel.IsActive && channel.SyncStockEnabled && channel.SyncOrdersEnabled);
        Assert.Null(channel.LastSyncAt);
        Assert.Null(channel.ApiUrl);
    }

    [Fact]
    public void Channel_ChangesItsDetails()
    {
        var channel = new EcommerceChannel("Main", EcommerceDrivers.Shopify, "protected");

        channel.Rename(" Renamed ");
        channel.ChangeDriver(EcommerceDrivers.PrestaShop);
        channel.SetApiUrl("  https://shop.test  ");
        channel.SetProtectedCredentials("other");
        channel.SetProtectedWebhookSecret("secret");
        channel.SetSwitches(isActive: false, syncStock: false, syncOrders: true);
        channel.SetSettingsJson("{}");

        Assert.Equal("Renamed", channel.Name);
        Assert.Equal(EcommerceDrivers.PrestaShop, channel.Driver);
        Assert.Equal("https://shop.test", channel.ApiUrl);
        Assert.Equal("other", channel.ProtectedCredentials);
        Assert.Equal("secret", channel.ProtectedWebhookSecret);
        Assert.False(channel.IsActive);
        Assert.False(channel.SyncStockEnabled);
        Assert.True(channel.SyncOrdersEnabled);
        Assert.Equal("{}", channel.SettingsJson);
        channel.SetApiUrl(" ");
        Assert.Null(channel.ApiUrl);
        channel.SetProtectedWebhookSecret(null);
        Assert.Null(channel.ProtectedWebhookSecret);
    }

    [Fact]
    public void Channel_RecordsTheLastSync()
    {
        var channel = new EcommerceChannel("Main", EcommerceDrivers.WooCommerce, "protected");
        var at = new DateTime(2026, 3, 1, 8, 0, 0, DateTimeKind.Utc);

        channel.RecordSync(/*lang=json,strict*/ """{"orders":{}}""", at);

        Assert.Equal(at, channel.LastSyncAt);
        Assert.Equal(/*lang=json,strict*/ """{"orders":{}}""", channel.LastSyncSummaryJson);
    }

    [Fact]
    public void Channel_BelongsToATenant()
    {
        var channel = new EcommerceChannel("Main", EcommerceDrivers.WooCommerce, "protected");
        var tenant = Guid.NewGuid();

        channel.AssignTenant(tenant);

        Assert.Equal(tenant, channel.TenantId);
    }

    [Theory]
    [InlineData("", "woocommerce")]
    [InlineData("  ", "woocommerce")]
    [InlineData("Main", "")]
    public void Channel_RequiresANameAndADriver(string name, string driver) =>
        _ = Assert.Throws<ArgumentException>(() => new EcommerceChannel(name, driver, "protected"));

    [Fact]
    public void Channel_RefusesMissingCredentials() =>
        _ = Assert.Throws<ArgumentNullException>(() => new EcommerceChannel("Main", EcommerceDrivers.Shopify, null!));

    [Fact]
    public void Channel_RefusesATooLongName() =>
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => new EcommerceChannel(new string('n', 101), EcommerceDrivers.Shopify, "p"));

    [Fact]
    public void Drivers_ListEveryPlatform() =>
        Assert.Equal(["woocommerce", "shopify", "prestashop"], EcommerceDrivers.All);

    [Fact]
    public void Mapping_LinksALocalRecordToARemoteOne()
    {
        var channel = Guid.NewGuid();
        var local = Guid.NewGuid();
        var mapping = new EcommerceMapping(channel, EcommerceEntityTypes.Order, local, " 42 ");

        mapping.AssignTenant(Guid.NewGuid());
        mapping.RemoteSku = "SKU-1";
        mapping.ExtraDataJson = "{}";

        Assert.Equal((channel, EcommerceEntityTypes.Order, local, "42"), (mapping.ChannelId, mapping.EntityType, mapping.LocalId, mapping.RemoteId));
        Assert.Equal("SKU-1", mapping.RemoteSku);
        Assert.NotNull(mapping.TenantId);
    }

    [Fact]
    public void Layout_IsReplacedAsAWhole()
    {
        var user = Guid.NewGuid();
        var layout = new DashboardLayout(user, DashboardLayout.DefaultName, "[]");

        layout.Replace(" Board ", /*lang=json,strict*/ """[{"widget_id":"a"}]""");
        layout.AssignTenant(Guid.NewGuid());

        Assert.Equal(user, layout.UserId);
        Assert.True(layout.IsDefault);
        Assert.Equal("Board", layout.Name);
        Assert.Equal(/*lang=json,strict*/ """[{"widget_id":"a"}]""", layout.WidgetsLayoutJson);
        Assert.NotNull(layout.TenantId);
    }

    [Fact]
    public void Layout_RefusesABlankNameOrMissingJson()
    {
        var layout = new DashboardLayout(Guid.NewGuid(), "Name", "[]");

        _ = Assert.Throws<ArgumentException>(() => layout.Replace(" ", "[]"));
        _ = Assert.Throws<ArgumentNullException>(() => layout.Replace("Name", null!));
        _ = Assert.Throws<ArgumentNullException>(() => new DashboardLayout(Guid.NewGuid(), "Name", null!));
    }
}
