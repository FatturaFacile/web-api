// <copyright file="BillingPlansTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.BillingPlansTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class BillingPlansTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Flow_StoresInvoicesAnItemRunsTheRestAndRefusesToCancelACompletedPlan()
    {
        var (client, _, contact) = await SeedAsync("BpFlow");
        using var http = client;
        var order = await http.CreateOrderWithRatesAsync(contact);

        using var store = await http.PostAsJsonAsync(Root, Body(order.Id(), Percent("Advance", 50m, -1), Fixed("Balance", 100m, 30)));
        var created = (await store.ReadJsonAsync()).GetProperty("data");
        var items = created.ItemIds();
        using var show = await http.GetAtAsync($"{Root}/{created.Id()}");
        var shown = (await show.ReadJsonAsync()).GetProperty("data");
        using var blocked = await http.InvoiceOrderAsync(order.Id());
        using var first = await http.InvoiceItemAsync(created.Id(), items[0]);
        var invoice = (await first.ReadJsonAsync()).GetProperty("data");
        using var again = await http.InvoiceItemAsync(created.Id(), items[0], new { });
        var afterFirst = await http.GetPlanAsync(created.Id());
        using var orderShow = await http.GetAtAsync($"/api/v1/sales/orders/{order.Id()}");
        using var early = await http.RunAsync(0);
        var nothing = (await early.ReadJsonAsync()).GetProperty("data");
        using var due = await http.RunAsync(31);
        var run = (await due.ReadJsonAsync()).GetProperty("data");
        var completed = await http.GetPlanAsync(created.Id());
        using var orderAfter = await http.GetAtAsync($"/api/v1/sales/orders/{order.Id()}");
        using var cancel = await http.CancelPlanAsync(created.Id());

        Assert.Equal(HttpStatusCode.Created, store.StatusCode);
        Assert.StartsWith("BIL-", created.GetProperty("schedule_number").GetString(), StringComparison.Ordinal);
        Assert.Equal(("active", "EUR", order.Id(), 200m, 0m, 200m), (created.GetProperty("status").GetString(), created.GetProperty("currency").GetString(), created.GetProperty("sales_order_id").GetString(), created.GetProperty("total_amount").AsDecimal(), created.GetProperty("billed_amount").AsDecimal(), created.GetProperty("remaining_amount").AsDecimal()));
        Assert.Equal((DateText(-1), DateText(30), DateText(-1)), (created.GetProperty("start_date").GetString(), created.GetProperty("end_date").GetString(), created.GetProperty("next_billing_date").GetString()));
        Assert.Equal((2, "Advance", 100m, 50m, "pending"), (items.Length, created.GetProperty("items")[0].GetProperty("name").GetString(), created.GetProperty("items")[0].GetProperty("amount").AsDecimal(), created.GetProperty("items")[0].GetProperty("percentage").AsDecimal(), created.GetProperty("items")[0].GetProperty("status").GetString()));
        Assert.Equal((JsonValueKind.Null, 100m), (created.GetProperty("items")[1].GetProperty("percentage").ValueKind, created.GetProperty("items")[1].GetProperty("amount").AsDecimal()));
        Assert.Equal(HttpStatusCode.OK, show.StatusCode);
        Assert.Equal(created.Id(), shown.Id());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, blocked.StatusCode);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(("posted", order.Id(), 100m, 2), (invoice.GetProperty("status").GetString(), invoice.GetProperty("sales_order_id").GetString(), invoice.GetProperty("total_net").AsDecimal(), invoice.GetProperty("items").GetArrayLength()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.True((await again.ReadJsonAsync()).HasError("item"));
        Assert.Equal(("active", 100m, 100m, DateText(30)), (afterFirst.GetProperty("status").GetString(), afterFirst.GetProperty("billed_amount").AsDecimal(), afterFirst.GetProperty("remaining_amount").AsDecimal(), afterFirst.GetProperty("next_billing_date").GetString()));
        Assert.Equal(("invoiced", invoice.Id()), (afterFirst.GetProperty("items")[0].GetProperty("status").GetString(), afterFirst.GetProperty("items")[0].GetProperty("invoice_id").GetString()));
        Assert.Equal("partially_billed", (await orderShow.ReadJsonAsync()).GetProperty("data").GetProperty("billing_status").GetString());

        Assert.Equal(HttpStatusCode.OK, early.StatusCode);
        Assert.Equal((0, 0), (nothing.GetProperty("invoices").GetArrayLength(), nothing.GetProperty("errors").GetArrayLength()));
        Assert.Equal(HttpStatusCode.OK, due.StatusCode);
        Assert.Equal((1, 0), (run.GetProperty("invoices").GetArrayLength(), run.GetProperty("errors").GetArrayLength()));
        Assert.Equal(100m, run.GetProperty("invoices")[0].GetProperty("total_net").AsDecimal());
        Assert.Equal(("completed", 200m, 0m, JsonValueKind.Null), (completed.GetProperty("status").GetString(), completed.GetProperty("billed_amount").AsDecimal(), completed.GetProperty("remaining_amount").AsDecimal(), completed.GetProperty("next_billing_date").ValueKind));
        Assert.Equal("billed", (await orderAfter.ReadJsonAsync()).GetProperty("data").GetProperty("billing_status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, cancel.StatusCode);
        Assert.True((await cancel.ReadJsonAsync()).HasError("status"));
    }

    [Fact]
    public async Task Cancel_CancelsThePlanAndItsItemsAndFreesTheOrderForANewPlan()
    {
        var (client, _, contact) = await SeedAsync("BpCancel");
        using var http = client;
        var order = await http.CreateOrderWithRatesAsync(contact);
        var plan = await http.CreatePlanAsync(order.Id(), Percent("Only", 100m, 5));
        var item = plan.ItemIds()[0];

        using var cancel = await http.CancelPlanAsync(plan.Id());
        var cancelled = (await cancel.ReadJsonAsync()).GetProperty("data");
        using var again = await http.CancelPlanAsync(plan.Id());
        using var invoice = await http.InvoiceItemAsync(plan.Id(), item);
        using var run = await http.RunAsync(60);
        var replacement = await http.CreatePlanAsync(order.Id(), Fixed("Fresh", 50m, 2));

        Assert.Equal(HttpStatusCode.OK, cancel.StatusCode);
        Assert.Equal(("cancelled", "cancelled", JsonValueKind.Null), (cancelled.GetProperty("status").GetString(), cancelled.GetProperty("items")[0].GetProperty("status").GetString(), cancelled.GetProperty("next_billing_date").ValueKind));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invoice.StatusCode);
        Assert.Equal(0, (await run.ReadJsonAsync()).GetProperty("data").GetProperty("invoices").GetArrayLength());
        Assert.Equal(("active", 50m), (replacement.GetProperty("status").GetString(), replacement.GetProperty("total_amount").AsDecimal()));
    }

    [Fact]
    public async Task Store_ValidatesTheBodyAndTheRulesOfThePlan()
    {
        var (client, _, contact) = await SeedAsync("BpValidation");
        using var http = client;
        var order = await http.CreateOrderWithRatesAsync(contact);
        var cancelled = await http.CreateOrderWithRatesAsync(contact);
        using var cancelOrder = await http.PostAsJsonAsync($"/api/v1/sales/orders/{cancelled.Id()}/cancel", new { reason = "x" });
        var invoiced = await http.CreateOrderWithRatesAsync(contact);
        using var invoiceOrder = await http.InvoiceOrderAsync(invoiced.Id());
        var planned = await http.CreateOrderWithRatesAsync(contact);
        _ = await http.CreatePlanAsync(planned.Id(), Percent("Existing", 10m, 3));
        var longName = new string('x', 151);
        var cases = new (string Name, object Body, string[] Errors)[]
        {
            ("empty", new { }, ["sales_order_id", "items"]),
            ("unknown order", Body(Guid.CreateVersion7().ToString(), Percent("A", 10m, 1)), ["sales_order_id"]),
            ("bad order id", Body("not-a-guid", Percent("A", 10m, 1)), ["sales_order_id"]),
            ("no items", Body(order.Id()), ["items"]),
            ("items not an array", new { sales_order_id = order.Id(), items = "x" }, ["items"]),
            ("empty item", Body(order.Id(), new { }), ["items.0.name", "items.0.percentage", "items.0.amount", "items.0.target_date"]),
            ("zero percentage", Body(order.Id(), Percent("A", 0m, 1)), ["items.0.percentage"]),
            ("percentage over 100", Body(order.Id(), Percent("A", 100.5m, 1)), ["items.0.percentage"]),
            ("text percentage", Body(order.Id(), new { name = "A", percentage = "abc", target_date = DateText(1) }), ["items.0.percentage"]),
            ("zero amount", Body(order.Id(), Fixed("A", 0m, 1)), ["items.0.amount"]),
            ("too many decimals", Body(order.Id(), Fixed("A", 1.234m, 1)), ["items.0.amount"]),
            ("long name", Body(order.Id(), Percent(longName, 10m, 1)), ["items.0.name"]),
            ("bad date", Body(order.Id(), new { name = "A", percentage = 10, target_date = "nope" }), ["items.0.target_date"]),
            ("second item bad", Body(order.Id(), Percent("A", 10m, 1), new { name = "B", target_date = DateText(2) }), ["items.1.percentage", "items.1.amount"]),
            ("rounds to nothing", Body(order.Id(), Percent("Tiny", 0.0001m, 1)), ["items.0.amount"]),
            ("exceeds the net", Body(order.Id(), Percent("A", 60m, 1), Percent("B", 50m, 2)), ["items"]),
            ("cancelled order", Body(cancelled.Id(), Percent("A", 10m, 1)), []),
            ("invoiced order", Body(invoiced.Id(), Percent("A", 10m, 1)), ["sales_order_id"]),
            ("order with a plan", Body(planned.Id(), Percent("A", 10m, 1)), ["sales_order_id"]),
        };

        foreach (var (name, body, errors) in cases)
        {
            using var response = await http.PostAsJsonAsync(Root, body);
            var json = await response.ReadJsonAsync();
            Assert.True(response.StatusCode == HttpStatusCode.UnprocessableEntity, $"{name}: {response.StatusCode}");
            foreach (var error in errors)
            {
                Assert.True(json.HasError(error), $"{name}: missing {error}");
            }
        }

        using var list = await http.GetAtAsync(Root);
        Assert.Equal(HttpStatusCode.OK, cancelOrder.StatusCode);
        Assert.Equal(HttpStatusCode.Created, invoiceOrder.StatusCode);
        Assert.Single((await list.ReadJsonAsync()).Strings("id"));
    }

    [Fact]
    public async Task Run_ValidatesTheLimitDate()
    {
        var (client, _, _) = await SeedAsync("BpRunValidation");
        using var http = client;

        using var missing = await http.PostAsJsonAsync($"{Root}/run", new { });
        using var invalid = await http.PostAsJsonAsync($"{Root}/run", new { up_to_date = "nope" });
        using var nullDate = await http.PostAsJsonAsync($"{Root}/run", new { up_to_date = (string?)null });

        foreach (var response in new[] { missing, invalid, nullDate })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
            Assert.True((await response.ReadJsonAsync()).HasError("up_to_date"));
        }
    }

    [Fact]
    public async Task InvoiceItem_UsesTheOverridesAndValidatesThem()
    {
        var (client, _, contact) = await SeedAsync("BpOverrides");
        using var http = client;
        var order = await http.CreateOrderWithRatesAsync(contact);
        var plan = await http.CreatePlanAsync(order.Id(), Percent("A", 50m, 1), Percent("B", 50m, 2));
        var items = plan.ItemIds();
        var overrides = new
        {
            date = DateText(1),
            due_date = DateText(20),
            notes = "Milestone invoice",
            payment_method = "MP05",
            payment_terms = "TP02",
            bank_name = "Bank",
            bank_iban = "CH9300762011623852957",
        };

        using var dueBeforeDate = await http.InvoiceItemAsync(plan.Id(), items[0], new { date = DateText(5), due_date = DateText(4) });
        using var tooLong = await http.InvoiceItemAsync(plan.Id(), items[0], new { notes = new string('n', 2001), payment_method = "MP012", bank_iban = new string('i', 35) });
        using var badType = await http.InvoiceItemAsync(plan.Id(), items[0], new { date = "nope", notes = 5 });
        using var response = await http.InvoiceItemAsync(plan.Id(), items[0], overrides);
        var invoice = (await response.ReadJsonAsync()).GetProperty("data");
        using var withoutBody = await http.InvoiceItemAsync(plan.Id(), items[1]);
        var plain = (await withoutBody.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, dueBeforeDate.StatusCode);
        Assert.True((await dueBeforeDate.ReadJsonAsync()).HasError("due_date"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        var tooLongBody = await tooLong.ReadJsonAsync();
        Assert.All(new[] { "notes", "payment_method", "bank_iban" }, field => Assert.True(tooLongBody.HasError(field)));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badType.StatusCode);
        Assert.True((await badType.ReadJsonAsync()).HasError("date"));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal((DateText(1), DateText(20), "Milestone invoice", "MP05", "TP02"), (invoice.GetProperty("date").GetString(), invoice.GetProperty("due_date").GetString(), invoice.GetProperty("notes").GetString(), invoice.GetProperty("payment_method").GetString(), invoice.GetProperty("payment_terms").GetString()));
        Assert.Equal(HttpStatusCode.Created, withoutBody.StatusCode);
        Assert.Equal(JsonValueKind.Null, plain.GetProperty("notes").ValueKind);
    }

    [Fact]
    public async Task UnknownPlansAndItems_AreNotFound()
    {
        var (client, _, contact) = await SeedAsync("BpNotFound");
        using var http = client;
        var order = await http.CreateOrderWithRatesAsync(contact);
        var plan = await http.CreatePlanAsync(order.Id(), Percent("A", 50m, 1));
        var unknown = Guid.CreateVersion7().ToString();

        using var show = await http.GetAtAsync($"{Root}/{unknown}");
        using var cancel = await http.CancelPlanAsync(unknown);
        using var invoicePlan = await http.InvoiceItemAsync(unknown, unknown);
        using var invoiceItem = await http.InvoiceItemAsync(plan.Id(), unknown);
        using var notAGuid = await http.GetAtAsync($"{Root}/not-a-guid");

        foreach (var response in new[] { show, cancel, invoicePlan, invoiceItem, notAGuid })
        {
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }
    }

    [Fact]
    public async Task Index_SupportsTheGridProtocolAndTheFilters()
    {
        var (client, _, contact) = await SeedAsync("BpGrid");
        using var http = client;
        var firstOrder = await http.CreateOrderWithRatesAsync(contact);
        var secondOrder = await http.CreateOrderWithRatesAsync(contact);
        var first = await http.CreatePlanAsync(firstOrder.Id(), Fixed("One", 50m, 9), Fixed("Two", 30m, 3));
        var second = await http.CreatePlanAsync(secondOrder.Id(), Fixed("Three", 150m, 1));
        var thirdOrder = await http.CreateOrderWithRatesAsync(contact);
        var third = await http.CreatePlanAsync(thirdOrder.Id(), Fixed("Four", 10m, 2));
        using var cancel = await http.CancelPlanAsync(second.Id());

        using var all = await http.GetAtAsync(Root);
        using var descending = await http.GetAtAsync($"{Root}?sort_by=total_amount&sort_dir=desc");
        using var ascending = await http.GetAtAsync($"{Root}?sort_by=total_amount&sort_dir=asc");
        using var page = await http.GetAtAsync($"{Root}?sort_by=total_amount&sort_dir=desc&per_page=2&page=2");
        using var byOrder = await http.GetAtAsync($"{Root}?sales_order_id={firstOrder.Id()}");
        using var byStatus = await http.GetAtAsync($"{Root}?status=cancelled");
        using var byGridFilter = await http.GetAtAsync($"{Root}?filter[status][]=active");
        using var invalidStatus = await http.GetAtAsync($"{Root}?status=bogus");
        using var invalidOrder = await http.GetAtAsync($"{Root}?sales_order_id=not-a-guid");
        using var values = await http.GetAtAsync($"{Root}?grid_values=status");

        var allBody = await all.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.OK, cancel.StatusCode);
        Assert.Equal([third.Id(), second.Id(), first.Id()], allBody.Strings("id"));
        var firstRow = allBody.GetProperty("data").EnumerateArray().Single(row => string.Equals(row.Id(), first.Id(), StringComparison.Ordinal));
        Assert.Equal(["Two", "One"], firstRow.GetProperty("items").EnumerateArray().Select(item => item.GetProperty("name").GetString()));
        Assert.Equal([second.Id(), first.Id(), third.Id()], (await descending.ReadJsonAsync()).Strings("id"));
        Assert.Equal([third.Id(), first.Id(), second.Id()], (await ascending.ReadJsonAsync()).Strings("id"));
        var pageBody = await page.ReadJsonAsync();
        var meta = pageBody.GetProperty("meta");
        Assert.Equal([third.Id()], pageBody.Strings("id"));
        Assert.Equal((2, 2, 3, 2), (meta.GetProperty("current_page").GetInt32(), meta.GetProperty("per_page").GetInt32(), meta.GetProperty("total").GetInt32(), meta.GetProperty("last_page").GetInt32()));
        Assert.Equal([first.Id()], (await byOrder.ReadJsonAsync()).Strings("id"));
        Assert.Equal([second.Id()], (await byStatus.ReadJsonAsync()).Strings("id"));
        Assert.Equal([third.Id(), first.Id()], (await byGridFilter.ReadJsonAsync()).Strings("id"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalidStatus.StatusCode);
        Assert.True((await invalidStatus.ReadJsonAsync()).HasError("status"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalidOrder.StatusCode);
        var valuesBody = await values.ReadJsonAsync();
        Assert.Equal("status", valuesBody.GetProperty("meta").GetProperty("column").GetString());
        var counts = valuesBody.GetProperty("data").EnumerateArray().ToDictionary(v => v.GetProperty("value").GetString()!, v => v.GetProperty("count").GetInt32(), StringComparer.Ordinal);
        Assert.Equal(new Dictionary<string, int>(StringComparer.Ordinal) { ["active"] = 2, ["cancelled"] = 1 }, counts);
    }

    [Fact]
    public async Task Run_ReportsTheItemsThatCannotBeInvoicedAndKeepsGoing()
    {
        var (client, world, contact) = await SeedAsync("BpRunErrors");
        using var http = client;
        var good = await http.CreateOrderWithRatesAsync(contact);
        var goodPlan = await http.CreatePlanAsync(good.Id(), Percent("Good", 100m, -3));
        var dollars = await CreateOrderAsync(http, contact, "USD");
        var dollarPlan = await http.CreatePlanAsync(dollars, Percent("Dollars", 100m, -4));
        var cancelledOrder = await http.CreateOrderWithRatesAsync(contact);
        var cancelledPlan = await http.CreatePlanAsync(cancelledOrder.Id(), Percent("Cancelled", 100m, -2));
        using var cancelOrder = await http.PostAsJsonAsync($"/api/v1/sales/orders/{cancelledOrder.Id()}/cancel", new { reason = "x" });

        using var run = await http.RunAsync(0);
        var result = (await run.ReadJsonAsync()).GetProperty("data");
        await factory.SeedExchangeRateAsync(world.Tenant, "USD", "EUR", DateOnly.FromDateTime(DateTime.UtcNow).AddDays(-1), 0.9m);
        using var retry = await http.RunAsync(0);
        var retried = (await retry.ReadJsonAsync()).GetProperty("data");
        var dollarInvoice = retried.GetProperty("invoices")[0];

        Assert.Equal(HttpStatusCode.OK, cancelOrder.StatusCode);
        Assert.Equal(HttpStatusCode.OK, run.StatusCode);
        Assert.Equal(1, result.GetProperty("invoices").GetArrayLength());
        var errors = result.GetProperty("errors").EnumerateArray().ToList();
        Assert.Equal(2, errors.Count);
        Assert.Equal(
            new[] { (dollarPlan.Id(), dollarPlan.ItemIds()[0]), (cancelledPlan.Id(), cancelledPlan.ItemIds()[0]) }.Order().ToArray(),
            errors.Select(e => (e.GetProperty("billing_plan_id").GetString()!, e.GetProperty("item_id").GetString()!)).Order().ToArray());
        Assert.All(errors, e => Assert.False(string.IsNullOrWhiteSpace(e.GetProperty("message").GetString())));
        Assert.Equal("completed", (await http.GetPlanAsync(goodPlan.Id())).GetProperty("status").GetString());
        Assert.Equal("active", (await http.GetPlanAsync(cancelledPlan.Id())).GetProperty("status").GetString());
        Assert.Equal("completed", (await http.GetPlanAsync(dollarPlan.Id())).GetProperty("status").GetString());
        Assert.Equal((1, 1), (retried.GetProperty("invoices").GetArrayLength(), retried.GetProperty("errors").GetArrayLength()));
        Assert.Equal(("USD", 0.9m), (dollarInvoice.GetProperty("currency").GetString(), dollarInvoice.GetProperty("exchange_rate").AsDecimal()));
    }

    [Fact]
    public async Task InvoiceItem_OfAForeignCurrencyOrderNeedsAnExchangeRate()
    {
        var (client, world, contact) = await SeedAsync("BpRate");
        using var http = client;
        var order = await CreateOrderAsync(http, contact, "USD");
        var plan = await http.CreatePlanAsync(order, Percent("Dollars", 100m, 0));
        var item = plan.ItemIds()[0];

        using var missing = await http.InvoiceItemAsync(plan.Id(), item);
        var problem = await missing.ReadJsonAsync();
        var untouched = await http.GetPlanAsync(plan.Id());
        await factory.SeedExchangeRateAsync(world.Tenant, "USD", "EUR", DateOnly.FromDateTime(DateTime.UtcNow).AddDays(-1), 0.9m);
        using var issued = await http.InvoiceItemAsync(plan.Id(), item);
        var invoice = (await issued.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.Equal("exchange_rate_missing", problem.GetProperty("code").GetString());
        Assert.Equal(("active", "pending"), (untouched.GetProperty("status").GetString(), untouched.GetProperty("items")[0].GetProperty("status").GetString()));
        Assert.Equal(HttpStatusCode.Created, issued.StatusCode);
        Assert.Equal(("USD", 0.9m, "exchange_rate_service"), (invoice.GetProperty("currency").GetString(), invoice.GetProperty("exchange_rate").AsDecimal(), invoice.GetProperty("exchange_rate_source").GetString()));
    }

    private static async Task<string> CreateOrderAsync(HttpClient client, Guid contact, string currency)
    {
        var items = new[] { new { description = "Widget", quantity = 2m, unit_price = 50m, tax_rate = 22m } };
        using var response = await client.PostAsJsonAsync(SalesOrdersTestSupport.Root, new { contact_id = contact, date = "2026-03-01", currency, status = "confirmed", items });
        var json = await response.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return json.GetProperty("data").Id();
    }

    private async Task<(HttpClient Client, CatalogWorld World, Guid Contact)> SeedAsync(string label)
    {
        var world = await factory.SeedCatalogWorldAsync(label);
        await factory.UseAccountingCurrencyAsync(world.Tenant, "EUR");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        return (await factory.CreateBearerClientAsync(world.OwnerEmail), world, contact);
    }
}
