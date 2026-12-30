// <copyright file="PurchaseOrdersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Infrastructure.Persistence.QueryFilters;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class PurchaseOrdersTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = PurchasesTestSupport.OrdersRoot;

    [Fact]
    public async Task Store_CreatesAnOrderWithNumberTotalsAndLines()
    {
        var world = await factory.SeedPurchasesWorldAsync("OrdersStore");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.PostAsJsonAsync(Root, PurchasesTestSupport.OrderBody(world.Supplier));
        var body = await response.ReadJsonAsync();
        var data = body.GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);
        Assert.StartsWith("PO-", data.GetProperty("order_number").GetString(), StringComparison.Ordinal);
        Assert.Equal("draft", data.GetProperty("status").GetString());
        Assert.Equal(100m, data.GetProperty("total_net").AsDecimal());
        Assert.Equal(22m, data.GetProperty("total_tax").AsDecimal());
        Assert.Equal(122m, data.GetProperty("total_gross").AsDecimal());
        Assert.Equal(122m, data.GetProperty("total_amount").AsDecimal());
        Assert.Equal("2026-03-01", data.GetProperty("date").GetString());
        Assert.Equal("2026-04-01", data.GetProperty("delivery_due_date").GetString());
        Assert.Equal(world.Supplier.ToString(), data.GetProperty("supplier").GetProperty("id").GetString());
        var item = Assert.Single(data.GetProperty("items").EnumerateArray());
        Assert.Equal(100m, item.GetProperty("line_total").AsDecimal());
        Assert.Equal(0m, item.GetProperty("quantity_received").AsDecimal());
    }

    [Fact]
    public async Task Store_WithAnEmptyBody_ReportsTheRequiredFields()
    {
        var world = await factory.SeedPurchasesWorldAsync("OrdersEmpty");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.PostAsJsonAsync(Root, new { });
        var body = await response.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.True(body.HasError("supplier_id"));
        Assert.True(body.HasError("date"));
        Assert.True(body.HasError("currency"));
        Assert.True(body.HasError("items"));
    }

    [Fact]
    public async Task Store_WithInvalidValues_ReportsEveryFieldAtOnce()
    {
        var world = await factory.SeedPurchasesWorldAsync("OrdersInvalid");
        var customer = await factory.AddContactAsync(world.Tenant, "A Customer");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var unknownSupplier = await client.PostAsJsonAsync(Root, PurchasesTestSupport.OrderBody(Guid.CreateVersion7()));
        using var customerSupplier = await client.PostAsJsonAsync(Root, PurchasesTestSupport.OrderBody(customer));
        using var badHeader = await client.PostAsJsonAsync(Root, new { supplier_id = world.Supplier, date = "2026-03-10", currency = "EURO", delivery_due_date = "2026-03-01", notes = new string('n', 5000), items = Array.Empty<object>() });
        using var badItems = await client.PostAsJsonAsync(Root, new
        {
            supplier_id = world.Supplier,
            date = "2026-03-10",
            currency = "EUR",
            items = new object[]
            {
                new { product_id = Guid.Empty, description = string.Empty, quantity = 0m, unit_price = -1m, tax_rate = 101m },
                new { description = new string('d', 2000), quantity = 1m, unit_price = 1m, tax_rate = 1m },
                new { description = "Missing numbers" },
            },
        });

        Assert.True((await unknownSupplier.ReadJsonAsync()).HasError("supplier_id"));
        Assert.True((await customerSupplier.ReadJsonAsync()).HasError("supplier_id"));
        var header = await badHeader.ReadJsonAsync();
        Assert.True(header.HasError("currency"));
        Assert.True(header.HasError("delivery_due_date"));
        Assert.True(header.HasError("notes"));
        Assert.True(header.HasError("items"));
        var items = await badItems.ReadJsonAsync();
        Assert.True(items.HasError("items.0.product_id"));
        Assert.True(items.HasError("items.0.description"));
        Assert.True(items.HasError("items.0.quantity"));
        Assert.True(items.HasError("items.0.unit_price"));
        Assert.True(items.HasError("items.0.tax_rate"));
        Assert.True(items.HasError("items.1.description"));
        Assert.True(items.HasError("items.2.quantity"));
        Assert.True(items.HasError("items.2.unit_price"));
        Assert.True(items.HasError("items.2.tax_rate"));
    }

    [Fact]
    public async Task Store_WithWronglyTypedFields_ReportsTheTypeErrors()
    {
        var world = await factory.SeedPurchasesWorldAsync("OrdersTypes");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.PostAsJsonAsync(Root, new { supplier_id = "nope", date = "tomorrow", currency = 5, items = "many", delivery_due_date = 3 });
        var body = await response.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.True(body.HasError("supplier_id"));
        Assert.True(body.HasError("date"));
        Assert.True(body.HasError("items"));
    }

    [Fact]
    public async Task Show_ReturnsTheOrderWithItsSupplierAndLines()
    {
        var world = await factory.SeedPurchasesWorldAsync("OrdersShow");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await client.CreatePurchaseOrderAsync(world.Supplier);

        using var response = await client.GetAtAsync($"{Root}/{order.Id()}");
        using var missing = await client.GetAtAsync($"{Root}/{Guid.CreateVersion7()}");
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(order.Id(), data.Id());
        Assert.Equal(1, data.GetProperty("items").GetArrayLength());
        Assert.StartsWith("Seed Supplier", data.GetProperty("supplier").GetProperty("name").GetString(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Update_ChangesOnlyTheSuppliedFieldsAndReplacesTheLines()
    {
        var world = await factory.SeedPurchasesWorldAsync("OrdersUpdate");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await client.CreatePurchaseOrderAsync(world.Supplier);

        using var notes = await client.PutAtAsync($"{Root}/{order.Id()}", new { notes = "Rush", delivery_due_date = (string?)null });
        using var lines = await client.PutAtAsync($"{Root}/{order.Id()}", new { date = "2026-03-03", currency = "chf", supplier_id = world.Supplier, items = new[] { new { description = "Gadget", quantity = 3m, unit_price = 10m, tax_rate = 10m } } });
        var afterNotes = (await notes.ReadJsonAsync()).GetProperty("data");
        var afterLines = (await lines.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, notes.StatusCode);
        Assert.Equal("Rush", afterNotes.GetProperty("notes").GetString());
        Assert.Equal(JsonValueKind.Null, afterNotes.GetProperty("delivery_due_date").ValueKind);
        Assert.Equal(100m, afterNotes.GetProperty("total_net").AsDecimal());
        Assert.Equal(HttpStatusCode.OK, lines.StatusCode);
        Assert.Equal(30m, afterLines.GetProperty("total_net").AsDecimal());
        Assert.Equal(3m, afterLines.GetProperty("total_tax").AsDecimal());
        Assert.Equal("CHF", afterLines.GetProperty("currency").GetString());
        Assert.Equal("2026-03-03", afterLines.GetProperty("date").GetString());
        Assert.Equal("Gadget", Assert.Single(afterLines.GetProperty("items").EnumerateArray()).GetProperty("description").GetString());
    }

    [Fact]
    public async Task Update_RejectsInvalidValuesMissingOrdersAndLockedOrders()
    {
        var world = await factory.SeedPurchasesWorldAsync("OrdersUpdateRules");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await client.CreatePurchaseOrderAsync(world.Supplier);
        using var confirm = await client.PostAtAsync($"{Root}/{order.Id()}/confirm");
        // A sent order can still be edited; once the supplier confirmed it, it cannot
        var orderId = Guid.Parse(order.Id());
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            var row = await ctx.PurchaseOrders.IgnoreQueryFilters([QueryFilterNames.Tenant]).SingleAsync(o => o.Id == orderId);
            row.ChangeStatus(PurchaseOrderStatus.Confirmed);
            return await ctx.SaveChangesAsync();
        });

        using var locked = await client.PutAtAsync($"{Root}/{order.Id()}", new { notes = "Too late" });
        using var invalid = await client.PutAtAsync($"{Root}/{order.Id()}", new { supplier_id = (string?)null, date = (string?)null, currency = string.Empty, items = (string?)null });
        using var missing = await client.PutAtAsync($"{Root}/{Guid.CreateVersion7()}", new { notes = "x" });

        Assert.Equal(HttpStatusCode.OK, confirm.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, locked.StatusCode);
        Assert.True((await locked.ReadJsonAsync()).HasError("order"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        var errors = await invalid.ReadJsonAsync();
        Assert.True(errors.HasError("supplier_id"));
        Assert.True(errors.HasError("date"));
        Assert.True(errors.HasError("currency"));
        Assert.True(errors.HasError("items"));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Update_OfASentOrder_IsAllowed()
    {
        var world = await factory.SeedPurchasesWorldAsync("OrdersUpdateSent");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var sent = await factory.AddOrderAsync(world.Tenant, world.Supplier);

        using var response = await client.PutAtAsync($"{Root}/{sent.Id}", new { notes = "Still editable" });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Confirm_MovesADraftToConfirmedAndRefusesASecondConfirmation()
    {
        var world = await factory.SeedPurchasesWorldAsync("OrdersConfirm");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await client.CreatePurchaseOrderAsync(world.Supplier);

        using var first = await client.PostAtAsync($"{Root}/{order.Id()}/confirm");
        using var second = await client.PostAtAsync($"{Root}/{order.Id()}/confirm");
        using var missing = await client.PostAtAsync($"{Root}/{Guid.CreateVersion7()}/confirm");

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal("sent", (await first.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, second.StatusCode);
        Assert.True((await second.ReadJsonAsync()).HasError("order"));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Receive_RecordsPartialAndFinalReceiptsAndMovesTheOrderStatus()
    {
        var world = await factory.SeedPurchasesWorldAsync("OrdersReceive");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await factory.AddOrderAsync(world.Tenant, world.Supplier, "PO-RCV-1", true, ("Bolts", 10m, 2m), ("Nuts", 5m, 1m));

        using var partial = await client.PostAsJsonAsync($"{Root}/{order.Id}/receive", new { lines = new Dictionary<string, decimal> { [order.ItemIds[0].ToString()] = 4m }, notes = "First pallet", date = "2026-03-09" });
        var partialData = (await partial.ReadJsonAsync()).GetProperty("data");
        var afterPartial = await client.GetDataAsync($"{Root}/{order.Id}");
        using var tooMuch = await client.PostAsJsonAsync($"{Root}/{order.Id}/receive", new { lines = new Dictionary<string, decimal> { [order.ItemIds[0].ToString()] = 7m } });
        using var rest = await client.PostAsJsonAsync($"{Root}/{order.Id}/receive", new { });
        var afterRest = await client.GetDataAsync($"{Root}/{order.Id}");
        using var again = await client.PostAsJsonAsync($"{Root}/{order.Id}/receive", new { });

        Assert.Equal(HttpStatusCode.Created, partial.StatusCode);
        Assert.StartsWith("GR-", partialData.GetProperty("receipt_number").GetString(), StringComparison.Ordinal);
        Assert.Equal("2026-03-09", partialData.GetProperty("date").GetString());
        Assert.Equal("First pallet", partialData.GetProperty("notes").GetString());
        Assert.Equal(order.Id.ToString(), partialData.GetProperty("purchase_order_id").GetString());
        var received = Assert.Single(partialData.GetProperty("items").EnumerateArray());
        Assert.Equal(4m, received.GetProperty("quantity").AsDecimal());
        Assert.Equal("partially_received", afterPartial.GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMuch.StatusCode);
        Assert.True((await tooMuch.ReadJsonAsync()).HasError("lines"));
        Assert.Equal(HttpStatusCode.Created, rest.StatusCode);
        Assert.Equal(2, (await rest.ReadJsonAsync()).GetProperty("data").GetProperty("items").GetArrayLength());
        Assert.Equal("received", afterRest.GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.True((await again.ReadJsonAsync()).HasError("order"));
    }

    [Fact]
    public async Task Receive_OfAConfirmedOrder_Works()
    {
        var world = await factory.SeedPurchasesWorldAsync("OrdersReceiveConfirmed");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await client.CreatePurchaseOrderAsync(world.Supplier);
        using var confirm = await client.PostAtAsync($"{Root}/{order.Id()}/confirm");

        using var receive = await client.PostAsJsonAsync($"{Root}/{order.Id()}/receive", new { lines = new Dictionary<string, decimal>() });

        Assert.Equal(HttpStatusCode.OK, confirm.StatusCode);
        Assert.Equal(HttpStatusCode.Created, receive.StatusCode);
    }

    [Fact]
    public async Task Receive_RefusesDraftOrdersUnknownOrdersAndNothingToReceive()
    {
        var world = await factory.SeedPurchasesWorldAsync("OrdersReceiveRules");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var draft = await client.CreatePurchaseOrderAsync(world.Supplier);
        var sent = await factory.AddOrderAsync(world.Tenant, world.Supplier, "PO-RCV-2");

        using var notReceivable = await client.PostAsJsonAsync($"{Root}/{draft.Id()}/receive", new { });
        using var missing = await client.PostAsJsonAsync($"{Root}/{Guid.CreateVersion7()}/receive", new { });
        using var nothing = await client.PostAsJsonAsync($"{Root}/{sent.Id}/receive", new { lines = new Dictionary<string, decimal> { [Guid.CreateVersion7().ToString()] = 3m, ["not-a-guid"] = 2m } });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, notReceivable.StatusCode);
        Assert.True((await notReceivable.ReadJsonAsync()).HasError("order"));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, nothing.StatusCode);
        Assert.True((await nothing.ReadJsonAsync()).HasError("lines"));
    }

    [Fact]
    public async Task Receive_WithInvalidFields_ReportsThem()
    {
        var world = await factory.SeedPurchasesWorldAsync("OrdersReceiveInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var sent = await factory.AddOrderAsync(world.Tenant, world.Supplier, "PO-RCV-3");
        var key = sent.ItemIds[0].ToString();

        using var negative = await client.PostAsJsonAsync($"{Root}/{sent.Id}/receive", new { lines = new Dictionary<string, decimal> { [key] = 0m }, notes = new string('n', 3000) });
        using var typed = await client.PostAsJsonAsync($"{Root}/{sent.Id}/receive", new { lines = "all", date = "soon", notes = 4 });

        var negativeBody = await negative.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, negative.StatusCode);
        Assert.True(negativeBody.HasError("lines." + key));
        Assert.True(negativeBody.HasError("notes"));
        var typedBody = await typed.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        Assert.True(typedBody.HasError("lines"));
        Assert.True(typedBody.HasError("date"));
    }

    [Fact]
    public async Task Index_SupportsSortingPaginationFiltersAndColumnValues()
    {
        var world = await factory.SeedPurchasesWorldAsync("OrdersIndex");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var first = await client.CreatePurchaseOrderAsync(world.Supplier, "2026-01-10");
        _ = await client.CreatePurchaseOrderAsync(world.Supplier, "2026-02-10");
        _ = await client.CreatePurchaseOrderAsync(world.Supplier, "2026-03-10");
        using var confirm = await client.PostAtAsync($"{Root}/{first.Id()}/confirm");

        using var all = await client.GetAtAsync(Root);
        using var ascending = await client.GetAtAsync(Root + "?sort_by=date&sort_dir=asc");
        using var page = await client.GetAtAsync(Root + "?sort_by=date&sort_dir=asc&per_page=2&page=2");
        using var filter = await client.GetAtAsync(Root + "?filter[status][]=draft&sort_by=date");
        using var values = await client.GetAtAsync(Root + "?grid_values=status");
        var allBody = await all.ReadJsonAsync();

        Assert.Equal(["2026-03-10", "2026-02-10", "2026-01-10"], allBody.Strings("date"));
        Assert.Equal(3, allBody.GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal("Seed Supplier", allBody.GetProperty("data")[0].GetProperty("supplier").GetProperty("name").GetString()![..13]);
        Assert.Equal(["2026-01-10", "2026-02-10", "2026-03-10"], (await ascending.ReadJsonAsync()).Strings("date"));
        Assert.Equal(["2026-03-10"], (await page.ReadJsonAsync()).Strings("date"));
        Assert.Equal(2, (await filter.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal("status", (await values.ReadJsonAsync()).GetProperty("meta").GetProperty("column").GetString());
    }
}
