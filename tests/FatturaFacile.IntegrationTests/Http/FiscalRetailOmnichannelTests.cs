// <copyright file="FiscalRetailOmnichannelTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.FiscalRetail;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Omnichannel and promotion routes of fiscal retail over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class FiscalRetailOmnichannelTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Omni = "/api/v1/fiscal-retail/omnichannel";
    private const string Promotions = "/api/v1/fiscal-retail/pos/promotions";
    private const string Pos = "/api/v1/pos-terminal";

    /// <summary>Promotions are managed per company and priced on a preview.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Promotions_AreManaged_Previewed_AndTenantScoped()
    {
        var shop = await ShopAsync("FrPromo");
        using var client = await factory.CreateBearerClientAsync(shop.Owner);
        using var reader = await factory.CreateBearerClientAsync(shop.Reader);
        using var foreign = await factory.CreateBearerClientAsync(shop.Foreign);
        using var anonymous = factory.CreateClient();
        var body = new { code = "TEN", name = "Ten off", type = "percentage", value = 10 };

        using var unauthenticated = await anonymous.PostAsJsonAsync(Promotions, body);
        using var forbidden = await reader.PostAsJsonAsync(Promotions, body);
        using var invalid = await client.PostAsJsonAsync(Promotions, new { type = "percentage" });
        var created = await client.CreateAsync(Promotions, body);
        var item = $"{Promotions}/{created.Id()}";
        using var taken = await client.PostAsJsonAsync(Promotions, body);
        using var listed = await reader.GetAtAsync($"{Promotions}?type=percentage&is_active=1");
        using var shown = await reader.GetAtAsync(item);
        using var hidden = await foreign.GetAtAsync(item);
        using var changed = await client.PutAsJsonAsync(item, new { priority = 5 });
        using var badChange = await client.PutAsJsonAsync(item, new { value = 500 });
        using var badType = await client.PutAsJsonAsync(item, new { value = "ten" });
        using var preview = await reader.PostAsJsonAsync($"{Promotions}/preview", new { items = new[] { new { product_id = shop.Product, quantity = 2 } } });
        using var badPreview = await client.PostAsJsonAsync($"{Promotions}/preview", new { items = new[] { new { quantity = 1 } } });
        using var unknownProduct = await client.PostAsJsonAsync($"{Promotions}/preview", new { items = new[] { new { product_id = Guid.NewGuid(), quantity = 1 } } });
        using var removed = await client.DeleteAsync(new Uri(item, UriKind.Relative));
        using var gone = await client.GetAtAsync(item);
        _ = await client.CreateAsync(Promotions, body);

        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, taken.StatusCode);
        Assert.Equal(1, (await DataAsync(listed)).GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
        var updated = await DataAsync(changed);
        Assert.Equal((5, "Ten off"), (updated.GetProperty("priority").GetInt32(), updated.GetProperty("name").GetString()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badChange.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badType.StatusCode);
        var quote = await DataAsync(preview);
        Assert.Equal(38.92m, quote.GetProperty("total_gross").GetDecimal());
        Assert.Equal(2, quote.GetProperty("items").GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badPreview.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownProduct.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    /// <summary>Holds reduce what can be sold, never oversell, and every change reaches the feed.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Stock_IsHeld_Committed_AndToldToTheChannels()
    {
        var shop = await ShopAsync("FrHold");
        using var client = await factory.CreateBearerClientAsync(shop.Owner);
        using var reader = await factory.CreateBearerClientAsync(shop.Reader);
        using var foreign = await factory.CreateBearerClientAsync(shop.Foreign);
        object Order(string reference, int quantity) => new { channel = "web", reference, warehouse_id = shop.Warehouse, lines = new[] { new { product_id = shop.Product, quantity } } };

        using var forbidden = await reader.PostAsJsonAsync($"{Omni}/reservations", Order("A", 1));
        using var invalid = await client.PostAsJsonAsync($"{Omni}/reservations", new { channel = "web shop" });
        using var held = await client.PostAsJsonAsync($"{Omni}/reservations", Order("A", 6));
        using var oversold = await client.PostAsJsonAsync($"{Omni}/reservations", Order("B", 5));
        using var levels = await reader.GetAtAsync($"{Omni}/stock?warehouse_id={shop.Warehouse}");
        using var catalog = await reader.GetAtAsync($"{Omni}/catalog?warehouse_id={shop.Warehouse}&search=coff");
        using var badCatalog = await reader.GetAtAsync($"{Omni}/catalog?limit=0");
        using var noTill = await reader.GetAtAsync($"{Omni}/catalog?pos_terminal_id={Guid.NewGuid()}");
        using var committed = await client.PostAsJsonAsync($"{Omni}/reservations/A/commit", new { });
        using var released = await client.PostAsJsonAsync($"{Omni}/reservations/A/release", new { });
        using var feed = await reader.GetAtAsync($"{Omni}/events?limit=10");
        using var latest = await reader.GetAtAsync($"{Omni}/events?latest=1&type=order_placed");
        using var after = await reader.GetAtAsync($"{Omni}/events?after=1");
        using var elsewhere = await foreign.GetAtAsync($"{Omni}/events");

        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.Created, held.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, oversold.StatusCode);
        var level = (await DataAsync(levels))[0];
        Assert.Equal(4m, level.GetProperty("sellable").GetDecimal());
        Assert.Equal(6m, level.GetProperty("held_total").GetDecimal());
        Assert.Equal(4m, (await DataAsync(catalog)).GetProperty("products")[0].GetProperty("available").GetDecimal());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badCatalog.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, noTill.StatusCode);
        Assert.Equal(1, (await DataAsync(committed)).GetProperty("changed").GetInt32());
        Assert.Equal(0, (await DataAsync(released)).GetProperty("changed").GetInt32());
        Assert.Equal([1, 2, 3], (await DataAsync(feed)).EnumerateArray().Select(e => e.GetProperty("id").GetInt32()));
        Assert.Equal(1, (await DataAsync(latest)).GetArrayLength());
        Assert.Equal(2, (await DataAsync(after)).GetArrayLength());
        Assert.Equal(0, (await DataAsync(elsewhere)).GetArrayLength());
    }

    /// <summary>Till sales and closures reach the feed and the hub; a card of another currency is refused.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task TillSales_ReachTheFeedAndTheHub_AndForeignCardsAreRefused()
    {
        var shop = await ShopAsync("FrHub");
        using var client = await factory.CreateBearerClientAsync(shop.Owner);
        var terminal = await client.CreateAsync(Pos + "/terminals", new { terminal_code = "T1", name = "Counter", warehouse_id = shop.Warehouse, jurisdiction = "IT" });
        var session = Guid.Parse((await client.CreateAsync(Pos + "/sessions", new { pos_terminal_id = terminal.Id(), opening_cash_float = 100 })).Id());
        _ = await client.CreateAsync("/api/v1/fiscal-retail/pos/gift-cards", new { type = "gift_card", amount = 50, code = "CHF-CARD" });
        object Sale(string tender, string? card) => new
        {
            client_offline_uuid = Guid.NewGuid(),
            pos_session_id = session,
            lines = new[] { new { product_id = shop.Product, quantity = 1 } },
            payments = new[] { new { tender_type = tender, amount = 21.62m, gift_card_code = card } },
        };

        using var wrongCurrency = await client.PostAsJsonAsync($"{Pos}/orders/complete", Sale(PosTenderTypes.GiftCard, "CHF-CARD"));
        _ = await client.CreateAsync($"{Pos}/orders/complete", Sale(PosTenderTypes.CardEft, null));
        using var overview = await client.GetAtAsync($"{Omni}/overview");
        using var feed = await client.GetAtAsync($"{Omni}/events?type=pos_sale_completed");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongCurrency.StatusCode);
        var hub = await DataAsync(overview);
        Assert.Equal(1, hub.GetProperty("open_sessions").GetInt32());
        Assert.Equal(50m, hub.GetProperty("gift_card_liability").GetDecimal());
        Assert.Equal(1, hub.GetProperty("sales_today")[0].GetProperty("count").GetInt32());
        Assert.Equal(1, (await DataAsync(feed)).GetArrayLength());
    }

    /// <summary>A document left pending and totals whose transmission failed can be sent again.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task StuckTransmissions_CanBeSentAgain()
    {
        var shop = await ShopAsync("FrStuck");
        using var client = await factory.CreateBearerClientAsync(shop.Owner);
        var document = await client.CreateAsync("/api/v1/fiscal-retail/commercial-documents", new { lines = new[] { new { description = "Coffee", quantity = 1, unit_price = 10m, tax_rate = 22m } } });
        var id = Guid.Parse(document.Id());
        _ = await factory.InGlobalScopeAsync(ctx => ctx.CommercialDocuments.IgnoreQueryFilters().Where(d => d.Id == id)
            .ExecuteUpdateAsync(s => s.SetProperty(d => d.GatewayStatus, CorrispettiviGatewayStatuses.Pending)));

        using var resent = await client.PostAsJsonAsync($"/api/v1/fiscal-retail/commercial-documents/{id}/retransmit", new { });
        var day = $"/api/v1/fiscal-retail/corrispettivi/daily/{document.GetProperty("issue_date").GetString()}/close";
        using var closed = await client.PostAsJsonAsync(day, new { });
        _ = await factory.InGlobalScopeAsync(ctx => ctx.Set<DailyCorrispettivo>().IgnoreQueryFilters().Where(d => d.TenantId == shop.Tenant)
            .ExecuteUpdateAsync(s => s.SetProperty(d => d.GatewayStatus, CorrispettiviGatewayStatuses.Failed)));
        using var again = await client.PostAsJsonAsync(day, new { });

        Assert.Equal("simulated", (await DataAsync(resent)).GetProperty("gateway_status").GetString());
        Assert.Equal(HttpStatusCode.Created, closed.StatusCode);
        Assert.Equal("simulated", (await DataAsync(again))[0].GetProperty("gateway_status").GetString());
    }

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response) =>
        (await response.ReadJsonAsync()).GetProperty("data");

    private async Task<Shop> ShopAsync(string label)
    {
        var suffix = Guid.NewGuid().ToString("N")[..8];
        var seeded = await factory.InGlobalScopeAsync(async ctx =>
        {
            var tenant = await TestData.AddTenantAsync(ctx, $"{label} {suffix}");
            var other = await TestData.AddTenantAsync(ctx, $"Foreign {label} {suffix}");
            var owner = await TestData.AddUserAsync(ctx, $"{label}-owner-{suffix}@api.test", activeTenantId: tenant.Id);
            var reader = await TestData.AddUserAsync(ctx, $"{label}-reader-{suffix}@api.test", activeTenantId: tenant.Id);
            var stranger = await TestData.AddUserAsync(ctx, $"{label}-foreign-{suffix}@api.test", activeTenantId: other.Id);
            await TestData.AddMembershipAsync(ctx, tenant.Id, owner.Id, TenantRoles.Owner);
            await TestData.AddMembershipAsync(ctx, tenant.Id, reader.Id, TenantRoles.AccountantReadonly);
            await TestData.AddMembershipAsync(ctx, other.Id, stranger.Id, TenantRoles.Owner);
            _ = await ctx.SaveChangesAsync();
            return (Tenant: tenant.Id, Owner: owner.Email!, Reader: reader.Email!, Foreign: stranger.Email!);
        });
        var year = DateTime.UtcNow.Year;
        _ = await factory.SeedPostingLedgerAsync(seeded.Tenant, year - 1, year + 1);
        await factory.SeedParityRateAsync(seeded.Tenant);
        var product = await factory.AddProductAsync(seeded.Tenant, "FR-" + suffix, "Coffee");
        var warehouse = await factory.AddStockAsync(seeded.Tenant, product, 10m);
        return new Shop(seeded.Tenant, seeded.Owner, seeded.Reader, seeded.Foreign, product, warehouse);
    }

    private sealed record Shop(Guid Tenant, string Owner, string Reader, string Foreign, Guid Product, Guid Warehouse);
}
