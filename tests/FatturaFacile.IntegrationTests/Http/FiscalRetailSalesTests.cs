// <copyright file="FiscalRetailSalesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.FiscalRetail;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Tills, tickets, offline synchronisation and the fiscal rules of retail sales over HTTP.</summary>
/// <param name="factory">The API.</param>
public sealed class FiscalRetailSalesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Retail = "/api/v1/fiscal-retail";
    private const string Root = Retail + "/pos";
    private const string Pos = "/api/v1/pos-terminal";

    /// <summary>A till is configured, listed, changed and removed once no shift is open.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Tills_AreManaged()
    {
        var shop = await ShopAsync("FrTill");
        using var client = await factory.CreateBearerClientAsync(shop.Owner);
        using var reader = await factory.CreateBearerClientAsync(shop.Reader);
        using var foreign = await factory.CreateBearerClientAsync(shop.Foreign);
        using var anonymous = factory.CreateClient();
        var body = new { terminal_code = "WEB", name = "Web till", channel = "web", jurisdiction = "CH", warehouse_id = shop.Warehouse, payment_methods = new[] { "card", "cash" } };

        using var unauthenticated = await anonymous.PostAsJsonAsync(Root + "/terminals", body);
        using var forbidden = await reader.PostAsJsonAsync(Root + "/terminals", body);
        using var invalid = await client.PostAsJsonAsync(Root + "/terminals", new { channel = "fax" });
        var created = await client.CreateAsync(Root + "/terminals", body);
        var item = $"{Root}/terminals/{created.Id()}";
        using var taken = await client.PostAsJsonAsync(Root + "/terminals", body);
        using var listed = await reader.GetAtAsync(Root + "/terminals");
        using var shown = await reader.GetAtAsync(item);
        using var hidden = await foreign.GetAtAsync(item);
        using var foreignUpdate = await foreign.PutAsJsonAsync(item, new { name = "Mine" });
        using var updated = await client.PutAsJsonAsync(item, new { name = "Shop web", branch_name = "Lugano" });
        var session = await client.CreateAsync(Pos + "/sessions", new { pos_terminal_id = created.Id(), opening_cash_float = 10 });
        using var busy = await client.DeleteAsync(new Uri(item, UriKind.Relative));
        using var closed = await client.PostAsJsonAsync($"{Pos}/sessions/{session.Id()}/close", new { counted_closing_cash = 10 });
        using var deleted = await client.DeleteAsync(new Uri(item, UriKind.Relative));
        using var gone = await client.GetAtAsync(item);

        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, taken.StatusCode);
        Assert.Equal(1, (await DataAsync(listed)).GetArrayLength());
        Assert.Equal("web", (await DataAsync(shown)).GetProperty("channel").GetString());
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignUpdate.StatusCode);
        Assert.Equal("Lugano", (await DataAsync(updated)).GetProperty("branch_name").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, busy.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    /// <summary>A ticket is discounted by the running promotion and sold once per client key.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Ticket_IsDiscountedAndIdempotent()
    {
        var shop = await ShopAsync("FrTicket");
        using var client = await factory.CreateBearerClientAsync(shop.Owner);
        using var reader = await factory.CreateBearerClientAsync(shop.Reader);
        using var foreign = await factory.CreateBearerClientAsync(shop.Foreign);
        var session = await OpenTillAsync(client, shop);
        _ = await client.CreateAsync(Root + "/promotions", new { code = "TEN", name = "Ten off", type = "percentage", value = 10 });
        var ticket = Ticket(shop, Guid.NewGuid(), session, 2, "card", 38.92m);

        using var forbidden = await reader.PostAsJsonAsync(Root + "/tickets", ticket);
        using var unpaid = await client.PostAsJsonAsync(Root + "/tickets", Ticket(shop, Guid.NewGuid(), session, 2, "cash", 1m));
        using var unknownSession = await client.PostAsJsonAsync(Root + "/tickets", Ticket(shop, Guid.NewGuid(), Guid.NewGuid(), 1, "cash", 100m));
        using var first = await client.PostAsJsonAsync(Root + "/tickets", ticket);
        using var again = await client.PostAsJsonAsync(Root + "/tickets", ticket);
        var sold = await DataAsync(first);
        using var shown = await reader.GetAtAsync($"{Root}/tickets/{sold.Id()}");
        using var hidden = await foreign.GetAtAsync($"{Root}/tickets/{sold.Id()}");

        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unpaid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownSession.StatusCode);
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, again.StatusCode);
        Assert.Equal(sold.Id(), (await DataAsync(again)).Id());
        Assert.Equal(38.92m, sold.GetProperty("total_gross").GetDecimal());
        Assert.Equal(4m, sold.GetProperty("items")[0].GetProperty("promotion_discount").GetDecimal());
        Assert.Equal("TEN", sold.GetProperty("promotions")[0].GetProperty("code").GetString());
        Assert.Equal(2m, (await DataAsync(shown)).GetProperty("items")[0].GetProperty("returnable_quantity").GetDecimal());
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
    }

    /// <summary>An offline sale is taken in once; one that cannot be is kept until a manager settles it.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Sync_IsIdempotent_AndKeepsConflicts()
    {
        var shop = await ShopAsync("FrSync");
        using var client = await factory.CreateBearerClientAsync(shop.Owner);
        using var reader = await factory.CreateBearerClientAsync(shop.Reader);
        using var foreign = await factory.CreateBearerClientAsync(shop.Foreign);
        var session = await OpenTillAsync(client, shop);
        var good = Ticket(shop, Guid.NewGuid(), session, 1, "cash", 21.60m);
        var lost = Ticket(shop, Guid.NewGuid(), Guid.NewGuid(), 1, "cash", 21.60m);
        var batch = new { sales = new[] { good, lost } };

        using var forbidden = await reader.PostAsJsonAsync(Root + "/sync/sales", batch);
        using var invalid = await client.PostAsJsonAsync(Root + "/sync/sales", new { sales = Array.Empty<object>() });
        using var first = await client.PostAsJsonAsync(Root + "/sync/sales", batch);
        using var again = await client.PostAsJsonAsync(Root + "/sync/sales", batch);
        using var listed = await reader.GetAtAsync(Root + "/sync/conflicts");
        var conflict = (await DataAsync(listed))[0].Id();
        var resolve = $"{Root}/sync/conflicts/{conflict}/resolve";
        using var hidden = await foreign.PostAsJsonAsync(resolve, new { action = "discard" });
        using var noSession = await client.PostAsJsonAsync(resolve, new { action = "reassign" });
        using var badSession = await client.PostAsJsonAsync(resolve, new { action = "reassign", pos_session_id = Guid.NewGuid() });
        using var booked = await client.PostAsJsonAsync(resolve, new { action = "reassign", pos_session_id = session });
        using var twice = await client.PostAsJsonAsync(resolve, new { action = "discard" });

        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        var meta = (await first.ReadJsonAsync()).GetProperty("meta");
        Assert.Equal(1, meta.GetProperty("created").GetInt32());
        Assert.Equal(1, meta.GetProperty("conflict").GetInt32());
        var repeated = (await again.ReadJsonAsync()).GetProperty("meta");
        Assert.Equal(1, repeated.GetProperty("duplicate").GetInt32());
        Assert.Equal(0, repeated.GetProperty("created").GetInt32());
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noSession.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badSession.StatusCode);
        Assert.Equal(HttpStatusCode.OK, booked.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, twice.StatusCode);
    }

    /// <summary>Takings already declared by a commercial document are not invoiced again until it is voided.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task DocumentedSale_IsNotInvoicedTwice()
    {
        var shop = await ShopAsync("FrTwice");
        using var client = await factory.CreateBearerClientAsync(shop.Owner);
        var session = await OpenTillAsync(client, shop);
        var sale = await client.CreateAsync(Root + "/tickets", Ticket(shop, Guid.NewGuid(), session, 1, "card", 21.62m));
        var document = await client.CreateAsync(Retail + "/commercial-documents", new { pos_sale_id = sale.Id() });
        var customer = await client.CreateAsync(Pos + "/customers/quick", new { company_name = "Bar Uno", vat_number = "CHE-123.456.788" });
        var route = $"{Root}/sales/{sale.Id()}/invoice";

        using var refused = await client.PostAsJsonAsync(route, new { contact_id = customer.Id() });
        _ = await client.CreateAsync($"{Retail}/commercial-documents/{document.Id()}/void", new { });
        using var invoiced = await client.PostAsJsonAsync(route, new { contact_id = customer.Id() });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
        Assert.Equal(HttpStatusCode.Created, invoiced.StatusCode);
    }

    /// <summary>A card sale is not refunded in cash, and what a gift card paid goes back to it.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Refunds_GoBackTheWayTheSaleWasPaid()
    {
        var shop = await ShopAsync("FrRefund");
        using var client = await factory.CreateBearerClientAsync(shop.Owner);
        var session = await OpenTillAsync(client, shop);
        var byCard = await client.CreateAsync(Root + "/tickets", Ticket(shop, Guid.NewGuid(), session, 1, "card", 21.62m));
        _ = await client.CreateAsync(Root + "/gift-cards", new { type = "gift_card", amount = 50, code = "BACK-CARD" });
        var byGift = await client.CreateAsync(Root + "/tickets", Ticket(shop, Guid.NewGuid(), session, 1, "gift_card", 21.62m, "BACK-CARD"));

        using var cash = await client.PostAsJsonAsync($"{Root}/sales/{byCard.Id()}/refund", new { pos_session_id = session, refund_method = "cash" });
        var returned = await client.CreateAsync($"{Root}/sales/{byGift.Id()}/refund", new { pos_session_id = session, refund_method = "cash" });
        using var card = await client.GetAtAsync($"{Root}/gift-cards/lookup/BACK-CARD");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, cash.StatusCode);
        Assert.Equal(21.62m, returned.GetProperty("gift_card_refunded").GetDecimal());
        Assert.Equal(0m, returned.GetProperty("cash_refunded").GetDecimal());
        Assert.Equal(50m, (await DataAsync(card)).GetProperty("balance").GetDecimal());
    }

    /// <summary>Held goods cannot be sold at the till, and a hold that ran out is marked expired.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Holds_StopTheTill_UntilTheyExpire()
    {
        var shop = await ShopAsync("FrHold");
        using var client = await factory.CreateBearerClientAsync(shop.Owner);
        var session = await OpenTillAsync(client, shop);
        const string reservations = Retail + "/omnichannel/reservations";
        _ = await client.CreateAsync(reservations, new { channel = "web", reference = "H1", warehouse_id = shop.Warehouse, lines = new[] { new { product_id = shop.Product, quantity = 10 } } });
        var ticket = Ticket(shop, Guid.NewGuid(), session, 1, "cash", 100m);

        using var refused = await client.PostAsJsonAsync(Root + "/tickets", ticket);
        _ = await factory.InGlobalScopeAsync(ctx => ctx.RetailStockReservations.IgnoreQueryFilters()
            .Where(r => r.ProductId == shop.Product)
            .ExecuteUpdateAsync(s => s.SetProperty(r => r.ExpiresAt, DateTime.UtcNow.AddMinutes(-1))));
        using var sold = await client.PostAsJsonAsync(Root + "/tickets", ticket);
        var status = await factory.InGlobalScopeAsync(ctx => ctx.RetailStockReservations.IgnoreQueryFilters()
            .Where(r => r.ProductId == shop.Product)
            .Select(r => r.Status)
            .SingleAsync());

        Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
        Assert.Equal(HttpStatusCode.Created, sold.StatusCode);
        Assert.Equal(RetailStockReservationStatuses.Expired, status);
    }

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response) =>
        (await response.ReadJsonAsync()).GetProperty("data");

    private static object Ticket(Shop shop, Guid key, Guid session, int quantity, string method, decimal amount, string? reference = null) => new
    {
        client_uuid = key,
        pos_session_id = session,
        items = new[] { new { product_id = shop.Product, quantity } },
        payments = new[] { new { method, amount, reference } },
    };

    private static async Task<Guid> OpenTillAsync(HttpClient client, Shop shop)
    {
        var terminal = await client.CreateAsync(Pos + "/terminals", new { terminal_code = "T1", name = "Counter", warehouse_id = shop.Warehouse, jurisdiction = "CH" });
        var session = await client.CreateAsync(Pos + "/sessions", new { pos_terminal_id = terminal.Id(), opening_cash_float = 100 });
        return Guid.Parse(session.Id());
    }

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
        var product = await factory.AddProductAsync(seeded.Tenant, "FRS-" + suffix, "Coffee");
        var warehouse = await factory.AddStockAsync(seeded.Tenant, product, 10m);
        return new Shop(seeded.Owner, seeded.Reader, seeded.Foreign, product, warehouse);
    }

    private sealed record Shop(string Owner, string Reader, string Foreign, Guid Product, Guid Warehouse);
}
