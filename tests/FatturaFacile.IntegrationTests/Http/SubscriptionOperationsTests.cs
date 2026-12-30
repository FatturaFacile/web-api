// <copyright file="SubscriptionOperationsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The operations of the subscriptions: the usage events, the billing runs, the dunning run, the indexation processing, the metrics, the
/// forecast, the revenue recognition and the public portal.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class SubscriptionOperationsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Base = "/api/v1/subscriptions";

    private const string Contracts = "/api/v1/sub/contracts";

    private const string Plans = "/api/v1/subscriptions/plans";

    private const string Indices = "/api/v1/subscriptions/indexation/indices";

    private const string Portal = "/api/v1/portal/subscriptions";

    private static DateOnly Today => DateOnly.FromDateTime(DateTime.UtcNow);

    [Fact]
    public async Task Usage_RecordsAnEventOnce_ListsIt_AndRefusesInvalidInput()
    {
        var world = await factory.SeedInvoicingWorldAsync("SbUsage");
        var customer = await factory.AddContactAsync(world.Tenant, "Usage SA");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var plan = await CreatePlanAsync(client, "USG", "Usage plan", 10m, withFeature: true);
        var (id, meter, flat) = await CreateMeteredSubscriptionAsync(client, customer, plan);
        var payload = new { subscription_item_id = meter, metric_code = "api_calls", quantity = 150, idempotency_key = "evt-1" };

        using var recorded = await client.PostAsJsonAsync($"{Base}/usage", payload);
        using var replayed = await client.PostAsJsonAsync($"{Base}/usage", payload);
        using var list = await client.GetAtAsync($"{Base}/usage");
        using var notMetered = await client.PostAsJsonAsync($"{Base}/usage", new { subscription_item_id = flat, metric_code = "api_calls", quantity = 1 });
        using var unknownItem = await client.PostAsJsonAsync($"{Base}/usage", new { subscription_item_id = Guid.NewGuid(), metric_code = "api_calls", quantity = 1 });
        using var missing = await client.PostAsJsonAsync($"{Base}/usage", new { });
        using var future = await client.PostAsJsonAsync($"{Base}/usage", new { subscription_item_id = meter, metric_code = "api_calls", quantity = 1, event_timestamp = DateTime.UtcNow.AddDays(3) });
        using var cancel = await client.PostAsJsonAsync($"{Contracts}/{id}/cancel", new { reason = "Closing", reason_code = "business_closed" });
        using var closed = await client.PostAsJsonAsync($"{Base}/usage", new { subscription_item_id = meter, metric_code = "api_calls", quantity = 1 });

        Assert.Equal(HttpStatusCode.Created, recorded.StatusCode);
        var event1 = await recorded.ReportDataAsync();
        Assert.Equal(("api_calls", 150m, false, "evt-1"), (event1.GetProperty("metric_code").GetString(), event1.GetProperty("quantity").GetDecimal(), event1.GetProperty("is_processed").GetBoolean(), event1.GetProperty("idempotency_key").GetString()));
        Assert.Equal(event1.GetProperty("id").GetGuid(), (await replayed.ReportDataAsync()).GetProperty("id").GetGuid());
        Assert.Single((await list.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notMetered.StatusCode);
        (await unknownItem.ReadJsonAsync()).AssertErrors("subscription_item_id");
        (await missing.ReadJsonAsync()).AssertErrors("subscription_item_id", "metric_code", "quantity");
        (await future.ReadJsonAsync()).AssertErrors("event_timestamp");
        Assert.Equal(HttpStatusCode.OK, cancel.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, closed.StatusCode);
    }

    [Fact]
    public async Task BillingRun_BillsTheDueSubscriptions_AndIsListedAndShown()
    {
        var world = await factory.SeedInvoicingWorldAsync("SbRun");
        var customer = await factory.AddContactAsync(world.Tenant, "Run SA");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var plan = await CreatePlanAsync(client, "RUN", "Run plan", 50m);
        var due = await CreateSubscriptionAsync(client, customer, plan, Today.AddDays(-4));
        _ = await CreateSubscriptionAsync(client, customer, plan, Today.AddDays(40));

        using var executed = await client.PostAsJsonAsync($"{Base}/billing-runs", new { });
        using var repeated = await client.PostAsJsonAsync($"{Base}/billing-runs", new { run_date = Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), lookahead_days = 2 });
        using var list = await client.GetAtAsync($"{Base}/billing-runs");
        using var periods = await client.GetAtAsync($"{Contracts}/{due}/invoices");

        Assert.Equal(HttpStatusCode.OK, executed.StatusCode);
        var run = await executed.ReportDataAsync();
        // The run totals the issued documents, VAT included: 50 plus the Swiss 8.1%
        Assert.Equal(("completed", 1, 1, 0, 54.05m), (run.GetProperty("status").GetString(), run.GetProperty("total_subscriptions_evaluated").GetInt32(), run.GetProperty("successful_invoices_count").GetInt32(), run.GetProperty("failed_invoices_count").GetInt32(), run.GetProperty("total_invoiced_amount").GetDecimal()));
        Assert.StartsWith("RUN-", run.GetProperty("run_number").GetString(), StringComparison.Ordinal);
        var second = await repeated.ReportDataAsync();
        Assert.Equal(0, second.GetProperty("successful_invoices_count").GetInt32());
        Assert.Equal(2, (await list.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        using var shown = await client.GetAtAsync($"{Base}/billing-runs/{run.GetProperty("id").GetGuid()}");
        using var unknown = await client.GetAtAsync($"{Base}/billing-runs/{Guid.NewGuid()}");
        Assert.Equal(run.GetProperty("run_number").GetString(), (await shown.ReportDataAsync()).GetProperty("run_number").GetString());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Single((await periods.ReadJsonAsync()).GetProperty("data").EnumerateArray());
    }

    [Fact]
    public async Task BillingRun_CanTargetOneSubscription_AndRefusesInvalidInput()
    {
        var world = await factory.SeedInvoicingWorldAsync("SbRunOne");
        var customer = await factory.AddContactAsync(world.Tenant, "RunOne SA");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var plan = await CreatePlanAsync(client, "ONE", "One plan", 20m);
        var first = await CreateSubscriptionAsync(client, customer, plan, Today.AddDays(-2));
        _ = await CreateSubscriptionAsync(client, customer, plan, Today.AddDays(-2));

        using var targeted = await client.PostAsJsonAsync($"{Base}/billing-runs", new { subscription_id = first });
        using var future = await client.PostAsJsonAsync($"{Base}/billing-runs", new { run_date = Today.AddDays(5).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) });
        using var unknown = await client.PostAsJsonAsync($"{Base}/billing-runs", new { subscription_id = Guid.NewGuid() });
        using var typed = await client.PostAsJsonAsync($"{Base}/billing-runs", new { run_date = "soon", lookahead_days = "many" });

        Assert.Equal(1, (await targeted.ReportDataAsync()).GetProperty("successful_invoices_count").GetInt32());
        (await future.ReadJsonAsync()).AssertErrors("run_date");
        (await unknown.ReadJsonAsync()).AssertErrors("subscription_id");
        (await typed.ReadJsonAsync()).AssertErrors("run_date", "lookahead_days");
    }

    [Fact]
    public async Task DunningRun_HasNothingToDo_WhenNothingIsOverdue()
    {
        var world = await factory.SeedInvoicingWorldAsync("SbDunRun");
        var customer = await factory.AddContactAsync(world.Tenant, "Dun SA");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var plan = await CreatePlanAsync(client, "DUN", "Dun plan", 30m);
        var id = await CreateSubscriptionAsync(client, customer, plan, Today.AddDays(-3));
        using var billed = await client.PostAsJsonAsync($"{Contracts}/{id}/bill", new { });

        using var run = await client.PostAsJsonAsync($"{Base}/dunning/run", new { });

        Assert.Equal(HttpStatusCode.OK, billed.StatusCode);
        var data = await run.ReportDataAsync();
        Assert.Equal((0, 0, 0), (data.GetProperty("retries_announced").GetInt32(), data.GetProperty("escalations").GetInt32(), data.GetProperty("resolved").GetInt32()));
        Assert.Empty(data.GetProperty("errors").EnumerateArray());
    }

    [Fact]
    public async Task Indexation_ProcessesTheDueClauses_AndListsTheAdjustments()
    {
        var world = await factory.SeedInvoicingWorldAsync("SbIdxRun");
        var customer = await factory.AddContactAsync(world.Tenant, "IdxRun SA");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var plan = await CreatePlanAsync(client, "IDX", "Index plan", 100m);
        var id = await CreateSubscriptionAsync(client, customer, plan, Today.AddDays(-30));
        var latestText = new DateOnly(Today.Year, Today.Month, 1).AddMonths(-1).ToString("yyyy-MM", CultureInfo.InvariantCulture);
        using var empty = await client.PostAsJsonAsync($"{Base}/indexation/process", new { });
        using var none = await client.GetAtAsync($"{Base}/indexation/adjustments");
        using var baseIndex = await client.PostAsJsonAsync(Indices, new { index_type = "istat_foi", reference_month = "2026-01", index_value = 100 });
        using var newIndex = await client.PostAsJsonAsync(Indices, new { index_type = "istat_foi", reference_month = latestText, index_value = 103 });
        using var clause = await client.PutAsJsonAsync($"{Contracts}/{id}/indexation", new { indexation_type = "istat_foi", indexation_ratio_pct = 100, indexation_base_month = "2026-01", next_indexation_date = Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) });

        using var processed = await client.PostAsJsonAsync($"{Base}/indexation/process", new { as_of = Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) });
        using var list = await client.GetAtAsync($"{Base}/indexation/adjustments");
        using var typed = await client.PostAsJsonAsync($"{Base}/indexation/process", new { as_of = "soon" });

        var emptyData = await empty.ReportDataAsync();
        Assert.Equal(0, emptyData.GetProperty("applied").GetInt32());
        Assert.Empty((await none.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.OK, clause.StatusCode);
        var data = await processed.ReportDataAsync();
        Assert.Equal(1, data.GetProperty("applied").GetInt32() + data.GetProperty("skipped").GetArrayLength());
        Assert.Equal(data.GetProperty("applied").GetInt32(), (await list.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        (await typed.ReadJsonAsync()).AssertErrors("as_of");
    }

    [Fact]
    public async Task Metrics_AndForecast_ReportTheRecurringRevenue()
    {
        var world = await factory.SeedInvoicingWorldAsync("SbMetrics");
        var customer = await factory.AddContactAsync(world.Tenant, "Metrics SA");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var plan = await CreatePlanAsync(client, "MET", "Metrics plan", 100m);
        _ = await CreateSubscriptionAsync(client, customer, plan, Today.AddDays(-5));

        using var metrics = await client.GetAtAsync($"{Base}/metrics?window_days=60");
        using var defaults = await client.GetAtAsync($"{Base}/metrics");
        using var forecast = await client.GetAtAsync($"{Base}/forecast?months=3");
        using var forecastDefault = await client.GetAtAsync($"{Base}/forecast");
        using var badWindow = await client.GetAtAsync($"{Base}/metrics?window_days=0");
        using var badMonths = await client.GetAtAsync($"{Base}/forecast?months=1000");

        var data = await metrics.ReportDataAsync();
        Assert.Equal((100m, 1200m, 1, 1), (data.GetProperty("mrr").GetDecimal(), data.GetProperty("arr").GetDecimal(), data.GetProperty("active_subscriptions").GetInt32(), data.GetProperty("paying_customers").GetInt32()));
        Assert.Equal(100m, data.GetProperty("mrr_movements").GetProperty("new").GetDecimal());
        Assert.Equal(HttpStatusCode.OK, defaults.StatusCode);
        var projection = await forecast.ReportDataAsync();
        Assert.Equal((100m, 1200m, 3), (projection.GetProperty("current_mrr").GetDecimal(), projection.GetProperty("current_arr").GetDecimal(), projection.GetProperty("forecast_months").GetInt32()));
        Assert.Equal(3, projection.GetProperty("monthly_breakdown").EnumerateObject().Count());
        Assert.Equal(HttpStatusCode.OK, forecastDefault.StatusCode);
        (await badWindow.ReadJsonAsync()).AssertErrors("window_days");
        (await badMonths.ReadJsonAsync()).AssertErrors("months");
    }

    [Fact]
    public async Task Revenue_SchedulesTheInvoicedPeriod_AndRecognizesItOnce()
    {
        var world = await factory.SeedInvoicingWorldAsync("SbRevenue");
        var customer = await factory.AddContactAsync(world.Tenant, "Revenue SA");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var plan = await CreatePlanAsync(client, "REV", "Revenue plan", 100m, interval: "quarterly");

        // One period, begun long enough ago that its first month has ended whatever the day is
        var id = await CreateSubscriptionAsync(client, customer, plan, Today.AddMonths(-2));
        using var billed = await client.PostAsJsonAsync($"{Contracts}/{id}/bill", new { });

        using var list = await client.GetAtAsync($"{Base}/revenue-contracts");
        var contract = (await list.ReadJsonAsync()).GetProperty("data").EnumerateArray().Single();
        using var shown = await client.GetAtAsync($"{Base}/revenue-contracts/{contract.GetProperty("id").GetGuid()}");
        using var recognized = await client.PostAsJsonAsync($"{Base}/revenue-recognition/recognize", new { period_date = Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) });
        using var again = await client.PostAsJsonAsync($"{Base}/revenue-recognition/recognize", new { });
        using var unknown = await client.GetAtAsync($"{Base}/revenue-contracts/{Guid.NewGuid()}");
        using var future = await client.PostAsJsonAsync($"{Base}/revenue-recognition/recognize", new { period_date = Today.AddDays(9).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) });

        Assert.Equal(HttpStatusCode.OK, billed.StatusCode);
        Assert.Equal((100m, "active"), (contract.GetProperty("total_transaction_price").GetDecimal(), contract.GetProperty("status").GetString()));
        var detail = await shown.ReportDataAsync();
        var obligation = detail.GetProperty("performance_obligations").EnumerateArray().Single();
        Assert.Equal(100m, obligation.GetProperty("allocated_transaction_price").GetDecimal());
        Assert.Equal(100m, obligation.GetProperty("schedules").EnumerateArray().Sum(s => s.GetProperty("scheduled_amount").GetDecimal()));
        var result = await recognized.ReportDataAsync();
        Assert.True(result.GetProperty("entries_count").GetInt32() >= 1);
        Assert.Empty(result.GetProperty("errors").EnumerateArray());
        Assert.Equal(0, (await again.ReportDataAsync()).GetProperty("entries_count").GetInt32());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        (await future.ReadJsonAsync()).AssertErrors("period_date");
    }

    [Fact]
    public async Task Portal_ListsTheSubscriptionsOfTheContact_ForAValidLink()
    {
        var world = await factory.SeedInvoicingWorldAsync("SbPortal");
        var customer = await factory.AddContactAsync(world.Tenant, "Portal SA");
        var other = await factory.AddContactAsync(world.Tenant, "Other SA");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var plan = await CreatePlanAsync(client, "PRT", "Portal plan", 25m);
        var id = await CreateSubscriptionAsync(client, customer, plan, Today.AddDays(-3));
        _ = await CreateSubscriptionAsync(client, other, plan, Today.AddDays(-3));
        using var billed = await client.PostAsJsonAsync($"{Contracts}/{id}/bill", new { });
        await AddLinkAsync(world.Tenant, customer, "portal-valid", PortalAccessToken.DashboardType, DateTime.UtcNow.AddDays(1));
        await AddLinkAsync(world.Tenant, customer, "portal-expired", PortalAccessToken.DashboardType, DateTime.UtcNow.AddDays(-1));
        await AddLinkAsync(world.Tenant, customer, "portal-scoped", PortalAccessToken.DashboardType, DateTime.UtcNow.AddDays(1), scopedTo: Guid.NewGuid());
        await AddLinkAsync(world.Tenant, customer, "portal-supplier", "supplier_portal", DateTime.UtcNow.AddDays(1));
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var valid = await anonymous.GetAtAsync($"{Portal}/portal-valid");
        using var expired = await anonymous.GetAtAsync($"{Portal}/portal-expired");
        using var scoped = await anonymous.GetAtAsync($"{Portal}/portal-scoped");
        using var supplier = await anonymous.GetAtAsync($"{Portal}/portal-supplier");
        using var unknown = await anonymous.GetAtAsync($"{Portal}/portal-unknown");

        Assert.Equal(HttpStatusCode.OK, billed.StatusCode);
        var rows = (await valid.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToArray();
        var row = Assert.Single(rows);
        Assert.Equal(("active", 1), (row.GetProperty("status").GetString(), row.GetProperty("invoices").GetArrayLength()));
        Assert.Equal(HttpStatusCode.NotFound, expired.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, scoped.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, supplier.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task TheOperationRoutes_NeedAccessToTheSubscriptionsModule_AndIsolateCompanies()
    {
        var world = await factory.SeedInvoicingWorldAsync("SbOpsAccess");
        var other = await factory.SeedInvoicingWorldAsync("SbOpsOther");
        var customer = await factory.AddContactAsync(world.Tenant, "OpsAccess SA");
        var (_, deniedEmail) = await factory.AddMemberAsync(world.Tenant, "SbOpsDenied", TenantRoles.Member, "deny:subscriptions");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var plan = await CreatePlanAsync(client, "OPS", "Ops plan", 10m);
        var id = await CreateSubscriptionAsync(client, customer, plan, Today.AddDays(-3));
        using var run = await client.PostAsJsonAsync($"{Base}/billing-runs", new { });
        var runId = (await run.ReportDataAsync()).GetProperty("id").GetGuid();

        foreach (var route in new[] { "usage", "billing-runs", "dunning/run", "indexation/process", "revenue-recognition/recognize" })
        {
            using var readerPost = await reader.PostAsJsonAsync($"{Base}/{route}", new { });
            Assert.Equal(HttpStatusCode.Forbidden, readerPost.StatusCode);
        }

        foreach (var route in new[] { "usage", "billing-runs", "indexation/adjustments", "metrics", "forecast", "revenue-contracts" })
        {
            using var deniedGet = await denied.GetAtAsync($"{Base}/{route}");
            using var anonymousGet = await anonymous.GetAtAsync($"{Base}/{route}");
            Assert.Equal(HttpStatusCode.Forbidden, deniedGet.StatusCode);
            Assert.Equal(HttpStatusCode.Unauthorized, anonymousGet.StatusCode);
        }

        using var foreignRun = await foreign.GetAtAsync($"{Base}/billing-runs/{runId}");
        using var foreignList = await foreign.GetAtAsync($"{Base}/billing-runs");
        using var foreignMetrics = await foreign.GetAtAsync($"{Base}/metrics");
        Assert.Equal(HttpStatusCode.NotFound, foreignRun.StatusCode);
        Assert.Empty((await foreignList.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(0m, (await foreignMetrics.ReportDataAsync()).GetProperty("mrr").GetDecimal());
        Assert.NotEqual(Guid.Empty, id);
    }

    private static async Task<Guid> CreatePlanAsync(HttpClient client, string code, string name, decimal basePrice, bool withFeature = false, string interval = "monthly")
    {
        object[] features = withFeature ? [new { feature_code = "api_calls", name = "API calls", metric_type = "metered_quota", included_quantity = 100, overage_unit_price = 0.5 }] : [];
        using var response = await client.PostAsJsonAsync(Plans, new { plan_code = code, name, billing_interval = interval, pricing_model = "flat_fee", base_price = basePrice, setup_fee = 0, features });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReportDataAsync()).GetProperty("id").GetGuid();
    }

    private static async Task<Guid> CreateSubscriptionAsync(HttpClient client, Guid customer, Guid plan, DateOnly start)
    {
        using var response = await client.PostAsJsonAsync(Contracts, new { customer_id = customer, plan_id = plan, start_date = start.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), trial_days = 0 });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReportDataAsync()).GetProperty("id").GetGuid();
    }

    private static async Task<(Guid Id, Guid Meter, Guid Flat)> CreateMeteredSubscriptionAsync(HttpClient client, Guid customer, Guid plan)
    {
        var items = new object[]
        {
            new { item_type = "usage_meter", description = "API calls", quantity = 1, unit_price = 0.5, tax_rate = 0 },
            new { item_type = "charge", description = "Onboarding", quantity = 1, unit_price = 5, tax_rate = 0 },
        };
        using var response = await client.PostAsJsonAsync(Contracts, new { customer_id = customer, plan_id = plan, start_date = Today.AddDays(-40).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), trial_days = 0, items });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var data = await response.ReportDataAsync();
        var lines = data.GetProperty("items").EnumerateArray().ToArray();
        var meter = lines.Single(i => string.Equals(i.GetProperty("item_type").GetString(), "usage_meter", StringComparison.Ordinal));
        var flat = lines.Single(i => string.Equals(i.GetProperty("item_type").GetString(), "charge", StringComparison.Ordinal));
        return (data.GetProperty("id").GetGuid(), meter.GetProperty("id").GetGuid(), flat.GetProperty("id").GetGuid());
    }

    private async Task AddLinkAsync(Guid tenant, Guid contact, string token, string type, DateTime expiresAt, Guid? scopedTo = null)
    {
        var hash = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            var link = new PortalAccessToken(contact, hash, type, expiresAt, isSingleUse: false);
            link.AssignTenant(tenant);
            if (scopedTo is { } record)
            {
                link.LimitTo("sales_quote", record);
            }

            ctx.Set<PortalAccessToken>().Add(link);
            return await ctx.SaveChangesAsync();
        });
    }
}
