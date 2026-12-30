// <copyright file="ReturnsAdvanceReplacementsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Returns;
using FatturaFacile.Domain.Sales;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using static FatturaFacile.IntegrationTests.Support.ReturnsTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The advance replacements: shipment through the stock ledger, validation, receipt of the defective unit, the penalty invoice of an
/// overdue unit (single and scan), access and company isolation.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class ReturnsAdvanceReplacementsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Replacements = Root + "/advance-replacements";

    [Fact]
    public async Task AdvanceReplacement_ShipsFromStockAndIsListed()
    {
        var world = await factory.SeedReturnsWorldAsync("XshipShip");
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Returns", primary: true);
        var item = await factory.AddStockedProductAsync(world, warehouse);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        await StockUpAsync(client, world, 3m);
        Assert.Equal(3m, await OnHandAsync(item));

        var first = await client.ShipReplacementAsync(new
        {
            contact_id = world.Customer,
            faulty_product_id = world.Product,
            faulty_serial_number = "F-1",
            replacement_serial_number = "R-1",
            original_invoice_id = world.Invoice,
            quantity = 2,
            penalty_amount = 150,
            currency = "chf",
            notes = "Rush",
        });
        var second = await client.ShipReplacementAsync(new { contact_id = world.Customer, faulty_product_id = world.Product, replacement_product_id = world.Product, shipped_on = Day(Today.AddDays(-1)), sla_days = 5, warehouse_id = warehouse });
        using var noStock = await client.PostAsJsonAsync(Replacements, new { contact_id = world.Customer, faulty_product_id = world.Product });

        Assert.Equal((Number(1), "pending_defective_return", "Acme Returns", "Returned router", "Returned router", "new", 2m, 150m, "CHF", "Rush", false), (first.GetProperty("replacement_number").GetString(), first.GetProperty("status").GetString(), first.GetProperty("customer_name").GetString(), first.GetProperty("faulty_product_name").GetString(), first.GetProperty("replacement_product_name").GetString(), first.GetProperty("replacement_unit_type").GetString(), first.GetProperty("quantity").AsDecimal(), first.GetProperty("penalty_amount").AsDecimal(), first.GetProperty("currency").GetString(), first.GetProperty("notes").GetString(), first.GetProperty("is_overdue").GetBoolean()));
        Assert.Equal(("F-1", "R-1", warehouse.ToString(), world.Invoice.ToString(), 15, Day(Today), Day(Today.AddDays(15))), (first.GetProperty("faulty_serial_number").GetString(), first.GetProperty("replacement_serial_number").GetString(), first.GetProperty("warehouse_id").GetString(), first.GetProperty("original_invoice_id").GetString(), first.GetProperty("sla_days").GetInt32(), first.GetProperty("shipped_on").GetString(), first.GetProperty("return_due_on").GetString()));
        Assert.NotEqual(JsonValueKind.Null, first.GetProperty("outbound_stock_movement_id").ValueKind);
        Assert.Equal((Number(2), 1m, 0m, 5, Day(Today.AddDays(4)), "EUR"), (second.GetProperty("replacement_number").GetString(), second.GetProperty("quantity").AsDecimal(), second.GetProperty("penalty_amount").AsDecimal(), second.GetProperty("sla_days").GetInt32(), second.GetProperty("return_due_on").GetString(), second.GetProperty("currency").GetString()));
        Assert.Equal(0m, await OnHandAsync(item));
        Assert.Equal((HttpStatusCode.UnprocessableEntity, "lines", "insufficient_stock"), (noStock.StatusCode, await noStock.ErrorKeyListAsync(), await noStock.ProblemCodeAsync()));

        async Task<JsonElement> ListAsync(string query)
        {
            using var response = await client.GetAtAsync(Replacements + query);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            return (await response.ReadJsonAsync()).Clone();
        }

        var totals = new List<int>();
        foreach (var query in new[] { string.Empty, "?status=pending_defective_return", "?status=defective_received", "?status=" })
        {
            totals.Add((await ListAsync(query)).GetProperty("meta").GetProperty("total").GetInt32());
        }

        Assert.Equal([2, 2, 0, 2], totals);
        var sorted = await ListAsync("?sort_by=replacement_number&sort_dir=asc");
        Assert.Equal([Number(1), Number(2)], [.. sorted.GetProperty("data").EnumerateArray().Select(r => r.GetProperty("replacement_number").GetString()!)]);
        var latestFirst = await ListAsync(string.Empty);
        Assert.Equal(first.Id(), latestFirst.GetProperty("data")[0].Id());
    }

    [Fact]
    public async Task AdvanceReplacement_IsValidatedWhenShipped()
    {
        var world = await factory.SeedReturnsWorldAsync("XshipValidate");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var body = new { contact_id = world.Customer, faulty_product_id = world.Product };

        using var empty = await client.PostAsJsonAsync(Replacements, new { });
        using var badTypes = await client.PostAsJsonAsync(Replacements, new { contact_id = "x", faulty_product_id = 1, customer_return_id = 2, quantity = "abc", shipped_on = "yesterday", sla_days = "x" });
        using var badValues = await client.PostAsJsonAsync(Replacements, new { contact_id = world.Customer, faulty_product_id = world.Product, quantity = 0, sla_days = 0, penalty_amount = -1, replacement_unit_type = "used", currency = "EU", notes = new string('n', 2001) });
        using var longSla = await client.PostAsJsonAsync(Replacements, new { contact_id = world.Customer, faulty_product_id = world.Product, sla_days = 366 });
        using var unknownCustomer = await client.PostAsJsonAsync(Replacements, new { contact_id = world.ForeignCustomer, faulty_product_id = world.Product });
        using var foreignFaulty = await client.PostAsJsonAsync(Replacements, new { contact_id = world.Customer, faulty_product_id = world.ForeignProduct });
        using var foreignReplacement = await client.PostAsJsonAsync(Replacements, new { contact_id = world.Customer, faulty_product_id = world.Product, replacement_product_id = world.ForeignProduct });
        using var unknownItem = await client.PostAsJsonAsync(Replacements, new { contact_id = world.Customer, faulty_product_id = world.Product, refurbished_item_id = Guid.NewGuid() });
        using var noWarehouse = await client.PostAsJsonAsync(Replacements, body);
        using var badBill = await client.PostAsJsonAsync($"{Replacements}/{Guid.NewGuid()}/bill-overdue", new { force = "maybe" });
        using var badReceive = await client.PostAsJsonAsync($"{Replacements}/{Guid.NewGuid()}/receive-defective", new { notes = new string('n', 2001) });
        using var missingReceive = await client.PostAsJsonAsync($"{Replacements}/{Guid.NewGuid()}/receive-defective", new { });
        using var missingBill = await client.PostAsJsonAsync($"{Replacements}/{Guid.NewGuid()}/bill-overdue", new { });

        Assert.Equal(["contact_id", "faulty_product_id"], await empty.ErrorKeysAsync());
        Assert.Equal(["contact_id", "customer_return_id", "faulty_product_id", "quantity", "shipped_on", "sla_days"], await badTypes.ErrorKeysAsync());
        Assert.Equal(["currency", "notes", "penalty_amount", "quantity", "replacement_unit_type", "sla_days"], await badValues.ErrorKeysAsync());
        Assert.Equal(["sla_days"], await longSla.ErrorKeysAsync());
        Assert.Equal((HttpStatusCode.UnprocessableEntity, "contact_id", "return_customer_unknown"), (unknownCustomer.StatusCode, await unknownCustomer.ErrorKeyListAsync(), await unknownCustomer.ProblemCodeAsync()));
        Assert.Equal(("faulty_product_id", "warranty_product_unknown"), (await foreignFaulty.ErrorKeyListAsync(), await foreignFaulty.ProblemCodeAsync()));
        Assert.Equal(["replacement_product_id"], await foreignReplacement.ErrorKeysAsync());
        Assert.Equal(("refurbished_item_id", "return_refurbished_not_found"), (await unknownItem.ErrorKeyListAsync(), await unknownItem.ProblemCodeAsync()));
        Assert.Equal((HttpStatusCode.UnprocessableEntity, "warehouse_id", "return_warehouse_required"), (noWarehouse.StatusCode, await noWarehouse.ErrorKeyListAsync(), await noWarehouse.ProblemCodeAsync()));
        Assert.Equal(["force"], await badBill.ErrorKeysAsync());
        Assert.Equal(["notes"], await badReceive.ErrorKeysAsync());
        Assert.Equal((HttpStatusCode.NotFound, "advance_replacement_not_found", HttpStatusCode.NotFound), (missingReceive.StatusCode, await missingReceive.ProblemCodeAsync(), missingBill.StatusCode));
    }

    [Fact]
    public async Task AdvanceReplacement_ShipsARefurbishedItemAndMakesItUnavailable()
    {
        var world = await factory.SeedReturnsWorldAsync("XshipRefurb");
        _ = await factory.AddWarehouseAsync(world.Tenant, "Main", primary: true);
        var refurbished = await factory.InGlobalScopeAsync(async ctx =>
        {
            var item = new RefurbishedItem("SKU-RB-" + Guid.NewGuid().ToString("N")[..6], world.Product, ReturnGrades.GradeB, 1m);
            item.AssignTenant(world.Tenant);
            _ = ctx.Set<RefurbishedItem>().Add(item);
            _ = await ctx.SaveChangesAsync();
            return item.Id;
        });
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var shipped = await client.ShipReplacementAsync(new { contact_id = world.Customer, faulty_product_id = world.Product, replacement_unit_type = "refurbished", refurbished_item_id = refurbished });
        using var items = await client.GetAtAsync(Root + "/refurbished-items");
        var row = (await items.ReadJsonAsync()).GetProperty("data").EnumerateArray().Single();

        Assert.Equal(("refurbished", refurbished.ToString()), (shipped.GetProperty("replacement_unit_type").GetString(), shipped.GetProperty("refurbished_item_id").GetString()));
        Assert.False(row.GetProperty("is_available").GetBoolean());
    }

    [Fact]
    public async Task ReceivingTheDefectiveUnit_ClosesTheCommitmentAndReceivesTheCustomerReturn()
    {
        var world = await factory.SeedReturnsWorldAsync("XshipReceive");
        _ = await factory.AddWarehouseAsync(world.Tenant, "Main", primary: true);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var sale = await client.SellAsync(world, 5);
        var customerReturn = await client.RequestReturnAsync(world, sale);
        var returnId = customerReturn.Id();
        var linked = await client.ShipReplacementAsync(new { contact_id = world.Customer, faulty_product_id = world.Product, customer_return_id = returnId, notes = "Original" });
        var plain = await client.ShipReplacementAsync(new { contact_id = world.Customer, faulty_product_id = world.Product, notes = "Original" });

        var received = await client.DoReplacementAsync(linked.Id(), "receive-defective", new { });
        var withNotes = await client.DoReplacementAsync(plain.Id(), "receive-defective", new { notes = "Back in the box" });
        using var again = await client.PostAsJsonAsync($"{Replacements}/{linked.Id()}/receive-defective", new { });
        using var billReceived = await client.PostAsJsonAsync($"{Replacements}/{linked.Id()}/bill-overdue", new { force = true });
        using var shown = await client.GetAtAsync($"{Root}/customer-returns/{returnId}");

        Assert.Equal(("defective_received", "Original", false), (received.GetProperty("status").GetString(), received.GetProperty("notes").GetString(), received.GetProperty("is_overdue").GetBoolean()));
        Assert.NotEqual(JsonValueKind.Null, received.GetProperty("defective_received_at").ValueKind);
        Assert.Equal(("defective_received", "Back in the box"), (withNotes.GetProperty("status").GetString(), withNotes.GetProperty("notes").GetString()));
        Assert.Equal((HttpStatusCode.UnprocessableEntity, "status", "return_status_transition"), (again.StatusCode, await again.ErrorKeyListAsync(), await again.ProblemCodeAsync()));
        Assert.Equal(["status"], await billReceived.ErrorKeysAsync());
        Assert.Equal("received", (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
    }

    [Fact]
    public async Task OverdueAdvanceReplacement_IsInvoicedByAnApprover()
    {
        var world = await factory.SeedReturnsWorldAsync("XshipBill");
        _ = await factory.AddWarehouseAsync(world.Tenant, "Main", primary: true);
        var requester = await factory.AddRequesterAsync(world);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(requester);
        var late = await owner.ShipReplacementAsync(new { contact_id = world.Customer, faulty_product_id = world.Product, quantity = 2, penalty_amount = 100, currency = "CHF", shipped_on = Day(Today.AddDays(-20)), sla_days = 5 });
        var onTime = await owner.ShipReplacementAsync(new { contact_id = world.Customer, faulty_product_id = world.Product, penalty_amount = 40, currency = "CHF" });

        using var refused = await member.PostAsJsonAsync($"{Replacements}/{late.Id()}/bill-overdue", new { });
        using var notYet = await owner.PostAsJsonAsync($"{Replacements}/{onTime.Id()}/bill-overdue", new { });
        var billed = await owner.DoReplacementAsync(late.Id(), "bill-overdue", new { });
        using var billedAgain = await owner.PostAsJsonAsync($"{Replacements}/{late.Id()}/bill-overdue", new { });
        var forced = await owner.DoReplacementAsync(onTime.Id(), "bill-overdue", new { force = true });
        var invoice = await InvoiceAsync(Guid.Parse(billed.GetProperty("penalty_invoice_id").GetString()!));

        Assert.True(late.GetProperty("is_overdue").GetBoolean());
        Assert.False(onTime.GetProperty("is_overdue").GetBoolean());
        Assert.Equal(HttpStatusCode.Forbidden, refused.StatusCode);
        Assert.Equal((HttpStatusCode.UnprocessableEntity, "return_due_on", "return_advance_not_overdue"), (notYet.StatusCode, await notYet.ErrorKeyListAsync(), await notYet.ProblemCodeAsync()));
        Assert.Equal(("overdue_billed", false), (billed.GetProperty("status").GetString(), billed.GetProperty("is_overdue").GetBoolean()));
        Assert.NotEqual(JsonValueKind.Null, billed.GetProperty("billed_at").ValueKind);
        Assert.Equal((billed.GetProperty("penalty_invoice_number").GetString(), world.Customer, "CHF", 100m), (invoice.InvoiceNumber, invoice.ContactId, invoice.Currency, invoice.TotalNet));
        Assert.Contains(late.GetProperty("replacement_number").GetString()!, invoice.Notes, StringComparison.Ordinal);
        Assert.Equal((HttpStatusCode.UnprocessableEntity, "status"), (billedAgain.StatusCode, await billedAgain.ErrorKeyListAsync()));
        Assert.Equal("overdue_billed", forced.GetProperty("status").GetString());
    }

    [Fact]
    public async Task ScanningTheOverdueReplacements_InvoicesEveryLateOne()
    {
        var world = await factory.SeedReturnsWorldAsync("XshipScan");
        _ = await factory.AddWarehouseAsync(world.Tenant, "Main", primary: true);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        object Late(int daysAgo) => new { contact_id = world.Customer, faulty_product_id = world.Product, penalty_amount = 60, currency = "CHF", shipped_on = Day(Today.AddDays(-daysAgo)), sla_days = 5 };
        _ = await client.ShipReplacementAsync(Late(30));
        _ = await client.ShipReplacementAsync(Late(10));
        _ = await client.ShipReplacementAsync(new { contact_id = world.Customer, faulty_product_id = world.Product, currency = "CHF" });
        var received = await client.ShipReplacementAsync(Late(40));
        _ = await client.DoReplacementAsync(received.Id(), "receive-defective", new { });

        using var scan = await client.PostAsJsonAsync(Replacements + "/scan-overdue", new { });
        using var scanAgain = await client.PostAsJsonAsync(Replacements + "/scan-overdue", new { });
        using var list = await client.GetAtAsync(Replacements + "?sort_by=replacement_number&sort_dir=asc");
        var statuses = (await list.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(r => r.GetProperty("status").GetString()!).ToList();

        Assert.Equal((HttpStatusCode.OK, 2), (scan.StatusCode, (await scan.ReadJsonAsync()).GetProperty("data").GetProperty("billed_count").GetInt32()));
        Assert.Equal(0, (await scanAgain.ReadJsonAsync()).GetProperty("data").GetProperty("billed_count").GetInt32());
        Assert.Equal(["overdue_billed", "overdue_billed", "pending_defective_return", "defective_received"], statuses);
    }

    [Fact]
    public async Task AdvanceReplacements_ReadAndWriteOnlyWithTheModuleAccess()
    {
        var world = await factory.SeedReturnsWorldAsync("XshipAccess");
        _ = await factory.AddWarehouseAsync(world.Tenant, "Main", primary: true);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        var body = new { contact_id = world.Customer, faulty_product_id = world.Product };
        var id = (await owner.ShipReplacementAsync(body)).Id();

        async Task<HttpStatusCode[]> TryAsync(HttpClient client)
        {
            using var list = await client.GetAtAsync(Replacements);
            using var store = await client.PostAsJsonAsync(Replacements, body);
            using var receive = await client.PostAsJsonAsync($"{Replacements}/{id}/receive-defective", new { });
            using var bill = await client.PostAsJsonAsync($"{Replacements}/{id}/bill-overdue", new { force = true });
            using var scan = await client.PostAsJsonAsync(Replacements + "/scan-overdue", new { });
            return [list.StatusCode, store.StatusCode, receive.StatusCode, bill.StatusCode, scan.StatusCode];
        }

        const HttpStatusCode forbidden = HttpStatusCode.Forbidden;
        Assert.Equal([HttpStatusCode.OK, forbidden, forbidden, forbidden, forbidden], await TryAsync(reader));
        Assert.Equal(Enumerable.Repeat(forbidden, 5), await TryAsync(denied));
    }

    [Fact]
    public async Task AdvanceReplacement_OfAnotherCompanyIsInvisible()
    {
        var world = await factory.SeedReturnsWorldAsync("XshipTenantA");
        var other = await factory.SeedReturnsWorldAsync("XshipTenantB");
        _ = await factory.AddWarehouseAsync(world.Tenant, "Main", primary: true);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var id = (await client.ShipReplacementAsync(new { contact_id = world.Customer, faulty_product_id = world.Product, shipped_on = Day(Today.AddDays(-30)), sla_days = 5 })).Id();

        using var list = await foreign.GetAtAsync(Replacements);
        using var receive = await foreign.PostAsJsonAsync($"{Replacements}/{id}/receive-defective", new { });
        using var bill = await foreign.PostAsJsonAsync($"{Replacements}/{id}/bill-overdue", new { force = true });
        using var scan = await foreign.PostAsJsonAsync(Replacements + "/scan-overdue", new { });

        Assert.Equal((0, HttpStatusCode.NotFound, HttpStatusCode.NotFound, 0), ((await list.ReadJsonAsync()).GetProperty("data").GetArrayLength(), receive.StatusCode, bill.StatusCode, (await scan.ReadJsonAsync()).GetProperty("data").GetProperty("billed_count").GetInt32()));
    }

    private static string Number(int sequence) => string.Create(CultureInfo.InvariantCulture, $"XSHP-{Today.Year}-{sequence:0000}");

    private static async Task StockUpAsync(HttpClient client, ReturnsWorld world, decimal quantity)
    {
        var sale = await client.SellAsync(world, 5);
        var rma = await client.RequestRmaAsync(world, sale, quantity);
        var id = rma.Id();
        _ = await client.DoAsync(id, "approve", new { });
        var received = await client.DoAsync(id, "receive", new { });
        _ = await client.DoAsync(id, "inspect", new { lines = new[] { new { id = received.GetProperty("lines")[0].Id(), disposition = "restock" } } });
    }

    private Task<decimal> OnHandAsync(Guid stockItem) =>
        factory.InGlobalScopeAsync(async ctx =>
        {
            var quants = await ctx.StockQuants.IgnoreQueryFilters().Where(q => q.StockItemId == stockItem).ToListAsync();
            return quants.Sum(q => q.QuantityOnHand);
        });

    private Task<Invoice> InvoiceAsync(Guid id) =>
        factory.InGlobalScopeAsync(ctx => ctx.Set<Invoice>().IgnoreQueryFilters().SingleAsync(i => i.Id == id));
}
