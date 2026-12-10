// <copyright file="RecurringContractsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.RecurringContracts;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The recurring contract endpoints: CRUD, grid and legacy filters, metrics, access and tenant isolation.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class RecurringContractsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/recurring-contracts";
    private const string Contacts = "/api/v1/crm/contacts";

    [Fact]
    public async Task Create_StoresTheContractWithItsLinesAndClause()
    {
        var world = await factory.SeedInvoicingWorldAsync("RcCreate");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var customer = await CustomerAsync(client);
        var body = Body(customer);
        body["indexation_clause"] = new { index_type = "istat_foi", base_index_value = 100.5, base_index_period = "2026-01", next_adjustment_date = "2027-01-01", floor_percent = 0, cap_percent = 5 };
        body["lines"] = new[] { Line("Support", 2m, 100m, 7.7m), Line("Hosting", 1m, 50m, 0m) };

        using var created = await client.PostAsJsonAsync(Root, body);
        var data = await DataAsync(created);

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.StartsWith("CTR-", data.GetProperty("contract_number").GetString(), StringComparison.Ordinal);
        Assert.Equal("draft", data.GetProperty("status").GetString());
        Assert.Equal("2026-01-01", data.GetProperty("next_billing_date").GetString());
        Assert.Equal("250.0000", data.GetProperty("subtotal").GetString());
        Assert.Equal("265.4000", data.GetProperty("total").GetString());
        Assert.Equal(customer, data.GetProperty("customer").GetProperty("id").GetString());
        Assert.Equal(2, data.GetProperty("lines").GetArrayLength());
        Assert.Equal("200.0000", data.GetProperty("lines")[0].GetProperty("line_subtotal").GetString());
        Assert.Equal("1.0000", data.GetProperty("lines")[1].GetProperty("quantity").GetString());
        var clause = data.GetProperty("indexation_clause");
        Assert.Equal("istat_foi", clause.GetProperty("index_type").GetString());
        Assert.Equal("100.00", clause.GetProperty("pass_through_percent").GetString());
        Assert.Equal("5.00", clause.GetProperty("cap_percent").GetString());
        Assert.False(data.TryGetProperty("indexation_logs", out _));
        var stored = await factory.InGlobalScopeAsync(ctx => ctx.Set<RecurringContract>().IgnoreQueryFilters().AsNoTracking().SingleAsync(c => c.TenantId == world.Tenant));
        Assert.Equal(world.Tenant, stored.TenantId);
    }

    [Fact]
    public async Task Create_ValidatesItsFields()
    {
        var world = await factory.SeedInvoicingWorldAsync("RcInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var customer = await CustomerAsync(client);

        using var empty = await client.PostAsJsonAsync(Root, new { });
        using var types = await client.PostAsJsonAsync(Root, new { customer_id = 5, title = 3, start_date = "yesterday", auto_renew = "maybe", lines = "x", indexation_clause = 4 });
        var bad = Body(customer);
        bad["billing_frequency"] = "custom_days";
        bad["end_date"] = "2025-01-01";
        bad["currency"] = "USD";
        bad["customer_id"] = Guid.NewGuid();
        bad["lines"] = new object[] { new { description = string.Empty, quantity = 0, unit_price = -1, product_id = Guid.NewGuid() } };
        using var rules = await client.PostAsJsonAsync(Root, bad);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        var required = await empty.ReadJsonAsync();
        Assert.True(required.HasError("customer_id") && required.HasError("title") && required.HasError("lines") && required.HasError("currency"));
        var typed = await types.ReadJsonAsync();
        Assert.True(typed.HasError("customer_id") && typed.HasError("title") && typed.HasError("start_date"));
        Assert.True(typed.HasError("auto_renew") && typed.HasError("lines"));
        var errors = await rules.ReadJsonAsync();
        Assert.True(errors.HasError("custom_interval_days") && errors.HasError("end_date") && errors.HasError("currency") && errors.HasError("customer_id"));
        Assert.True(errors.HasError("lines.0.description") && errors.HasError("lines.0.quantity") && errors.HasError("lines.0.unit_price") && errors.HasError("lines.0.product_id"));
    }

    [Fact]
    public async Task Create_RefusesADuplicateNumber_AndAUnknownPaymentTerm()
    {
        var world = await factory.SeedInvoicingWorldAsync("RcDuplicate");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var customer = await CustomerAsync(client);
        var first = Body(customer, number: "CTR-DUP");
        var second = Body(customer, number: "CTR-DUP");
        second["payment_term_id"] = Guid.NewGuid();

        using var created = await client.PostAsJsonAsync(Root, first);
        using var duplicate = await client.PostAsJsonAsync(Root, second);

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        var errors = await duplicate.ReadJsonAsync();
        Assert.True(errors.HasError("contract_number") && errors.HasError("payment_term_id"));
    }

    [Fact]
    public async Task Create_WithAPaymentTermAndOptions_KeepsThem()
    {
        var world = await factory.SeedInvoicingWorldAsync("RcOptions");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var customer = await CustomerAsync(client);
        var term = await client.CreatePaymentTermAsync(30, endOfMonth: false);

        var id = await CreateAsync(client, customer, tweak: body =>
        {
            body["payment_term_id"] = term;
            body["payment_method"] = "bank transfer";
            body["auto_renew"] = true;
            body["renewal_period_months"] = 12;
            body["notice_period_days"] = 60;
            body["invoice_auto_issue"] = true;
            body["status"] = "active";
            body["next_billing_date"] = "2026-02-01";
            body["notes"] = "Handle with care";
        });
        using var shown = await client.GetAtAsync($"{Root}/{id}");
        var data = await DataAsync(shown);

        Assert.Equal(term, data.GetProperty("payment_term_id").GetString());
        Assert.Equal("bank transfer", data.GetProperty("payment_method").GetString());
        Assert.True(data.GetProperty("auto_renew").GetBoolean());
        Assert.Equal(60, data.GetProperty("notice_period_days").GetInt32());
        Assert.True(data.GetProperty("invoice_auto_issue").GetBoolean());
        Assert.Equal("active", data.GetProperty("status").GetString());
        Assert.Equal("2026-02-01", data.GetProperty("next_billing_date").GetString());
        Assert.Equal(0, data.GetProperty("indexation_logs").GetArrayLength());
    }

    [Fact]
    public async Task Create_WithAnIdempotencyKey_AddsOneContract()
    {
        var world = await factory.SeedInvoicingWorldAsync("RcIdem");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var customer = await CustomerAsync(client);
        var body = Body(customer, number: "CTR-IDEM");
        var key = "rc-" + Guid.NewGuid().ToString("N");

        using var first = await client.PostIdempotentAsync(Root, body, key);
        using var replay = await client.PostIdempotentAsync(Root, body, key);
        using var list = await client.GetAtAsync(Root);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal((await DataAsync(first)).Id(), (await DataAsync(replay)).Id());
        Assert.Equal(1, (await DataAsync(list)).GetArrayLength());
    }

    [Fact]
    public async Task Update_ChangesOnlyTheFieldsSent_AndReplacesTheLines()
    {
        var world = await factory.SeedInvoicingWorldAsync("RcUpdate");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var customer = await CustomerAsync(client);
        var id = await CreateAsync(client, customer, "Before");

        using var title = await client.PutAsJsonAsync($"{Root}/{id}", new { title = "After", end_date = "2026-12-31", notes = "n" });
        using var lines = await client.PutAsJsonAsync($"{Root}/{id}", new { lines = new[] { Line("Only", 1m, 10m, 0m) } });
        using var clause = await client.PutAsJsonAsync($"{Root}/{id}", new { indexation_clause = new { index_type = "swiss_ipc", base_index_value = 100, base_index_period = "2026-01", next_adjustment_date = "2027-01-01", adjustment_frequency_months = 6 } });
        using var merged = await client.PutAsJsonAsync($"{Root}/{id}", new { indexation_clause = new { index_type = "swiss_ipc", base_index_value = 110, base_index_period = "2026-02", next_adjustment_date = "2027-02-01", cap_percent = 3 } });
        using var cleared = await client.PutAsJsonAsync($"{Root}/{id}", new { end_date = (string?)null });

        var afterTitle = await DataAsync(title);
        Assert.Equal("After", afterTitle.GetProperty("title").GetString());
        Assert.Equal("2026-12-31", afterTitle.GetProperty("end_date").GetString());
        Assert.Equal(1, afterTitle.GetProperty("lines").GetArrayLength());
        Assert.Equal("Support", afterTitle.GetProperty("lines")[0].GetProperty("description").GetString());
        var afterLines = await DataAsync(lines);
        Assert.Equal(["Only"], afterLines.GetProperty("lines").EnumerateArray().Select(l => l.GetProperty("description").GetString()!));
        Assert.Equal("10.0000", afterLines.GetProperty("subtotal").GetString());
        Assert.Equal(6, (await DataAsync(clause)).GetProperty("indexation_clause").GetProperty("adjustment_frequency_months").GetInt32());
        var afterMerge = (await DataAsync(merged)).GetProperty("indexation_clause");
        Assert.Equal("110.0000", afterMerge.GetProperty("base_index_value").GetString());
        Assert.Equal(6, afterMerge.GetProperty("adjustment_frequency_months").GetInt32());
        Assert.Equal("3.00", afterMerge.GetProperty("cap_percent").GetString());
        Assert.Equal(JsonValueKind.Null, (await DataAsync(cleared)).GetProperty("end_date").ValueKind);
    }

    [Fact]
    public async Task Update_ValidatesAndFindsTheContract()
    {
        var world = await factory.SeedInvoicingWorldAsync("RcUpdateErrors");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var customer = await CustomerAsync(client);
        var id = await CreateAsync(client, customer);
        _ = await CreateAsync(client, customer, tweak: body => body["contract_number"] = "CTR-TAKEN");

        using var missing = await client.PutAsJsonAsync($"{Root}/{Guid.NewGuid()}", new { title = "Nope" });
        using var invalid = await client.PutAsJsonAsync($"{Root}/{id}", new { title = string.Empty, currency = "USD", contract_number = "CTR-TAKEN" });
        using var types = await client.PutAsJsonAsync($"{Root}/{id}", new { title = 5, lines = new[] { new { description = 4 } } });

        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        var errors = await invalid.ReadJsonAsync();
        Assert.True(errors.HasError("title") && errors.HasError("currency") && errors.HasError("contract_number"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, types.StatusCode);
        Assert.True((await types.ReadJsonAsync()).HasError("lines.0.description"));
    }

    [Fact]
    public async Task Show_ReturnsTheContractWithItsHistory()
    {
        var world = await factory.SeedInvoicingWorldAsync("RcShow");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var customer = await CustomerAsync(client);
        var id = await CreateAsync(client, customer);
        await factory.InGlobalScopeAsync(async ctx =>
        {
            var clause = new ContractIndexationClause(Guid.Parse(id), "istat_foi", 100m, "2026-01", new DateOnly(2027, 1, 1));
            clause.AssignTenant(world.Tenant);
            _ = ctx.Add(clause);
            var older = new ContractIndexationLog(Guid.Parse(id), clause.Id) { PeriodFrom = "2024-01", PeriodTo = "2025-01", OldIndexValue = 98m, NewIndexValue = 100m, RawDeltaPercent = 2.04m, AppliedDeltaPercent = 2.04m, OldRecurringTotal = 100m, NewRecurringTotal = 102.04m, AppliedAt = new DateTime(2025, 1, 5, 0, 0, 0, DateTimeKind.Utc) };
            var newer = new ContractIndexationLog(Guid.Parse(id), clause.Id) { PeriodFrom = "2025-01", PeriodTo = "2026-01", OldIndexValue = 100m, NewIndexValue = 103m, RawDeltaPercent = 3m, AppliedDeltaPercent = 3m, OldRecurringTotal = 102.04m, NewRecurringTotal = 105.1m, AppliedAt = new DateTime(2026, 1, 5, 0, 0, 0, DateTimeKind.Utc) };
            older.AssignTenant(world.Tenant);
            newer.AssignTenant(world.Tenant);
            ctx.AddRange(older, newer);
            _ = await ctx.SaveChangesAsync();
            return 0;
        });

        using var shown = await client.GetAtAsync($"{Root}/{id}");
        var data = await DataAsync(shown);
        using var missing = await client.GetAtAsync($"{Root}/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Equal(["2025-01", "2026-01"], data.GetProperty("indexation_logs").EnumerateArray().Select(l => l.GetProperty("period_to").GetString()!).Reverse());
        Assert.Equal("103.0000", data.GetProperty("indexation_logs")[0].GetProperty("new_index_value").GetString());
        Assert.Equal("istat_foi", data.GetProperty("indexation_clause").GetProperty("index_type").GetString());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Index_PagesFiltersAndSortsTheContracts()
    {
        var world = await factory.SeedInvoicingWorldAsync("RcGrid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var customer = await CustomerAsync(client, "Zeta");
        var other = await CustomerAsync(client, "Omega");
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        _ = await CreateAsync(client, customer, "Alpha", body =>
        {
            body["status"] = "active";
            body["next_billing_date"] = "2000-01-01";
            body["end_date"] = today.AddDays(10).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        });
        _ = await CreateAsync(client, other, "Beta", body => body["contract_type"] = "rental");
        _ = await CreateAsync(client, other, "Gamma");

        using var page = await client.GetAtAsync(Root + "?per_page=2&page=2&sort_by=title&sort_dir=asc");
        using var status = await client.GetAtAsync(Root + "?status=active");
        using var type = await client.GetAtAsync(Root + "?contract_type=rental");
        using var byCustomer = await client.GetAtAsync(Root + $"?customer_id={other}");
        using var due = await client.GetAtAsync(Root + "?due_before=2000-12-31");
        using var renewing = await client.GetAtAsync(Root + "?renewing_within_days=30");
        using var search = await client.GetAtAsync(Root + "?search=ZETA");
        using var titleSearch = await client.GetAtAsync(Root + "?search=gamm");
        using var like = await client.GetAtAsync(Root + "?filter_like[title]=bet");
        using var values = await client.GetAtAsync(Root + "?grid_values=contract_type");
        using var bad = await client.GetAtAsync(Root + "?customer_id=x&due_before=soon&renewing_within_days=many");

        Assert.Equal(["Gamma"], (await page.ReadJsonAsync()).Strings("title"));
        Assert.Equal(3, (await page.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(["Alpha"], (await status.ReadJsonAsync()).Strings("title"));
        Assert.Equal(["Beta"], (await type.ReadJsonAsync()).Strings("title"));
        Assert.Equal(2, (await DataAsync(byCustomer)).GetArrayLength());
        Assert.Equal(["Alpha"], (await due.ReadJsonAsync()).Strings("title"));
        Assert.Equal(["Alpha"], (await renewing.ReadJsonAsync()).Strings("title"));
        Assert.Equal(["Alpha"], (await search.ReadJsonAsync()).Strings("title"));
        Assert.Equal(["Gamma"], (await titleSearch.ReadJsonAsync()).Strings("title"));
        Assert.Equal(["Beta"], (await like.ReadJsonAsync()).Strings("title"));
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, bad.StatusCode);
        var errors = await bad.ReadJsonAsync();
        Assert.True(errors.HasError("customer_id") && errors.HasError("due_before") && errors.HasError("renewing_within_days"));
    }

    [Fact]
    public async Task Index_WithNoContracts_IsEmpty()
    {
        var world = await factory.SeedInvoicingWorldAsync("RcEmpty");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var list = await client.GetAtAsync(Root);

        Assert.Equal(HttpStatusCode.OK, list.StatusCode);
        Assert.Equal(0, (await DataAsync(list)).GetArrayLength());
    }

    [Fact]
    public async Task Destroy_DeletesTheContractSoftly()
    {
        var world = await factory.SeedInvoicingWorldAsync("RcDelete");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var customer = await CustomerAsync(client);
        var id = await CreateAsync(client, customer);

        using var deleted = await client.DeleteAtAsync($"{Root}/{id}");
        using var gone = await client.GetAtAsync($"{Root}/{id}");
        using var again = await client.DeleteAtAsync($"{Root}/{id}");
        var row = await factory.InGlobalScopeAsync(ctx => ctx.Set<RecurringContract>().IgnoreQueryFilters().AsNoTracking().SingleAsync(c => c.Id == Guid.Parse(id)));

        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.NotNull(row.DeletedAt);
    }

    [Fact]
    public async Task Metrics_CountsTheContractsAndSumsTheRevenue()
    {
        var world = await factory.SeedInvoicingWorldAsync("RcMetrics");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var customer = await CustomerAsync(client);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        _ = await CreateAsync(client, customer, "Monthly CHF", body =>
        {
            body["status"] = "active";
            body["next_billing_date"] = "2000-01-01";
            body["end_date"] = today.AddDays(5).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
            body["lines"] = new[] { Line("A", 1m, 100m, 0m) };
        });
        _ = await CreateAsync(client, customer, "Quarterly EUR", body =>
        {
            body["status"] = "active";
            body["billing_frequency"] = "quarterly";
            body["currency"] = "EUR";
            body["next_billing_date"] = "2999-01-01";
            body["lines"] = new[] { Line("B", 1m, 300m, 0m) };
        });
        _ = await CreateAsync(client, customer, "Custom EUR", body =>
        {
            body["status"] = "active";
            body["billing_frequency"] = "custom_days";
            body["custom_interval_days"] = 15;
            body["currency"] = "EUR";
            body["next_billing_date"] = "2999-01-01";
            body["lines"] = new[] { Line("C", 1m, 10m, 0m) };
        });
        _ = await CreateAsync(client, customer, "Draft", null);
        _ = await CreateAsync(client, customer, "Suspended", body => body["status"] = "suspended");

        using var response = await client.GetAtAsync(Root + "/metrics");
        var data = await DataAsync(response);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(3, data.GetProperty("active_count").GetInt32());
        Assert.Equal(1, data.GetProperty("draft_count").GetInt32());
        Assert.Equal(1, data.GetProperty("suspended_count").GetInt32());
        Assert.Equal(1, data.GetProperty("due_for_billing_count").GetInt32());
        Assert.Equal(1, data.GetProperty("expiring_in_30_days_count").GetInt32());
        Assert.Equal("100.0000", data.GetProperty("mrr").GetProperty("CHF").GetString());
        Assert.Equal("119.9999", data.GetProperty("mrr").GetProperty("EUR").GetString());
        Assert.Equal("1200.0000", data.GetProperty("arr").GetProperty("CHF").GetString());
        Assert.Equal("1439.9988", data.GetProperty("arr").GetProperty("EUR").GetString());
    }

    [Fact]
    public async Task Access_IsGuardedByModuleTenantAndAuthentication()
    {
        var world = await factory.SeedInvoicingWorldAsync("RcAccess");
        var other = await factory.SeedInvoicingWorldAsync("RcAccessOther");
        var (_, blockedEmail) = await factory.AddMemberAsync(world.Tenant, "RcBlocked", TenantRoles.Member, "deny:invoicing");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var blocked = await factory.CreateBearerClientAsync(blockedEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var customer = await CustomerAsync(owner);
        var id = await CreateAsync(owner, customer);

        var forbidden = new[]
        {
            await reader.PostAsJsonAsync(Root, Body(customer)),
            await reader.PutAsJsonAsync($"{Root}/{id}", new { title = "Nope" }),
            await reader.DeleteAtAsync($"{Root}/{id}"),
            await blocked.GetAtAsync(Root),
            await blocked.GetAtAsync(Root + "/metrics"),
            await blocked.GetAtAsync($"{Root}/{id}"),
        };
        var hidden = new[]
        {
            await stranger.GetAtAsync($"{Root}/{id}"),
            await stranger.PutAsJsonAsync($"{Root}/{id}", new { title = "Hijack" }),
            await stranger.DeleteAtAsync($"{Root}/{id}"),
        };
        using var list = await stranger.GetAtAsync(Root);
        using var strangerMetrics = await stranger.GetAtAsync(Root + "/metrics");
        using var readerList = await reader.GetAtAsync(Root);
        using var unauthenticated = await anonymous.GetAtAsync(Root);

        Assert.All(forbidden, r => Assert.Equal(HttpStatusCode.Forbidden, r.StatusCode));
        Assert.All(hidden, r => Assert.Equal(HttpStatusCode.NotFound, r.StatusCode));
        Assert.Equal(0, (await DataAsync(list)).GetArrayLength());
        Assert.Equal(0, (await DataAsync(strangerMetrics)).GetProperty("active_count").GetInt32());
        Assert.Equal(HttpStatusCode.OK, readerList.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        foreach (var response in forbidden.Concat(hidden))
        {
            response.Dispose();
        }
    }

    [Fact]
    public async Task Create_RefusesACustomerOfAnotherTenant()
    {
        var world = await factory.SeedInvoicingWorldAsync("RcForeignCustomer");
        var other = await factory.SeedInvoicingWorldAsync("RcForeignCustomerOther");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var foreign = await CustomerAsync(stranger);

        using var response = await owner.PostAsJsonAsync(Root, Body(foreign));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.True((await response.ReadJsonAsync()).HasError("customer_id"));
    }

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response) => (await response.ReadJsonAsync()).GetProperty("data");

    private static async Task<string> CustomerAsync(HttpClient client, string name = "Acme")
    {
        var contact = await client.CreateAsync(Contacts, new { type = "customer", company_name = name + " " + Guid.NewGuid().ToString("N")[..6], country = "CH" });
        return contact.Id();
    }

    private static object Line(string description = "Support", decimal quantity = 2m, decimal price = 100m, decimal tax = 7.7m) =>
        new { description, quantity, unit_price = price, tax_rate = tax };

    private static Dictionary<string, object?> Body(string customer, string? title = null, string? number = null) => new()
    {
        ["customer_id"] = customer,
        ["title"] = title ?? ("Maintenance " + Guid.NewGuid().ToString("N")[..6]),
        ["contract_type"] = "maintenance",
        ["start_date"] = "2026-01-01",
        ["billing_frequency"] = "monthly",
        ["billing_timing"] = "in_advance",
        ["currency"] = "CHF",
        ["contract_number"] = number,
        ["lines"] = new[] { Line() },
    };

    private static async Task<string> CreateAsync(HttpClient client, string customer, string? title = null, Action<Dictionary<string, object?>>? tweak = null)
    {
        var body = Body(customer, title);
        tweak?.Invoke(body);
        using var response = await client.PostAsJsonAsync(Root, body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await DataAsync(response)).Id();
    }
}
