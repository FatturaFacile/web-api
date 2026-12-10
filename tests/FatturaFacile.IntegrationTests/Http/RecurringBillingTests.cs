// <copyright file="RecurringBillingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The periodic billing of the recurring contracts: the immediate billing of a contract, the preview and the billing runs.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class RecurringBillingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/recurring-contracts";
    private const string Billing = "/api/v1/recurring-billing";
    private const string Contacts = "/api/v1/crm/contacts";

    [Fact]
    public async Task BillNow_GeneratesTheInvoiceAndAdvancesTheContract()
    {
        var world = await factory.SeedInvoicingWorldAsync("RcbBillNow");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await CreateAsync(client, await CustomerAsync(client), "Support plan");

        using var billed = await client.PostAsJsonAsync($"{Root}/{id}/bill-now", new { });
        var result = await DataAsync(billed);
        var invoice = await client.GetInvoiceAsync(result.GetProperty("invoice_id").GetString()!);
        using var shown = await client.GetAtAsync($"{Root}/{id}");
        var contract = await DataAsync(shown);
        using var again = await client.PostAsJsonAsync($"{Root}/{id}/bill-now", new { });
        using var runs = await client.GetAtAsync($"{Billing}/runs");

        Assert.Equal(HttpStatusCode.OK, billed.StatusCode);
        Assert.Equal("244.0000", result.GetProperty("total_gross").GetString());
        Assert.False(string.IsNullOrWhiteSpace(result.GetProperty("invoice_number").GetString()));
        Assert.Equal("posted", invoice.GetProperty("status").GetString());
        Assert.Equal(244m, invoice.GetProperty("total_gross").AsDecimal());
        Assert.Equal(200m, invoice.GetProperty("total_net").AsDecimal());
        Assert.Contains("Recurring contract", invoice.GetProperty("notes").GetString(), StringComparison.Ordinal);
        Assert.Contains("Support plan", invoice.GetProperty("notes").GetString(), StringComparison.Ordinal);
        Assert.Contains("2026-01-01 - 2026-01-31", invoice.GetProperty("items")[0].GetProperty("description").GetString(), StringComparison.Ordinal);
        Assert.Equal("2026-01-31", contract.GetProperty("last_billed_date").GetString());
        Assert.Equal("2026-02-01", contract.GetProperty("next_billing_date").GetString());
        Assert.Equal(HttpStatusCode.OK, again.StatusCode);
        var list = (await runs.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(2, list.GetArrayLength());
        Assert.All(list.EnumerateArray(), run =>
        {
            Assert.Equal("manual", run.GetProperty("run_type").GetString());
            Assert.Equal("completed", run.GetProperty("status").GetString());
            Assert.Equal(1, run.GetProperty("contracts_processed").GetInt32());
            Assert.Equal(1, run.GetProperty("invoices_generated").GetInt32());
            Assert.Equal("244.0000", run.GetProperty("total_amount").GetString());
            Assert.Equal("success", run.GetProperty("items")[0].GetProperty("status").GetString());
        });
    }

    [Fact]
    public async Task BillNow_FallsDueAfterTheDaysOfThePaymentTerm_OrThirtyDays()
    {
        var world = await factory.SeedInvoicingWorldAsync("RcbDue");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var customer = await CustomerAsync(client);
        var term = await client.CreatePaymentTermAsync(45, endOfMonth: false);
        var withTerm = await CreateAsync(client, customer, tweak: body => body["payment_term_id"] = term);
        var withoutTerm = await CreateAsync(client, customer);

        using var first = await client.PostAsJsonAsync($"{Root}/{withTerm}/bill-now", new { });
        using var second = await client.PostAsJsonAsync($"{Root}/{withoutTerm}/bill-now", new { });
        var termInvoice = await client.GetInvoiceAsync((await DataAsync(first)).GetProperty("invoice_id").GetString()!);
        var plainInvoice = await client.GetInvoiceAsync((await DataAsync(second)).GetProperty("invoice_id").GetString()!);

        Assert.Equal(45, DaysToDue(termInvoice));
        Assert.Equal(30, DaysToDue(plainInvoice));
    }

    [Fact]
    public async Task BillNow_RefusesAContractWithoutLines_AndOneInAForeignCurrency()
    {
        var world = await factory.SeedInvoicingWorldAsync("RcbBillNowErrors");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var customer = await CustomerAsync(client);
        var empty = await CreateAsync(client, customer);
        using var emptied = await client.PutAsJsonAsync($"{Root}/{empty}", new { lines = Array.Empty<object>() });
        var foreign = await CreateAsync(client, customer, tweak: body => body["currency"] = "CHF");

        using var noLines = await client.PostAsJsonAsync($"{Root}/{empty}/bill-now", new { });
        using var noRate = await client.PostAsJsonAsync($"{Root}/{foreign}/bill-now", new { });
        using var shown = await client.GetAtAsync($"{Root}/{foreign}");
        using var runs = await client.GetAtAsync($"{Billing}/runs");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, noLines.StatusCode);
        Assert.True((await noLines.ReadJsonAsync()).HasError("contract"));
        Assert.False(noRate.IsSuccessStatusCode);
        Assert.Equal("2026-01-01", (await DataAsync(shown)).GetProperty("next_billing_date").GetString());
        Assert.Equal(0, (await DataAsync(runs)).GetArrayLength());
    }

    [Fact]
    public async Task BillNow_PastTheEnd_ExpiresOrRenewsTheContract()
    {
        var world = await factory.SeedInvoicingWorldAsync("RcbEnd");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var customer = await CustomerAsync(client);
        var expiring = await CreateAsync(client, customer, tweak: body => body["end_date"] = "2026-01-15");
        var renewing = await CreateAsync(client, customer, tweak: body =>
        {
            body["end_date"] = "2026-01-15";
            body["auto_renew"] = true;
            body["renewal_period_months"] = 12;
        });

        using var first = await client.PostAsJsonAsync($"{Root}/{expiring}/bill-now", new { });
        using var second = await client.PostAsJsonAsync($"{Root}/{renewing}/bill-now", new { });
        using var expired = await client.GetAtAsync($"{Root}/{expiring}");
        using var renewed = await client.GetAtAsync($"{Root}/{renewing}");

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        var expiredData = await DataAsync(expired);
        Assert.Equal("expired", expiredData.GetProperty("status").GetString());
        Assert.Equal("2026-02-01", expiredData.GetProperty("next_billing_date").GetString());
        var renewedData = await DataAsync(renewed);
        Assert.Equal("active", renewedData.GetProperty("status").GetString());
        Assert.Equal("2027-01-15", renewedData.GetProperty("end_date").GetString());
    }

    [Fact]
    public async Task Preview_ListsTheContractsThatAreDue()
    {
        var world = await factory.SeedInvoicingWorldAsync("RcbPreview");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var customer = await CustomerAsync(client);
        var due = await CreateAsync(client, customer, "Due");
        _ = await CreateAsync(client, customer, "Later", body => body["next_billing_date"] = "2999-01-01");
        _ = await CreateAsync(client, customer, "Draft", body => body["status"] = "draft");

        using var preview = await client.GetAtAsync($"{Billing}/preview?cutoff_date=2026-01-31");
        using var early = await client.GetAtAsync($"{Billing}/preview?cutoff_date=2025-12-31");
        using var today = await client.GetAtAsync($"{Billing}/preview");
        using var bad = await client.GetAtAsync($"{Billing}/preview?cutoff_date=soon");

        Assert.Equal(HttpStatusCode.OK, preview.StatusCode);
        var data = await DataAsync(preview);
        Assert.Equal("2026-01-31", data.GetProperty("cutoff_date").GetString());
        Assert.Equal(1, data.GetProperty("total_due").GetInt32());
        var item = data.GetProperty("items")[0];
        Assert.Equal(due, item.GetProperty("contract_id").GetString());
        Assert.Equal("EUR", item.GetProperty("currency").GetString());
        Assert.StartsWith("Acme ", item.GetProperty("customer_name").GetString(), StringComparison.Ordinal);
        Assert.Equal("2026-01-01", item.GetProperty("period_start").GetString());
        Assert.Equal("2026-01-31", item.GetProperty("period_end").GetString());
        Assert.Equal("2026-01-01", item.GetProperty("next_billing_date").GetString());
        Assert.Equal("200.0000", item.GetProperty("subtotal").GetString());
        Assert.Equal("44.0000", item.GetProperty("tax").GetString());
        Assert.Equal("244.0000", item.GetProperty("total").GetString());
        Assert.Equal($"contract:{due}:2026-01-01:2026-01-31", item.GetProperty("idempotency_key").GetString());
        Assert.False(item.GetProperty("is_already_billed").GetBoolean());
        Assert.Equal(0, (await DataAsync(early)).GetProperty("total_due").GetInt32());
        Assert.Equal(1, (await DataAsync(today)).GetProperty("total_due").GetInt32());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, bad.StatusCode);
        Assert.True((await bad.ReadJsonAsync()).HasError("cutoff_date"));
    }

    [Fact]
    public async Task Run_BillsTheDueContracts_AndReportsTheOnesThatFail()
    {
        var world = await factory.SeedInvoicingWorldAsync("RcbRun");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var customer = await CustomerAsync(client);
        var good = await CreateAsync(client, customer, "Good");
        var foreign = await CreateAsync(client, customer, "Foreign", body => body["currency"] = "CHF");
        _ = await CreateAsync(client, customer, "Later", body => body["next_billing_date"] = "2999-01-01");

        using var run = await client.PostAsJsonAsync($"{Billing}/runs", new { cutoff_date = "2026-01-31" });
        var data = await DataAsync(run);
        using var preview = await client.GetAtAsync($"{Billing}/preview?cutoff_date=2026-01-31");
        using var shown = await client.GetAtAsync($"{Billing}/runs/{data.Id()}");

        Assert.Equal(HttpStatusCode.Created, run.StatusCode);
        Assert.Equal("partial_failure", data.GetProperty("status").GetString());
        Assert.Equal("manual", data.GetProperty("run_type").GetString());
        Assert.Equal("2026-01-31", data.GetProperty("target_date").GetString());
        Assert.Equal(2, data.GetProperty("contracts_processed").GetInt32());
        Assert.Equal(1, data.GetProperty("invoices_generated").GetInt32());
        Assert.Equal("244.0000", data.GetProperty("total_amount").GetString());
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("started_at").ValueKind);
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("finished_at").ValueKind);
        var items = data.GetProperty("items").EnumerateArray().ToList();
        var success = Assert.Single(items, i => string.Equals(i.GetProperty("status").GetString(), "success", StringComparison.Ordinal));
        var failed = Assert.Single(items, i => string.Equals(i.GetProperty("status").GetString(), "failed", StringComparison.Ordinal));
        Assert.Equal(good, success.GetProperty("recurring_contract_id").GetString());
        Assert.StartsWith("Good-", success.GetProperty("contract_number").GetString(), StringComparison.Ordinal);
        Assert.StartsWith("Acme ", success.GetProperty("customer_name").GetString(), StringComparison.Ordinal);
        Assert.Equal("2026-01-01", success.GetProperty("billing_period_start").GetString());
        Assert.Equal("2026-01-31", success.GetProperty("billing_period_end").GetString());
        Assert.Equal($"contract:{good}:2026-01-01:2026-01-31", success.GetProperty("idempotency_key").GetString());
        Assert.False(string.IsNullOrWhiteSpace(success.GetProperty("invoice_number").GetString()));
        Assert.Equal("244.0000", success.GetProperty("invoice_total").GetString());
        Assert.Equal(foreign, failed.GetProperty("recurring_contract_id").GetString());
        Assert.False(string.IsNullOrWhiteSpace(failed.GetProperty("error_message").GetString()));
        Assert.Equal(JsonValueKind.Null, failed.GetProperty("invoice_id").ValueKind);
        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Equal(2, (await DataAsync(shown)).GetProperty("items").GetArrayLength());
        var remaining = (await DataAsync(preview)).GetProperty("items").EnumerateArray().Select(i => i.GetProperty("contract_id").GetString()).ToList();
        Assert.Equal([foreign], remaining);
    }

    [Fact]
    public async Task Run_OfOnlyFailingContracts_Fails_AndASecondRunSkipsABilledCycle()
    {
        var world = await factory.SeedInvoicingWorldAsync("RcbRunSkip");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var customer = await CustomerAsync(client);
        var id = await CreateAsync(client, customer, "Billed once");
        var foreign = await CreateAsync(client, customer, "Foreign", body => body["currency"] = "CHF");

        using var first = await client.PostAsJsonAsync($"{Billing}/runs", new { cutoff_date = "2026-01-31", contract_ids = new[] { id } });
        var firstData = await DataAsync(first);
        using var rewind = await client.PutAsJsonAsync($"{Root}/{id}", new { next_billing_date = "2026-01-01" });
        using var failing = await client.PostAsJsonAsync($"{Billing}/runs", new { cutoff_date = "2026-01-31", contract_ids = new[] { foreign } });
        using var second = await client.PostAsJsonAsync($"{Billing}/runs", new { cutoff_date = "2026-01-31", contract_ids = new[] { id } });
        var secondData = await DataAsync(second);
        using var shown = await client.GetAtAsync($"{Root}/{id}");

        Assert.Equal("completed", firstData.GetProperty("status").GetString());
        Assert.Equal(1, firstData.GetProperty("invoices_generated").GetInt32());
        var failedRun = await DataAsync(failing);
        Assert.Equal("failed", failedRun.GetProperty("status").GetString());
        Assert.Equal(0, failedRun.GetProperty("invoices_generated").GetInt32());
        Assert.Equal("0.0000", failedRun.GetProperty("total_amount").GetString());
        Assert.Equal("completed", secondData.GetProperty("status").GetString());
        Assert.Equal(0, secondData.GetProperty("invoices_generated").GetInt32());
        var skipped = secondData.GetProperty("items")[0];
        Assert.Equal("skipped", skipped.GetProperty("status").GetString());
        Assert.Equal($"Billing period already processed in run {firstData.Id()}", skipped.GetProperty("error_message").GetString());
        Assert.Equal(firstData.GetProperty("items")[0].GetProperty("invoice_id").GetString(), skipped.GetProperty("invoice_id").GetString());
        Assert.Equal("2026-02-01", (await DataAsync(shown)).GetProperty("next_billing_date").GetString());
    }

    [Fact]
    public async Task Run_WithoutABody_UsesTodayAndCanBeRepeatedSafely()
    {
        var world = await factory.SeedInvoicingWorldAsync("RcbRunToday");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await CreateAsync(client, await CustomerAsync(client));
        var key = "rcb-" + Guid.NewGuid().ToString("N");

        using var first = await client.PostIdempotentAsync($"{Billing}/runs", new { }, key);
        using var replay = await client.PostIdempotentAsync($"{Billing}/runs", new { }, key);
        using var empty = await client.PostAsync($"{Billing}/runs", content: null);
        using var list = await client.GetAtAsync($"{Billing}/runs?per_page=1");
        var page = await list.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal((await DataAsync(first)).Id(), (await DataAsync(replay)).Id());
        Assert.Equal(1, (await DataAsync(first)).GetProperty("invoices_generated").GetInt32());
        Assert.Equal(HttpStatusCode.Created, empty.StatusCode);
        Assert.Equal(1, (await DataAsync(empty)).GetProperty("contracts_processed").GetInt32());
        Assert.Equal(1, page.GetProperty("data").GetArrayLength());
        Assert.Equal(2, page.GetProperty("meta").GetProperty("total").GetInt32());
    }

    [Fact]
    public async Task Run_ValidatesTheBody()
    {
        var world = await factory.SeedInvoicingWorldAsync("RcbRunErrors");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var dates = await client.PostAsJsonAsync($"{Billing}/runs", new { cutoff_date = "soon" });
        using var ids = await client.PostAsJsonAsync($"{Billing}/runs", new { contract_ids = new[] { "x", Guid.NewGuid().ToString() } });
        using var notArray = await client.PostAsJsonAsync($"{Billing}/runs", new { contract_ids = "x" });
        using var mixed = await client.PostAsJsonAsync($"{Billing}/runs", new { contract_ids = new object[] { 5 } });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, dates.StatusCode);
        Assert.True((await dates.ReadJsonAsync()).HasError("cutoff_date"));
        var errors = await ids.ReadJsonAsync();
        Assert.True(errors.HasError("contract_ids.0") && errors.HasError("contract_ids.1"));
        Assert.True((await notArray.ReadJsonAsync()).HasError("contract_ids"));
        Assert.True((await mixed.ReadJsonAsync()).HasError("contract_ids.0"));
    }

    [Fact]
    public async Task Runs_ListAndShow_AreTenantScoped()
    {
        var world = await factory.SeedInvoicingWorldAsync("RcbRuns");
        var other = await factory.SeedInvoicingWorldAsync("RcbRunsOther");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        _ = await CreateAsync(owner, await CustomerAsync(owner));
        using var run = await owner.PostAsJsonAsync($"{Billing}/runs", new { cutoff_date = "2026-01-31" });
        var id = (await DataAsync(run)).Id();

        using var list = await owner.GetAtAsync($"{Billing}/runs?sort_by=status&sort_dir=asc");
        using var values = await owner.GetAtAsync($"{Billing}/runs?grid_values=status");
        using var strangerList = await stranger.GetAtAsync($"{Billing}/runs");
        using var strangerShow = await stranger.GetAtAsync($"{Billing}/runs/{id}");
        using var missing = await owner.GetAtAsync($"{Billing}/runs/{Guid.NewGuid()}");

        Assert.Equal(id, (await DataAsync(list))[0].Id());
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
        Assert.Equal(0, (await DataAsync(strangerList)).GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, strangerShow.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Billing_IsGuardedByModuleAndAuthentication()
    {
        var world = await factory.SeedInvoicingWorldAsync("RcbAccess");
        var (_, blockedEmail) = await factory.AddMemberAsync(world.Tenant, "RcbBlocked", TenantRoles.Member, "deny:invoicing");
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var blocked = await factory.CreateBearerClientAsync(blockedEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var read = await reader.GetAtAsync($"{Billing}/runs");
        using var preview = await reader.GetAtAsync($"{Billing}/preview");
        using var write = await reader.PostAsJsonAsync($"{Billing}/runs", new { });
        using var blockedPreview = await blocked.GetAtAsync($"{Billing}/preview");
        using var blockedRuns = await blocked.GetAtAsync($"{Billing}/runs");
        using var blockedShow = await blocked.GetAtAsync($"{Billing}/runs/{Guid.NewGuid()}");
        using var unauthenticated = await anonymous.GetAtAsync($"{Billing}/runs");

        Assert.Equal(HttpStatusCode.OK, read.StatusCode);
        Assert.Equal(HttpStatusCode.OK, preview.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, write.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, blockedPreview.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, blockedRuns.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, blockedShow.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
    }

    private static int DaysToDue(JsonElement invoice)
    {
        var date = DateOnly.ParseExact(invoice.GetProperty("date").GetString()!, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        var due = DateOnly.ParseExact(invoice.GetProperty("due_date").GetString()!, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        return due.DayNumber - date.DayNumber;
    }

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response) => (await response.ReadJsonAsync()).GetProperty("data");

    private static async Task<string> CustomerAsync(HttpClient client)
    {
        var contact = await client.CreateAsync(Contacts, new { type = "customer", company_name = "Acme " + Guid.NewGuid().ToString("N")[..6], country = "CH" });
        return contact.Id();
    }

    private static async Task<string> CreateAsync(HttpClient client, string customer, string? title = null, Action<Dictionary<string, object?>>? tweak = null)
    {
        var body = new Dictionary<string, object?>
        {
            ["customer_id"] = customer,
            ["title"] = title ?? ("Maintenance " + Guid.NewGuid().ToString("N")[..6]),
            ["contract_type"] = "maintenance",
            ["contract_number"] = (title ?? "CTR") + "-" + Guid.NewGuid().ToString("N")[..6],
            ["start_date"] = "2026-01-01",
            ["status"] = "active",
            ["billing_frequency"] = "monthly",
            ["billing_timing"] = "in_advance",
            ["currency"] = "EUR",
            ["lines"] = new[] { new { description = "Support", quantity = 2m, unit_price = 100m, tax_rate = 22m } },
        };
        tweak?.Invoke(body);
        using var response = await client.PostAsJsonAsync(Root, body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await DataAsync(response)).Id();
    }
}
