// <copyright file="FiscalRetailReturnsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Returns, invoices, drawer movements and reports of fiscal retail over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class FiscalRetailReturnsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/fiscal-retail/pos";
    private const string Pos = "/api/v1/pos-terminal";

    /// <summary>Goods come back once, the drawer and the stock follow, and the other tenant sees nothing.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Returns_GiveBackGoodsOnce_WithMoneyAndStock()
    {
        var shop = await ShopAsync("FrRet");
        using var client = await factory.CreateBearerClientAsync(shop.Owner);
        using var reader = await factory.CreateBearerClientAsync(shop.Reader);
        using var foreign = await factory.CreateBearerClientAsync(shop.Foreign);
        using var anonymous = factory.CreateClient();
        var session = await OpenTillAsync(client, shop, "CH");
        var order = await SellAsync(client, shop, session, 3, PosTenderTypes.Cash, 100m);
        var sale = $"{Root}/sales/{order.Id()}";
        var line = order.GetProperty("lines")[0].GetProperty("id").GetGuid();
        var one = Return(session, line, 1, "cash");

        using var unauthenticated = await anonymous.PostAsJsonAsync(sale + "/returns", one);
        using var forbidden = await reader.PostAsJsonAsync(sale + "/returns", one);
        using var hidden = await foreign.PostAsJsonAsync(sale + "/returns", one);
        using var invalid = await client.PostAsJsonAsync(sale + "/returns", new { });
        using var tooMany = await client.PostAsJsonAsync(sale + "/returns", Return(session, line, 4, "cash"));
        using var unknownLine = await client.PostAsJsonAsync(sale + "/returns", Return(session, Guid.NewGuid(), 1, "cash"));
        using var unknownSession = await client.PostAsJsonAsync(sale + "/returns", Return(Guid.NewGuid(), line, 1, "cash"));
        using var exchange = await client.PostAsJsonAsync(sale + "/returns", new { pos_session_id = session, refund_method = "cash", lines = new[] { new { pos_sale_item_id = line, quantity = 1 } }, exchange = new { items = Array.Empty<int>() } });
        var part = await client.CreateAsync(sale + "/returns", one);
        var rest = await client.CreateAsync(sale + "/refund", new { pos_session_id = session, refund_method = "store_credit" });
        using var nothingLeft = await client.PostAsJsonAsync(sale + "/refund", new { pos_session_id = session, refund_method = "cash" });
        using var invoiceAfter = await client.PostAsJsonAsync(sale + "/invoice", new { contact_id = Guid.NewGuid() });
        using var listed = await reader.GetAtAsync($"{Root}/returns?pos_sale_id={order.Id()}&pos_session_id={session}");
        using var shown = await reader.GetAtAsync($"{Root}/returns/{part.Id()}");
        using var foreignShow = await foreign.GetAtAsync($"{Root}/returns/{part.Id()}");
        using var card = await client.GetAtAsync($"{Root}/gift-cards/lookup/{rest.GetProperty("store_credit_code").GetString()}");

        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMany.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownLine.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownSession.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, exchange.StatusCode);
        Assert.Equal(21.62m, part.GetProperty("total_gross").GetDecimal());
        Assert.Equal(21.60m, part.GetProperty("cash_refunded").GetDecimal());
        Assert.Equal(43.24m, rest.GetProperty("other_refunded").GetDecimal());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, nothingLeft.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invoiceAfter.StatusCode);
        Assert.Equal(2, (await DataAsync(listed)).GetArrayLength());
        Assert.Equal(1m, (await DataAsync(shown)).GetProperty("lines")[0].GetProperty("quantity").GetDecimal());
        Assert.Equal(HttpStatusCode.NotFound, foreignShow.StatusCode);
        Assert.Equal(43.24m, (await DataAsync(card)).GetProperty("balance").GetDecimal());
        var onHand = await factory.InGlobalScopeAsync(ctx => ctx.StockQuants.IgnoreQueryFilters()
            .Where(q => ctx.StockItems.IgnoreQueryFilters().Any(i => i.Id == q.StockItemId && i.ProductId == shop.Product))
            .ToListAsync());
        Assert.Equal(10m, onHand.Sum(q => q.QuantityOnHand));
    }

    /// <summary>The drawer movements and reports follow the session from open to closed.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Drawer_AndReports_FollowTheSession()
    {
        var shop = await ShopAsync("FrDrawer");
        using var client = await factory.CreateBearerClientAsync(shop.Owner);
        using var reader = await factory.CreateBearerClientAsync(shop.Reader);
        using var foreign = await factory.CreateBearerClientAsync(shop.Foreign);
        var session = await OpenTillAsync(client, shop, "CH");
        var order = await SellAsync(client, shop, session, 1, PosTenderTypes.Cash, 30m);
        _ = await client.CreateAsync($"{Root}/sales/{order.Id()}/refund", new { pos_session_id = session, refund_method = "cash" });
        var drawer = $"{Root}/sessions/{session}/cash-movements";
        var key = Guid.NewGuid();
        var payIn = new { type = "pay_in", amount = 10, client_offline_uuid = key };

        using var forbidden = await reader.PostAsJsonAsync(drawer, payIn);
        using var hidden = await foreign.PostAsJsonAsync(drawer, payIn);
        using var noReason = await client.PostAsJsonAsync(drawer, new { type = "pay_out", amount = 5 });
        using var badType = await client.PostAsJsonAsync(drawer, new { type = "cash_refund", amount = 5 });
        using var tooMuch = await client.PostAsJsonAsync(drawer, new { type = "safe_drop", amount = 5000 });
        using var recorded = await client.PostAsJsonAsync(drawer, payIn);
        using var replayed = await client.PostAsJsonAsync(drawer, payIn);
        _ = await client.CreateAsync(drawer, new { type = "pay_out", amount = 5, reason = "Stamps" });
        using var movements = await reader.GetAtAsync(drawer);
        using var missing = await client.GetAtAsync($"{Root}/sessions/{Guid.NewGuid()}/cash-movements");
        using var x = await client.GetAtAsync($"{Root}/sessions/{session}/x-report");
        using var early = await client.GetAtAsync($"{Root}/sessions/{session}/z-report");
        using var foreignX = await foreign.GetAtAsync($"{Root}/sessions/{session}/x-report");

        var drawerData = await DataAsync(movements);
        var expected = drawerData.GetProperty("summary").GetProperty("expected_cash").GetDecimal();
        using var closed = await client.PostAsJsonAsync($"{Pos}/sessions/{session}/close", new { counted_closing_cash = expected });
        using var z = await reader.GetAtAsync($"{Root}/sessions/{session}/z-report");
        using var lateX = await client.GetAtAsync($"{Root}/sessions/{session}/x-report");
        using var lateMovement = await client.PostAsJsonAsync(drawer, new { type = "pay_in", amount = 1 });
        using var lateReturn = await client.PostAsJsonAsync($"{Root}/sales/{order.Id()}/refund", new { pos_session_id = session, refund_method = "cash" });
        var from = DateTime.UtcNow.AddDays(-2).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var to = DateTime.UtcNow.AddDays(2).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        using var reports = await reader.GetAtAsync($"{Root}/z-reports?from={from}&to={to}");
        using var none = await client.GetAtAsync($"{Root}/z-reports?to=2000-01-01");
        using var badDay = await client.GetAtAsync($"{Root}/z-reports?from=soon");
        using var elsewhere = await foreign.GetAtAsync($"{Root}/z-reports");

        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noReason.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badType.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMuch.StatusCode);
        Assert.Equal(HttpStatusCode.Created, recorded.StatusCode);
        Assert.Equal(HttpStatusCode.OK, replayed.StatusCode);
        Assert.Equal(3, drawerData.GetProperty("movements").GetArrayLength());
        Assert.Equal(21.60m, drawerData.GetProperty("summary").GetProperty("cash_refunds").GetDecimal());
        Assert.Equal(105.00m, expected);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(1, (await DataAsync(x)).GetProperty("returns_count").GetInt32());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, early.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignX.StatusCode);
        Assert.Equal(HttpStatusCode.OK, closed.StatusCode);
        var sealedReport = await DataAsync(z);
        Assert.Equal("Z-T1-000001", sealedReport.GetProperty("report").GetProperty("report_number").GetString());
        Assert.Equal(21.62m, sealedReport.GetProperty("returns_gross").GetDecimal());
        Assert.False(sealedReport.GetProperty("reconciliation").GetProperty("corrispettivi_day_closed").GetBoolean());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, lateX.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, lateMovement.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, lateReturn.StatusCode);
        Assert.Equal(1, (await DataAsync(reports)).GetArrayLength());
        Assert.Equal(0, (await DataAsync(none)).GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badDay.StatusCode);
        Assert.Equal(0, (await DataAsync(elsewhere)).GetArrayLength());
    }

    /// <summary>A sale of a closed session is invoiced once.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Sale_IsInvoicedOnce_EvenAfterTheClosure()
    {
        var shop = await ShopAsync("FrInv");
        using var client = await factory.CreateBearerClientAsync(shop.Owner);
        using var reader = await factory.CreateBearerClientAsync(shop.Reader);
        using var foreign = await factory.CreateBearerClientAsync(shop.Foreign);
        var session = await OpenTillAsync(client, shop, "CH");
        var order = await SellAsync(client, shop, session, 1, PosTenderTypes.CardEft, 21.62m);
        var customer = await client.CreateAsync($"{Pos}/customers/quick", new { company_name = "Bar Uno", vat_number = "CHE-123.456.788" });
        var route = $"{Root}/sales/{order.Id()}/invoice";
        var body = new { contact_id = customer.Id() };
        using var closed = await client.PostAsJsonAsync($"{Pos}/sessions/{session}/close", new { counted_closing_cash = 100 });

        using var forbidden = await reader.PostAsJsonAsync(route, body);
        using var hidden = await foreign.PostAsJsonAsync(route, body);
        using var invalid = await client.PostAsJsonAsync(route, new { });
        using var simplified = await client.PostAsJsonAsync(route, new { contact_id = customer.Id(), simplified = true });
        using var unknown = await client.PostAsJsonAsync(route, new { contact_id = Guid.NewGuid() });
        var invoice = await client.CreateAsync(route, body);
        var again = await client.CreateAsync(route, body);
        using var stored = await client.GetAtAsync($"{Pos}/orders/{order.Id()}");

        Assert.Equal(HttpStatusCode.OK, closed.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, simplified.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        Assert.Equal(invoice.GetProperty("invoice_id").GetGuid(), again.GetProperty("invoice_id").GetGuid());
        Assert.Equal("invoiced", (await DataAsync(stored)).GetProperty("status").GetString());
    }

    /// <summary>The return of a sale with a commercial document issues a return document.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Return_OfADocumentedSale_IssuesAReturnDocument()
    {
        var shop = await ShopAsync("FrRetIt");
        using var client = await factory.CreateBearerClientAsync(shop.Owner);
        var session = await OpenTillAsync(client, shop, "IT");
        var order = await SellAsync(client, shop, session, 2, PosTenderTypes.CardEft, 43.24m);
        _ = await client.CreateAsync("/api/v1/fiscal-retail/commercial-documents", new { pos_sale_id = order.Id() });
        var line = order.GetProperty("lines")[0].GetProperty("id").GetGuid();

        var given = await client.CreateAsync($"{Root}/sales/{order.Id()}/returns", Return(session, line, 1, "card"));
        using var document = await client.GetAtAsync($"/api/v1/fiscal-retail/commercial-documents/{given.GetProperty("commercial_document_id").GetGuid()}");

        var issued = await DataAsync(document);
        Assert.Equal("return", issued.GetProperty("document_type").GetString());
        Assert.Equal(given.GetProperty("total_gross").GetDecimal(), issued.GetProperty("total_gross").GetDecimal());
    }

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response) =>
        (await response.ReadJsonAsync()).GetProperty("data");

    private static object Return(Guid session, Guid line, int quantity, string method) => new
    {
        pos_session_id = session,
        refund_method = method,
        lines = new[] { new { pos_sale_item_id = line, quantity } },
    };

    private static Task<JsonElement> SellAsync(HttpClient client, Shop shop, Guid session, int quantity, string tender, decimal amount) =>
        client.CreateAsync($"{Pos}/orders/complete", new
        {
            client_offline_uuid = Guid.NewGuid(),
            pos_session_id = session,
            lines = new[] { new { product_id = shop.Product, quantity } },
            payments = new[] { new { tender_type = tender, amount } },
        });

    private static async Task<Guid> OpenTillAsync(HttpClient client, Shop shop, string jurisdiction)
    {
        var terminal = await client.CreateAsync(Pos + "/terminals", new { terminal_code = "T1", name = "Counter", warehouse_id = shop.Warehouse, jurisdiction });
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
        var product = await factory.AddProductAsync(seeded.Tenant, "FRR-" + suffix, "Coffee");
        var warehouse = await factory.AddStockAsync(seeded.Tenant, product, 10m);
        return new Shop(seeded.Owner, seeded.Reader, seeded.Foreign, product, warehouse);
    }

    private sealed record Shop(string Owner, string Reader, string Foreign, Guid Product, Guid Warehouse);
}
