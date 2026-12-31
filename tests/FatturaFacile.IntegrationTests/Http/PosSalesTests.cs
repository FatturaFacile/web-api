// <copyright file="PosSalesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The sales, parked carts, X and Z reports and lookups of the point of sale over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class PosSalesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/pos-terminal";
    private const string Orders = Root + "/orders";
    private const string Complete = Orders + "/complete";
    private const string ZReports = Root + "/z-reports";

    /// <summary>A sale is stored once, numbered without gaps, takes stock and cannot be changed.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Checkout_IsIdempotent_Gapless_AndImmutable()
    {
        var till = await OpenTillAsync("PosSale", stock: 3m);
        using var client = await factory.CreateBearerClientAsync(till.World.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(till.World.ReaderEmail);
        using var foreign = await factory.CreateBearerClientAsync(till.World.ForeignEmail);
        using var anonymous = factory.CreateClient();
        var key = Guid.NewGuid();
        var sale = Sale(till, key, quantity: 2, cash: 100m);

        using var unauthenticated = await anonymous.PostAsJsonAsync(Complete, sale);
        using var forbidden = await reader.PostAsJsonAsync(Complete, sale);
        using var short1 = await client.PostAsJsonAsync(Complete, Sale(till, Guid.NewGuid(), quantity: 2, cash: 1m));
        using var empty = await client.PostAsJsonAsync(Complete, new { });
        using var first = await client.PostAsJsonAsync(Complete, sale);
        using var again = await client.PostAsJsonAsync(Complete, sale);
        var order = await DataAsync(first);
        var next = await client.CreateAsync(Complete, Sale(till, Guid.NewGuid(), quantity: 5, cash: 500m));
        var item = $"{Orders}/{order.Id()}";
        using var shown = await reader.GetAtAsync(item);
        using var hidden = await foreign.GetAtAsync(item);
        using var listed = await reader.GetAtAsync($"{Orders}?pos_session_id={till.Session}&status=paid");
        using var receipt = await client.GetAtAsync(item + "/receipt");
        using var hiddenReceipt = await foreign.GetAtAsync(item + "/receipt");
        using var deleted = await client.DeleteAsync(new Uri(item, UriKind.Relative));

        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, short1.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, again.StatusCode);
        Assert.Equal(order.Id(), (await DataAsync(again)).Id());
        Assert.Equal("T1-000001", order.GetProperty("order_number").GetString());
        Assert.Equal("T1-000002", next.GetProperty("order_number").GetString());
        Assert.False(order.GetProperty("sync_conflict").GetBoolean());
        Assert.True(next.GetProperty("sync_conflict").GetBoolean());
        Assert.True(order.GetProperty("change_given").GetDecimal() > 0m);
        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
        Assert.Equal(2, (await DataAsync(listed)).GetArrayLength());
        Assert.Equal("T1-000001", (await DataAsync(receipt)).GetProperty("order_number").GetString());
        Assert.Equal(HttpStatusCode.NotFound, hiddenReceipt.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, deleted.StatusCode);
        var soldId = Guid.Parse(order.Id());
        var shortId = Guid.Parse(next.Id());
        _ = await Assert.ThrowsAsync<ConflictException>(() => factory.InGlobalScopeAsync(async ctx =>
        {
            var stored = await ctx.PosOrders.IgnoreQueryFilters().FirstAsync(o => o.Id == soldId);
            stored.TotalGross = 0m;
            return await ctx.SaveChangesAsync();
        }));
        var owed = await factory.InGlobalScopeAsync(ctx => ctx.PosStockShortfalls.IgnoreQueryFilters().Where(s => s.PosOrderId == shortId).ToListAsync());
        Assert.Equal(4m, Assert.Single(owed).OpenQuantity);
    }

    /// <summary>A parked cart holds no number, blocks the closure and can be discarded.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ParkedCarts_BlockTheClosure_AndTheZReportIsSealed()
    {
        var till = await OpenTillAsync("PosZ", stock: 10m);
        using var client = await factory.CreateBearerClientAsync(till.World.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(till.World.ForeignEmail);
        var session = $"{Root}/sessions/{till.Session}";
        _ = await client.CreateAsync(Complete, Sale(till, Guid.NewGuid(), quantity: 1, cash: 30m));
        var parked = await client.CreateAsync(Orders + "/park", Sale(till, Guid.NewGuid(), quantity: 1, cash: 0m));

        using var carts = await client.GetAtAsync(session + "/parked-orders");
        using var hiddenCarts = await foreign.GetAtAsync(session + "/parked-orders");
        using var x = await client.GetAtAsync(session + "/x-report");
        using var blind = await client.GetAtAsync(session + "/x-report?blind=true");
        using var blocked = await client.PostAsJsonAsync(session + "/close", new { counted_closing_cash = 120 });
        using var discarded = await client.DeleteAsync(new Uri($"{Orders}/{parked.Id()}", UriKind.Relative));
        var cash = (await DataAsync(x)).GetProperty("cash").GetProperty("expected_closing_cash").GetDecimal();
        using var mismatch = await client.PostAsJsonAsync(session + "/close", new { counted_closing_cash = 100, denominations = new[] { new { value = 50, count = 1 } } });
        using var foreignClose = await foreign.PostAsJsonAsync(session + "/close", new { counted_closing_cash = 0 });
        using var closed = await client.PostAsJsonAsync(session + "/close", new { counted_closing_cash = cash - 1m, notes = "short" });
        using var replay = await client.PostAsJsonAsync(session + "/close", new { counted_closing_cash = 0 });
        var result = await DataAsync(closed);
        var report = result.GetProperty("z_report");
        using var reports = await client.GetAtAsync($"{ZReports}?pos_terminal_id={till.Terminal}");
        using var shown = await client.GetAtAsync($"{ZReports}/{report.Id()}");
        using var hidden = await foreign.GetAtAsync($"{ZReports}/{report.Id()}");
        using var late = await client.PostAsJsonAsync(Complete, Sale(till, Guid.NewGuid(), quantity: 1, cash: 30m));

        Assert.Equal(JsonValueKind.Null, parked.GetProperty("order_number").ValueKind);
        Assert.Equal(1, (await DataAsync(carts)).GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, hiddenCarts.StatusCode);
        Assert.False((await DataAsync(blind)).GetProperty("cash").TryGetProperty("expected_closing_cash", out var hiddenCash) && hiddenCash.ValueKind != JsonValueKind.Null);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, blocked.StatusCode);
        Assert.Equal(HttpStatusCode.OK, discarded.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, mismatch.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignClose.StatusCode);
        Assert.Equal(HttpStatusCode.OK, closed.StatusCode);
        Assert.Equal(-1m, result.GetProperty("cash_difference_amount").GetDecimal());
        Assert.Equal("posted_to_gl", result.GetProperty("session").GetProperty("status").GetString());
        Assert.Equal("Z-T1-000001", report.GetProperty("report_number").GetString());
        Assert.Equal(64, report.GetProperty("content_hash").GetString()!.Length);
        Assert.Equal(report.Id(), (await DataAsync(replay)).GetProperty("z_report").Id());
        Assert.Equal(1, (await DataAsync(reports)).GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, late.StatusCode);
    }

    /// <summary>The offline queue is replayed once per client key and a refused sale does not fail the batch.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Sync_ReplaysTheQueueOnce()
    {
        var till = await OpenTillAsync("PosSync", stock: 10m);
        using var client = await factory.CreateBearerClientAsync(till.World.OwnerEmail);
        var body = new
        {
            orders = new[] { Sale(till, Guid.NewGuid(), quantity: 1, cash: 30m), Sale(till, Guid.NewGuid(), quantity: 1, cash: 1m) },
            cash_movements = new[] { new { client_offline_uuid = Guid.NewGuid(), pos_session_id = till.Session, type = "cash_in", amount = 5 } },
        };

        using var first = await client.PostAsJsonAsync(Orders + "/sync", body);
        using var second = await client.PostAsJsonAsync(Orders + "/sync", body);

        var data = await DataAsync(first);
        Assert.Equal(1, data.GetProperty("orders_synced").GetInt32());
        Assert.Contains(data.GetProperty("results").EnumerateArray(), r => string.Equals(r.GetProperty("status").GetString(), "failed", StringComparison.Ordinal));
        Assert.Equal("synced", data.GetProperty("cash_movement_results")[0].GetProperty("status").GetString());
        var replayed = await DataAsync(second);
        Assert.Contains(replayed.GetProperty("results").EnumerateArray(), r => string.Equals(r.GetProperty("status").GetString(), "already_synced", StringComparison.Ordinal));
        Assert.Equal("already_synced", replayed.GetProperty("cash_movement_results")[0].GetProperty("status").GetString());
    }

    /// <summary>A Swiss invoice is issued at the till; documents of another jurisdiction and unknown cards are refused.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Documents_AndLookups_AreChecked()
    {
        var till = await OpenTillAsync("PosDocs", stock: 10m);
        using var client = await factory.CreateBearerClientAsync(till.World.OwnerEmail);
        var customer = await client.CreateAsync($"{Root}/customers/quick", new { company_name = "Bar Rossi", vat_number = "CHE123456789" });
        object Document(string type, Guid? customerId) => new
        {
            client_offline_uuid = Guid.NewGuid(),
            pos_session_id = till.Session,
            customer_id = customerId,
            document_type = type,
            lines = new[] { new { product_id = till.Product, quantity = 1 } },
            payments = new[] { new { tender_type = "card_eft", amount = 21.62m } },
        };

        using var italian = await client.PostAsJsonAsync(Complete, Document("fattura_pa", Guid.Parse(customer.Id())));
        using var anonymousBuyer = await client.PostAsJsonAsync(Complete, Document("swiss_qr_bill", null));
        var invoiced = await client.CreateAsync(Complete, Document("swiss_qr_bill", Guid.Parse(customer.Id())));
        using var card = await client.PostAsJsonAsync($"{Root}/gift-cards/lookup", new { code = "GC-1" });
        using var noCode = await client.PostAsJsonAsync($"{Root}/gift-cards/lookup", new { });
        using var loyalty = await client.PostAsJsonAsync($"{Root}/loyalty/lookup", new { customer_id = customer.Id() });
        using var unknown = await client.PostAsJsonAsync($"{Root}/loyalty/lookup", new { customer_id = Guid.NewGuid() });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, italian.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, anonymousBuyer.StatusCode);
        Assert.Equal("invoiced", invoiced.GetProperty("status").GetString());
        Assert.NotNull(invoiced.GetProperty("invoice").GetProperty("qr_bill_url").GetString());
        Assert.Equal(HttpStatusCode.NotFound, card.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noCode.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, loyalty.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
    }

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response) =>
        (await response.ReadJsonAsync()).GetProperty("data");

    /// <summary>A sale of a product of 20.00 plus 8.1% VAT: 21.62 a piece.</summary>
    /// <param name="till">The open till.</param>
    /// <param name="key">The client key.</param>
    /// <param name="quantity">The pieces.</param>
    /// <param name="cash">The cash handed over; zero for none.</param>
    /// <returns>The request body.</returns>
    private static object Sale(Till till, Guid key, int quantity, decimal cash) => new
    {
        client_offline_uuid = key,
        pos_session_id = till.Session,
        lines = new[] { new { product_id = till.Product, quantity } },
        payments = cash > 0m ? new[] { new { tender_type = PosTenderTypes.Cash, amount = cash } } : [],
    };

    private async Task<Till> OpenTillAsync(string label, decimal stock)
    {
        var suffix = Guid.NewGuid().ToString("N")[..8];
        var world = await factory.InGlobalScopeAsync(async ctx =>
        {
            var tenant = await TestData.AddTenantAsync(ctx, $"{label} {suffix}");
            var other = await TestData.AddTenantAsync(ctx, $"Foreign {label} {suffix}");
            var owner = await TestData.AddUserAsync(ctx, $"{label}-owner-{suffix}@api.test", activeTenantId: tenant.Id);
            var reader = await TestData.AddUserAsync(ctx, $"{label}-reader-{suffix}@api.test", activeTenantId: tenant.Id);
            var stranger = await TestData.AddUserAsync(ctx, $"{label}-foreign-{suffix}@api.test", activeTenantId: other.Id);
            await TestData.AddMembershipAsync(ctx, tenant.Id, owner.Id, TenantRoles.Owner);
            await TestData.AddMembershipAsync(ctx, tenant.Id, reader.Id, TenantRoles.AccountantReadonly);
            await TestData.AddMembershipAsync(ctx, other.Id, stranger.Id, TenantRoles.Owner);
            return new PosWorld(tenant.Id, Guid.Empty, owner.Email!, reader.Email!, string.Empty, stranger.Email!);
        });
        var year = DateTime.UtcNow.Year;
        _ = await factory.SeedPostingLedgerAsync(world.Tenant, year - 1, year + 1);
        await factory.SeedParityRateAsync(world.Tenant);
        var product = await factory.AddProductAsync(world.Tenant, "POS-" + suffix, "Coffee");
        var warehouse = await factory.AddStockAsync(world.Tenant, product, stock);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var terminal = await client.CreateAsync(Root + "/terminals", new { terminal_code = "T1", name = "Counter", warehouse_id = warehouse, jurisdiction = "CH" });
        var session = await client.CreateAsync(Root + "/sessions", new { pos_terminal_id = terminal.Id(), opening_cash_float = 100 });
        return new Till(world, product, Guid.Parse(terminal.Id()), Guid.Parse(session.Id()));
    }

    private sealed record Till(PosWorld World, Guid Product, Guid Terminal, Guid Session);
}
