// <copyright file="ReturnsRmasTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ReturnsTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The return authorisations: request, list, change, refusals, return window, sources, access and company isolation.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class ReturnsRmasTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Rmas = Root + "/rmas";

    [Fact]
    public async Task Rma_IsRequestedShownListedAndChanged()
    {
        var world = await factory.SeedReturnsWorldAsync("RmaRequest");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var sale = await client.SellAsync(world, 10);

        using var created = await client.PostAsJsonAsync(Rmas, new
        {
            contact_id = world.Customer,
            invoice_id = sale.Invoice,
            reason_code = "changed_mind",
            notes = "Not needed",
            lines = new[] { new { invoice_item_id = sale.Item, quantity = 2, serial_number = "SN-1", lot_number = "L-1", reason_code = "other" } },
        });
        var data = (await created.ReadJsonAsync()).GetProperty("data");
        var id = data.Id();
        var second = await client.RequestRmaAsync(world, sale, 1m, "defective");
        using var shown = await client.GetAtAsync($"{Rmas}/{id}");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.NotNull(created.Headers.Location);
        Assert.Equal((Rma(1), "requested", "Acme Returns", sale.Invoice, "changed_mind", false, "Not needed"), (data.GetProperty("rma_number").GetString(), data.GetProperty("status").GetString(), data.GetProperty("customer_name").GetString(), data.GetProperty("invoice_id").GetString(), data.GetProperty("reason_code").GetString(), data.GetProperty("window_overridden").GetBoolean(), data.GetProperty("notes").GetString()));
        Assert.False(string.IsNullOrWhiteSpace(data.GetProperty("invoice_number").GetString()));
        Assert.Equal(["approved", "rejected"], [.. data.GetProperty("allowed_transitions").EnumerateArray().Select(t => t.GetString()!)]);
        Assert.Equal(JsonValueKind.Null, data.GetProperty("approved_at").ValueKind);
        var line = data.GetProperty("lines")[0];
        Assert.Equal(("Returned router", 2m, 90m, 0m, 0m, "SN-1", "L-1", "other"), (line.GetProperty("description").GetString(), line.GetProperty("quantity").AsDecimal(), line.GetProperty("unit_price").AsDecimal(), line.GetProperty("quantity_received").AsDecimal(), line.GetProperty("quantity_inspected").AsDecimal(), line.GetProperty("serial_number").GetString(), line.GetProperty("lot_number").GetString(), line.GetProperty("reason_code").GetString()));
        Assert.Equal((world.Product.ToString(), sale.Item, JsonValueKind.Null), (line.GetProperty("product_id").GetString(), line.GetProperty("invoice_item_id").GetString(), line.GetProperty("disposition").ValueKind));
        Assert.Equal((Rma(2), HttpStatusCode.OK), (second.GetProperty("rma_number").GetString(), shown.StatusCode));
        Assert.Equal(id, (await shown.ReadJsonAsync()).GetProperty("data").Id());

        async Task<JsonElement> ListAsync(string query)
        {
            using var response = await client.GetAtAsync(Rmas + query);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            return (await response.ReadJsonAsync()).Clone();
        }

        static int Total(JsonElement page) => page.GetProperty("meta").GetProperty("total").GetInt32();

        var queries = new[]
        {
            string.Empty,
            "?status=requested",
            "?status=approved",
            $"?contact_id={world.Customer}",
            $"?contact_id={world.OtherCustomer}",
            "?reason_code=defective",
            "?search=0002",
            $"?from={Day(Today)}&to={Day(Today)}",
            $"?from={Day(Today.AddDays(1))}",
            $"?to={Day(Today.AddDays(-1))}",
        };
        var totals = new List<int>();
        foreach (var query in queries)
        {
            totals.Add(Total(await ListAsync(query)));
        }

        Assert.Equal([2, 2, 0, 2, 0, 1, 1, 2, 0, 0], totals);
        var sorted = await ListAsync("?sort_by=rma_number&sort_dir=asc");
        Assert.Equal([Rma(1), Rma(2)], [.. sorted.GetProperty("data").EnumerateArray().Select(r => r.GetProperty("rma_number").GetString()!)]);
        Assert.Equal(1, sorted.GetProperty("data")[0].GetProperty("lines").GetArrayLength());

        using var changed = await client.PutAsJsonAsync($"{Rmas}/{id}", new { reason_code = "defective", notes = "Changed", lines = new[] { new { invoice_item_id = sale.Item, quantity = 2 } } });
        var changedData = (await changed.ReadJsonAsync()).GetProperty("data");
        using var cleared = await client.PutAsJsonAsync($"{Rmas}/{id}", new { notes = (string?)null });
        using var untouched = await client.PutAsJsonAsync($"{Rmas}/{id}", new { });
        var untouchedData = (await untouched.ReadJsonAsync()).GetProperty("data");
        using var tooMuch = await client.PutAsJsonAsync($"{Rmas}/{id}", new { lines = new[] { new { invoice_item_id = sale.Item, quantity = 3 } } });

        Assert.Equal((HttpStatusCode.OK, "defective", "Changed", 1, 2m), (changed.StatusCode, changedData.GetProperty("reason_code").GetString(), changedData.GetProperty("notes").GetString(), changedData.GetProperty("lines").GetArrayLength(), changedData.GetProperty("lines")[0].GetProperty("quantity").AsDecimal()));
        Assert.Equal(HttpStatusCode.OK, cleared.StatusCode);
        Assert.Equal((JsonValueKind.Null, "defective", 2m), (untouchedData.GetProperty("notes").ValueKind, untouchedData.GetProperty("reason_code").GetString(), untouchedData.GetProperty("lines")[0].GetProperty("quantity").AsDecimal()));
        Assert.Equal((HttpStatusCode.UnprocessableEntity, "lines.0.quantity", "return_quantity_exceeds"), (tooMuch.StatusCode, await tooMuch.ErrorKeyListAsync(), await tooMuch.ProblemCodeAsync()));
    }

    [Fact]
    public async Task Rma_RefusesWhatIsInvalidOrDoesNotBelongToTheCompany()
    {
        var world = await factory.SeedReturnsWorldAsync("RmaRefuse");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var sale = await client.SellAsync(world, 4);
        var line = new[] { new { invoice_item_id = sale.Item, quantity = 1 } };

        async Task<HttpResponseMessage> PostAsync(object body) => await client.PostAsJsonAsync(Rmas, body);

        using var unknownCustomer = await PostAsync(new { contact_id = world.ForeignCustomer, invoice_id = sale.Invoice, reason_code = "other", lines = line });
        using var unknownReason = await PostAsync(new { contact_id = world.Customer, invoice_id = sale.Invoice, reason_code = "nope", lines = line });
        using var unknownLineReason = await PostAsync(new { contact_id = world.Customer, invoice_id = sale.Invoice, reason_code = "other", lines = new[] { new { invoice_item_id = sale.Item, quantity = 1, reason_code = "nope" } } });
        using var otherCustomerInvoice = await PostAsync(new { contact_id = world.OtherCustomer, invoice_id = sale.Invoice, reason_code = "other", lines = line });
        using var unknownOrder = await PostAsync(new { contact_id = world.Customer, invoice_id = sale.Invoice, sales_order_id = Guid.NewGuid(), reason_code = "other", lines = line });
        using var foreignLine = await PostAsync(new { contact_id = world.Customer, invoice_id = sale.Invoice, reason_code = "other", lines = new[] { new { invoice_item_id = Guid.NewGuid(), quantity = 1 } } });
        using var orderLineOnInvoice = await PostAsync(new { contact_id = world.Customer, invoice_id = sale.Invoice, reason_code = "other", lines = new[] { new { sales_order_item_id = Guid.NewGuid(), quantity = 1 } } });
        using var noLineSource = await PostAsync(new { contact_id = world.Customer, invoice_id = sale.Invoice, reason_code = "other", lines = new[] { new { quantity = 1 } } });
        using var tooMuch = await PostAsync(new { contact_id = world.Customer, invoice_id = sale.Invoice, reason_code = "other", lines = new[] { new { invoice_item_id = sale.Item, quantity = 4 } } });
        using var twice = await PostAsync(new { contact_id = world.Customer, invoice_id = sale.Invoice, reason_code = "other", lines = new[] { new { invoice_item_id = sale.Item, quantity = 2 }, new { invoice_item_id = sale.Item, quantity = 2 } } });
        using var invalid = await PostAsync(new { });
        using var badFields = await PostAsync(new { contact_id = world.Customer, invoice_id = sale.Invoice, reason_code = "other", override_window = "yes", requested_on = "yesterday", notes = new string('n', 2001), lines = line });
        using var missing = await client.GetAtAsync($"{Rmas}/{Guid.NewGuid()}");
        using var missingUpdate = await client.PutAsJsonAsync($"{Rmas}/{Guid.NewGuid()}", new { notes = "x" });
        var created = await client.RequestRmaAsync(world, sale);
        using var blankReason = await client.PutAsJsonAsync($"{Rmas}/{created.Id()}", new { reason_code = string.Empty, lines = Array.Empty<object>() });

        Assert.Equal(["contact_id"], await unknownCustomer.ErrorKeysAsync());
        Assert.Equal((HttpStatusCode.UnprocessableEntity, "reason_code", "return_reason_unknown"), (unknownReason.StatusCode, await unknownReason.ErrorKeyListAsync(), await unknownReason.ProblemCodeAsync()));
        Assert.Equal(["lines.0.reason_code"], await unknownLineReason.ErrorKeysAsync());
        Assert.Equal(("invoice_id", "return_invoice_not_returnable"), (await otherCustomerInvoice.ErrorKeyListAsync(), await otherCustomerInvoice.ProblemCodeAsync()));
        Assert.Equal(("sales_order_id", "return_sales_order_not_returnable"), (await unknownOrder.ErrorKeyListAsync(), await unknownOrder.ProblemCodeAsync()));
        Assert.Equal(("lines.0.invoice_item_id", "return_line_not_of_source"), (await foreignLine.ErrorKeyListAsync(), await foreignLine.ProblemCodeAsync()));
        Assert.Equal(["lines.0.sales_order_item_id"], await orderLineOnInvoice.ErrorKeysAsync());
        Assert.Equal(["lines.0.invoice_item_id", "lines.0.sales_order_item_id"], await noLineSource.ErrorKeysAsync());
        Assert.Equal(("lines.0.quantity", "return_quantity_exceeds"), (await tooMuch.ErrorKeyListAsync(), await tooMuch.ProblemCodeAsync()));
        Assert.Equal(["lines.1.quantity"], await twice.ErrorKeysAsync());
        Assert.Equal(["contact_id", "invoice_id", "lines", "reason_code", "sales_order_id"], await invalid.ErrorKeysAsync());
        Assert.Equal(["notes", "override_window", "requested_on"], await badFields.ErrorKeysAsync());
        Assert.Equal((HttpStatusCode.NotFound, "rma_not_found", HttpStatusCode.NotFound), (missing.StatusCode, await missing.ProblemCodeAsync(), missingUpdate.StatusCode));
        Assert.Equal(["lines", "reason_code"], await blankReason.ErrorKeysAsync());
    }

    [Fact]
    public async Task Rma_AfterItsWindowNeedsAnApproverWhoOverridesIt()
    {
        var world = await factory.SeedReturnsWorldAsync("RmaWindow");
        var requester = await factory.AddRequesterAsync(world);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(requester);
        var sale = await owner.SellAsync(world, 60);
        var line = new[] { new { invoice_item_id = sale.Item, quantity = 1 } };

        using var late = await owner.PostAsJsonAsync(Rmas, new { contact_id = world.Customer, invoice_id = sale.Invoice, reason_code = "changed_mind", lines = line });
        using var overridden = await owner.PostAsJsonAsync(Rmas, new { contact_id = world.Customer, invoice_id = sale.Invoice, reason_code = "changed_mind", override_window = true, lines = line });
        var data = (await overridden.ReadJsonAsync()).GetProperty("data");
        using var refused = await member.PostAsJsonAsync(Rmas, new { contact_id = world.Customer, invoice_id = sale.Invoice, reason_code = "changed_mind", override_window = true, lines = line });
        using var requestedInTime = await member.PostAsJsonAsync(Rmas, new { contact_id = world.Customer, invoice_id = sale.Invoice, reason_code = "changed_mind", requested_on = Day(Today.AddDays(-30)), lines = line });
        var fresh = await owner.SellAsync(world, 2);
        var ownRma = await member.RequestRmaAsync(world, fresh, 1m);
        using var approve = await member.PostAsJsonAsync($"{Rmas}/{ownRma.Id()}/approve", new { });
        using var reject = await member.PostAsJsonAsync($"{Rmas}/{ownRma.Id()}/reject", new { reason = "No" });
        using var resolve = await member.PostAsJsonAsync($"{Rmas}/{ownRma.Id()}/resolve", new { resolution_type = "repair" });

        Assert.Equal((HttpStatusCode.UnprocessableEntity, "requested_on", "return_window_expired"), (late.StatusCode, await late.ErrorKeyListAsync(), await late.ProblemCodeAsync()));
        Assert.Equal((HttpStatusCode.Created, true), (overridden.StatusCode, data.GetProperty("window_overridden").GetBoolean()));
        Assert.Equal((HttpStatusCode.UnprocessableEntity, "override_window", "return_override_not_allowed"), (refused.StatusCode, await refused.ErrorKeyListAsync(), await refused.ProblemCodeAsync()));
        Assert.Equal(HttpStatusCode.Created, requestedInTime.StatusCode);
        Assert.Equal((HttpStatusCode.Forbidden, HttpStatusCode.Forbidden, HttpStatusCode.Forbidden), (approve.StatusCode, reject.StatusCode, resolve.StatusCode));
    }

    [Fact]
    public async Task Rma_CanBeRequestedAgainstASalesOrder()
    {
        var world = await factory.SeedReturnsWorldAsync("RmaOrder");
        var (order, item) = await factory.AddSalesOrderAsync(world, world.Customer, 5, confirmed: true);
        var (otherOrder, otherItem) = await factory.AddSalesOrderAsync(world, world.OtherCustomer, 5, confirmed: true);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await client.PostAsJsonAsync(Rmas, new { contact_id = world.Customer, sales_order_id = order, reason_code = "wrong_item", lines = new[] { new { sales_order_item_id = item, quantity = 4 } } });
        var data = (await created.ReadJsonAsync()).GetProperty("data");
        using var tooMuch = await client.PostAsJsonAsync(Rmas, new { contact_id = world.Customer, sales_order_id = order, reason_code = "wrong_item", lines = new[] { new { sales_order_item_id = item, quantity = 7 } } });
        using var otherCustomer = await client.PostAsJsonAsync(Rmas, new { contact_id = world.Customer, sales_order_id = otherOrder, reason_code = "wrong_item", lines = new[] { new { sales_order_item_id = otherItem, quantity = 1 } } });
        using var foreignLine = await client.PostAsJsonAsync(Rmas, new { contact_id = world.Customer, sales_order_id = order, reason_code = "wrong_item", lines = new[] { new { sales_order_item_id = otherItem, quantity = 1 } } });

        Assert.Equal((HttpStatusCode.Created, order.ToString(), JsonValueKind.Null, 50m, item.ToString()), (created.StatusCode, data.GetProperty("sales_order_id").GetString(), data.GetProperty("invoice_id").ValueKind, data.GetProperty("lines")[0].GetProperty("unit_price").AsDecimal(), data.GetProperty("lines")[0].GetProperty("sales_order_item_id").GetString()));
        Assert.Equal(["lines.0.quantity"], await tooMuch.ErrorKeysAsync());
        Assert.Equal(["sales_order_id"], await otherCustomer.ErrorKeysAsync());
        Assert.Equal(["lines.0.sales_order_item_id"], await foreignLine.ErrorKeysAsync());
    }

    [Fact]
    public async Task Sources_ListTheDocumentsAndWhatCanStillBeReturned()
    {
        var world = await factory.SeedReturnsWorldAsync("RmaSources");
        var (order, orderItem) = await factory.AddSalesOrderAsync(world, world.Customer, 40, confirmed: true);
        _ = await factory.AddSalesOrderAsync(world, world.Customer, 3, confirmed: false);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var recent = await client.SellAsync(world, 5);
        var old = await client.SellAsync(world, 60);
        _ = await client.RequestRmaAsync(world, recent, 2m);

        using var response = await client.GetAtAsync($"{Root}/sources?contact_id={world.Customer}");
        var rows = (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        using var other = await client.GetAtAsync($"{Root}/sources?contact_id={world.OtherCustomer}");
        using var missing = await client.GetAtAsync($"{Root}/sources");
        using var invalid = await client.GetAtAsync($"{Root}/sources?contact_id=x");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(["invoice", "invoice", "invoice", "sales_order"], [.. rows.Select(r => r.GetProperty("type").GetString()!)]);
        var invoice = rows.Single(r => string.Equals(r.GetProperty("id").GetString(), recent.Invoice, StringComparison.Ordinal));
        var oldInvoice = rows.Single(r => string.Equals(r.GetProperty("id").GetString(), old.Invoice, StringComparison.Ordinal));
        var orderRow = rows.Single(r => string.Equals(r.GetProperty("type").GetString(), "sales_order", StringComparison.Ordinal));
        Assert.Equal((true, false, false), (invoice.GetProperty("within_window").GetBoolean(), oldInvoice.GetProperty("within_window").GetBoolean(), orderRow.GetProperty("within_window").GetBoolean()));
        var invoiceLine = invoice.GetProperty("lines")[0];
        Assert.Equal((recent.Item, 3m, 2m, 1m, 90m), (invoiceLine.GetProperty("source_item_id").GetString(), invoiceLine.GetProperty("quantity_sold").AsDecimal(), invoiceLine.GetProperty("quantity_returned").AsDecimal(), invoiceLine.GetProperty("quantity_available").AsDecimal(), invoiceLine.GetProperty("unit_price").AsDecimal()));
        Assert.Equal((order.ToString(), orderItem.ToString(), 10m, 10m, 50m), (orderRow.GetProperty("id").GetString(), orderRow.GetProperty("lines")[0].GetProperty("source_item_id").GetString(), orderRow.GetProperty("lines")[0].GetProperty("quantity_sold").AsDecimal(), orderRow.GetProperty("lines")[0].GetProperty("quantity_available").AsDecimal(), orderRow.GetProperty("lines")[0].GetProperty("unit_price").AsDecimal()));
        Assert.Equal(0, (await other.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(("contact_id", "contact_id"), (await missing.ErrorKeyListAsync(), await invalid.ErrorKeyListAsync()));
    }

    [Fact]
    public async Task Rma_ReadsAndWritesOnlyWithTheModuleAccess()
    {
        var world = await factory.SeedReturnsWorldAsync("RmaAccess");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        var sale = await owner.SellAsync(world, 4);
        var id = (await owner.RequestRmaAsync(world, sale)).Id();
        var one = new { contact_id = world.Customer, invoice_id = sale.Invoice, reason_code = "other", lines = new[] { new { invoice_item_id = sale.Item, quantity = 1 } } };

        async Task<HttpStatusCode[]> TryAsync(HttpClient client)
        {
            using var list = await client.GetAtAsync(Rmas);
            using var show = await client.GetAtAsync($"{Rmas}/{id}");
            using var sources = await client.GetAtAsync($"{Root}/sources?contact_id={world.Customer}");
            using var store = await client.PostAsJsonAsync(Rmas, one);
            using var update = await client.PutAsJsonAsync($"{Rmas}/{id}", new { notes = "x" });
            using var approve = await client.PostAsJsonAsync($"{Rmas}/{id}/approve", new { });
            using var reject = await client.PostAsJsonAsync($"{Rmas}/{id}/reject", new { reason = "x" });
            using var receive = await client.PostAsJsonAsync($"{Rmas}/{id}/receive", new { });
            using var inspect = await client.PostAsJsonAsync($"{Rmas}/{id}/inspect", new { lines = Array.Empty<object>() });
            using var resolve = await client.PostAsJsonAsync($"{Rmas}/{id}/resolve", new { resolution_type = "repair" });
            using var close = await client.PostAsJsonAsync($"{Rmas}/{id}/close", new { });
            return [list.StatusCode, show.StatusCode, sources.StatusCode, store.StatusCode, update.StatusCode, approve.StatusCode, reject.StatusCode, receive.StatusCode, inspect.StatusCode, resolve.StatusCode, close.StatusCode];
        }

        const HttpStatusCode forbidden = HttpStatusCode.Forbidden;
        Assert.Equal([HttpStatusCode.OK, HttpStatusCode.OK, HttpStatusCode.OK, forbidden, forbidden, forbidden, forbidden, forbidden, forbidden, forbidden, forbidden], await TryAsync(reader));
        Assert.Equal(Enumerable.Repeat(forbidden, 11), await TryAsync(denied));
    }

    [Fact]
    public async Task Rma_OfAnotherCompanyIsInvisible()
    {
        var world = await factory.SeedReturnsWorldAsync("RmaTenantA");
        var other = await factory.SeedReturnsWorldAsync("RmaTenantB");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var sale = await client.SellAsync(world, 4);
        var created = await client.RequestRmaAsync(world, sale);

        using var show = await foreign.GetAtAsync($"{Rmas}/{created.Id()}");
        using var list = await foreign.GetAtAsync(Rmas);
        using var approve = await foreign.PostAsJsonAsync($"{Rmas}/{created.Id()}/approve", new { });
        using var reject = await foreign.PostAsJsonAsync($"{Rmas}/{created.Id()}/reject", new { reason = "x" });
        using var close = await foreign.PostAsJsonAsync($"{Rmas}/{created.Id()}/close", new { });

        Assert.Equal((HttpStatusCode.NotFound, 0, HttpStatusCode.NotFound, HttpStatusCode.NotFound, HttpStatusCode.NotFound), (show.StatusCode, (await list.ReadJsonAsync()).GetProperty("data").GetArrayLength(), approve.StatusCode, reject.StatusCode, close.StatusCode));
    }

    [Fact]
    public async Task ReasonInUseByAnRma_IsDeactivatedInsteadOfDeleted()
    {
        var world = await factory.SeedReturnsWorldAsync("RmaReason");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var sale = await client.SellAsync(world, 4);
        _ = await client.RequestRmaAsync(world, sale, 1m, "changed_mind");
        using var reasons = await client.GetAtAsync(Root + "/reason-codes");
        var reason = (await reasons.ReadJsonAsync()).GetProperty("data").EnumerateArray().Single(r => string.Equals(r.GetProperty("code").GetString(), "changed_mind", StringComparison.Ordinal));

        using var removal = await client.DeleteAtAsync($"{Root}/reason-codes/{reason.Id()}");
        using var after = await client.GetAtAsync(Root + "/reason-codes");
        var kept = (await after.ReadJsonAsync()).GetProperty("data").EnumerateArray().Single(r => string.Equals(r.GetProperty("code").GetString(), "changed_mind", StringComparison.Ordinal));
        using var inactive = await client.PostAsJsonAsync(Rmas, new { contact_id = world.Customer, invoice_id = sale.Invoice, reason_code = "changed_mind", lines = new[] { new { invoice_item_id = sale.Item, quantity = 1 } } });

        Assert.Equal(HttpStatusCode.OK, removal.StatusCode);
        Assert.False(kept.GetProperty("is_active").GetBoolean());
        Assert.Equal((HttpStatusCode.UnprocessableEntity, "reason_code"), (inactive.StatusCode, await inactive.ErrorKeyListAsync()));
    }

    private static string Rma(int number) => string.Create(CultureInfo.InvariantCulture, $"RMA-{Today.Year}-{number:0000}");
}
