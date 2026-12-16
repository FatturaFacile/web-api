// <copyright file="CreditExposureTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The credit exposure, the ageing, the credit dashboard and the worklist of the collectors.</summary>
/// <param name="factory">The API host.</param>
public sealed class CreditExposureTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/credit-management";

    private static DateOnly Today => DateOnly.FromDateTime(DateTime.UtcNow);

    [Fact]
    public async Task Exposure_SetsTheOpenReceivablesAgainstTheLimit()
    {
        var world = await factory.SeedPurchasesWorldAsync("CmExposure");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var scored = await SeedWorldAsync(world.Tenant, client);

        using var all = await reader.GetAtAsync($"{Root}/exposures");
        using var over = await client.GetAtAsync($"{Root}/exposures?over_limit_only=1");
        using var notOver = await client.GetAtAsync($"{Root}/exposures?over_limit_only=false");
        using var one = await client.GetAtAsync($"{Root}/customers/{scored.Limited}/exposure");
        using var free = await client.GetAtAsync($"{Root}/customers/{scored.Idle}/exposure");
        using var unknown = await client.GetAtAsync($"{Root}/customers/{Guid.NewGuid()}/exposure");

        Assert.Equal(HttpStatusCode.OK, all.StatusCode);
        var rows = (await all.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal(["Cliente Fido", "Cliente Scaduto"], rows.Select(r => Text(r, "customer_name")));
        var limited = rows[0];
        Assert.Equal((1500m, 1500m, 1000m, 1m, 1200m), (Number(limited, "exposure"), Number(limited, "open_invoices"), Number(limited, "overdue_amount"), Number(limited, "overdue_invoices_count"), Number(limited, "credit_limit")));
        Assert.InRange(limited.GetProperty("max_days_overdue").GetInt32(), 39, 41);
        Assert.Equal((-300m, 125m, true, 0m, 1500m), (Number(limited, "available_credit"), Number(limited, "utilisation_percent"), limited.GetProperty("is_over_limit").GetBoolean(), Number(limited, "insured_limit"), Number(limited, "uninsured_exposure")));
        Assert.Equal(("C", 68m, "EUR"), (Text(limited, "rating"), Number(limited, "score"), Text(limited, "currency")));
        var unlimited = rows[1];
        Assert.Equal((600m, 0m), (Number(unlimited, "exposure"), Number(unlimited, "credit_limit")));
        Assert.Equal(JsonValueKind.Null, unlimited.GetProperty("available_credit").ValueKind);
        Assert.Equal(JsonValueKind.Null, unlimited.GetProperty("utilisation_percent").ValueKind);
        Assert.Equal(JsonValueKind.Null, unlimited.GetProperty("rating").ValueKind);
        Assert.False(unlimited.GetProperty("is_over_limit").GetBoolean());
        Assert.Equal(["Cliente Fido"], (await over.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(r => Text(r, "customer_name")));
        Assert.Equal(2, (await notOver.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        var detail = (await one.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((scored.Limited.ToString(), 1500m, "Cliente Fido"), (Text(detail, "customer_id"), Number(detail, "exposure"), Text(detail, "customer_name")));
        var quiet = (await free.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((0m, 0m, 0m), (Number(quiet, "exposure"), Number(quiet, "overdue_amount"), Number(quiet, "uninsured_exposure")));
        Assert.Equal(JsonValueKind.Null, quiet.GetProperty("available_credit").ValueKind);
        Assert.Equal("credit_management_customer_not_found", (await unknown.ReadJsonAsync()).RuleCode());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Aging_SplitsTheOpenReceivablesByDaysPastDue()
    {
        var world = await factory.SeedPurchasesWorldAsync("CmAging");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var scored = await SeedWorldAsync(world.Tenant, client);

        using var all = await client.GetAtAsync($"{Root}/aging");
        using var oneCustomer = await client.GetAtAsync($"{Root}/aging?customer_id={scored.Overdue}");
        using var bad = await client.GetAtAsync($"{Root}/aging?customer_id=nope");

        var aging = (await all.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(Today.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture), Text(aging, "as_of"));
        Assert.Equal(2100m, Number(aging, "total"));
        var buckets = aging.GetProperty("buckets").EnumerateArray().ToList();
        Assert.Equal(["current", "d1_30", "d31_60", "d61_90", "d90_plus"], buckets.Select(b => Text(b, "key")));
        Assert.Equal([500m, 200m, 1000m, 100m, 300m], buckets.Select(b => Number(b, "amount")));
        Assert.Equal([1, 1, 1, 1, 1], buckets.Select(b => b.GetProperty("invoices_count").GetInt32()));
        var customers = aging.GetProperty("customers").EnumerateArray().ToList();
        Assert.Equal(["Cliente Fido", "Cliente Scaduto"], customers.Select(c => Text(c, "customer_name")));
        Assert.Equal((500m, 1000m, 1500m), (Number(customers[0].GetProperty("buckets"), "current"), Number(customers[0].GetProperty("buckets"), "d31_60"), Number(customers[0], "total")));
        Assert.Equal((300m, 600m), (Number(customers[1].GetProperty("buckets"), "d90_plus"), Number(customers[1], "total")));
        var filtered = (await oneCustomer.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(600m, Number(filtered, "total"));
        Assert.Single(filtered.GetProperty("customers").EnumerateArray());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, bad.StatusCode);
        (await bad.ReadJsonAsync()).AssertErrors("customer_id");
    }

    [Fact]
    public async Task Dashboard_SummarisesTheReceivablesTheRatingsAndTheRequests()
    {
        var world = await factory.SeedPurchasesWorldAsync("CmDashboard");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var scored = await SeedWorldAsync(world.Tenant, client);
        using var asked = await client.PostAsJsonAsync($"{Root}/limit-requests", new { customer_id = scored.Overdue, requested_limit = 800m });

        using var response = await reader.GetAtAsync($"{Root}/dashboard");

        Assert.Equal(HttpStatusCode.Created, asked.StatusCode);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((2100m, 1600m, 76.19m, 1700m, 111.18m), (Number(data, "receivables_total"), Number(data, "overdue_total"), Number(data, "overdue_percentage"), Number(data, "invoiced_last_90_days"), Number(data, "dso_days")));
        Assert.Equal([500m, 200m, 1000m, 100m, 300m], data.GetProperty("overdue_by_bucket").EnumerateArray().Select(b => Number(b, "amount")));
        Assert.Equal((1, 1), (data.GetProperty("customers_over_limit").GetInt32(), data.GetProperty("pending_limit_requests").GetInt32()));
        var ratings = data.GetProperty("rating_distribution").EnumerateArray().ToList();
        Assert.Equal(("C", 1), (Text(Assert.Single(ratings), "rating"), Assert.Single(ratings).GetProperty("count").GetInt32()));
        var top = data.GetProperty("top_overdue_customers").EnumerateArray().ToList();
        Assert.Equal(["Cliente Fido", "Cliente Scaduto"], top.Select(t => Text(t, "customer_name")));
        Assert.Equal([1000m, 600m], top.Select(t => Number(t, "overdue_amount")));
        Assert.InRange(top[1].GetProperty("max_days_overdue").GetInt32(), 99, 101);
        Assert.Equal(0, data.GetProperty("cases").GetProperty("open_count").GetInt32());
        Assert.Equal(7, data.GetProperty("cases").GetProperty("by_status").EnumerateObject().Count());
        Assert.Equal((0, 0, 0, 0), (data.GetProperty("promises").GetProperty("pending_count").GetInt32(), data.GetProperty("disputes").GetProperty("open_count").GetInt32(), data.GetProperty("insurance").GetProperty("active_policies").GetInt32(), data.GetProperty("insurance").GetProperty("expiring_within_30_days").GetInt32()));
    }

    [Fact]
    public async Task Dashboard_OfACompanyWithoutReceivables_IsEmpty()
    {
        var world = await factory.SeedPurchasesWorldAsync("CmDashboardEmpty");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.GetAtAsync($"{Root}/dashboard");
        using var exposures = await client.GetAtAsync($"{Root}/exposures");
        using var aging = await client.GetAtAsync($"{Root}/aging");

        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((0m, 0m, 0m, 0m), (Number(data, "receivables_total"), Number(data, "overdue_total"), Number(data, "overdue_percentage"), Number(data, "invoiced_last_90_days")));
        Assert.Equal(JsonValueKind.Null, data.GetProperty("dso_days").ValueKind);
        Assert.Empty(data.GetProperty("rating_distribution").EnumerateArray());
        Assert.Empty(data.GetProperty("top_overdue_customers").EnumerateArray());
        Assert.Empty((await exposures.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(0m, Number((await aging.ReadJsonAsync()).GetProperty("data"), "total"));
    }

    [Fact]
    public async Task Worklist_IsEmptyUntilTheCasesArePorted_AndChecksItsFilters()
    {
        var world = await factory.SeedPurchasesWorldAsync("CmWorklist");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var collector = Guid.NewGuid();

        using var all = await reader.GetAtAsync($"{Root}/worklist");
        using var mine = await client.GetAtAsync($"{Root}/worklist?mine=true&due_only=1");
        using var byCollector = await client.GetAtAsync($"{Root}/worklist?collector_id={collector}");
        using var bad = await client.GetAtAsync($"{Root}/worklist?collector_id=nope");

        Assert.Equal(HttpStatusCode.OK, all.StatusCode);
        Assert.Empty((await all.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Empty((await mine.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Empty((await byCollector.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, bad.StatusCode);
        (await bad.ReadJsonAsync()).AssertErrors("collector_id");
    }

    private static string Text(JsonElement row, string name) => row.GetProperty(name).GetString()!;

    private static decimal Number(JsonElement row, string name) => row.GetProperty(name).AsDecimal();

    private async Task<SeededCustomers> SeedWorldAsync(Guid tenant, HttpClient client)
    {
        var limited = await factory.AddContactAsync(tenant, "Cliente Fido", country: "IT");
        var overdue = await factory.AddContactAsync(tenant, "Cliente Scaduto", country: "IT");
        var idle = await factory.AddContactAsync(tenant, "Cliente Fermo", country: "IT");
        _ = await factory.AddCustomerInvoiceAsync(tenant, limited, "INV-EX-A1", Today.AddDays(-70), Today.AddDays(-40), 1000m);
        _ = await factory.AddCustomerInvoiceAsync(tenant, limited, "INV-EX-A2", Today.AddDays(-20), Today.AddDays(10), 500m);
        _ = await factory.AddCustomerInvoiceAsync(tenant, overdue, "INV-EX-B1", Today.AddDays(-130), Today.AddDays(-100), 300m);
        _ = await factory.AddCustomerInvoiceAsync(tenant, overdue, "INV-EX-B2", Today.AddDays(-45), Today.AddDays(-15), 200m);
        _ = await factory.AddCustomerInvoiceAsync(tenant, overdue, "INV-EX-B3", Today.AddDays(-105), Today.AddDays(-75), 100m);
        _ = await factory.SeedLimitAsync(tenant, limited, granted: 1200m);
        using var a = await client.PostAsJsonAsync($"{Root}/scorecard/factors", new { code = "a", name = "Factor A", source = "manual", weight = 60m, sort_order = 1 });
        using var b = await client.PostAsJsonAsync($"{Root}/scorecard/factors", new { code = "b", name = "Factor B", source = "manual", weight = 40m, sort_order = 2 });
        using var top = await client.PostAsJsonAsync($"{Root}/scorecard/bands", new { code = "A", name = "Top", min_score = 80m, max_score = 100m, risk_level = "low", limit_multiplier = 1.5m, limit_ceiling = 50_000m });
        using var fair = await client.PostAsJsonAsync($"{Root}/scorecard/bands", new { code = "C", name = "Fair", min_score = 0m, max_score = 79.99m, risk_level = "medium", limit_multiplier = 0.6m, limit_ceiling = 30_000m });
        using var score = await client.PostAsJsonAsync($"{Root}/scores", new { customer_id = limited, manual_inputs = new { a = 80m, b = 50m } });
        Assert.All([a, b, top, fair, score], r => Assert.Equal(HttpStatusCode.Created, r.StatusCode));
        return new SeededCustomers(limited, overdue, idle);
    }

    private sealed record SeededCustomers(Guid Limited, Guid Overdue, Guid Idle);
}
