// <copyright file="SubscriptionPlansTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The plans of subscription billing: the creation with tiers and features, the validation, the list, one plan, the partial change,
/// the access and the isolation between companies.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class SubscriptionPlansTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Plans = "/api/v1/subscriptions/plans";

    [Fact]
    public async Task Store_CreatesAFlatPlan_WithItsDefaults()
    {
        var world = await factory.SeedInvoicingWorldAsync("PlFlat");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.PostAsJsonAsync(Plans, new { plan_code = "BASIC", name = "Basic", billing_interval = "monthly", base_price = 9.5, currency = "chf", tax_rate = 8.1, description = "Entry plan", translations = new { it = "Base" }, metadata = new { source = "test" } });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var data = await response.ReportDataAsync();
        Assert.Equal(("BASIC", "Basic", "monthly", 1, "anniversary", "flat_fee", "CHF", true), (data.GetProperty("plan_code").GetString(), data.GetProperty("name").GetString(), data.GetProperty("billing_interval").GetString(), data.GetProperty("interval_count").GetInt32(), data.GetProperty("billing_alignment").GetString(), data.GetProperty("pricing_model").GetString(), data.GetProperty("currency").GetString(), data.GetProperty("is_active").GetBoolean()));
        Assert.Equal((9.5m, 0m, 8.1m, 0, 0m), (data.GetProperty("base_price").GetDecimal(), data.GetProperty("setup_fee").GetDecimal(), data.GetProperty("tax_rate").GetDecimal(), data.GetProperty("trial_period_days").GetInt32(), data.GetProperty("renewal_price_increase_percent").GetDecimal()));
        Assert.Empty(data.GetProperty("tiers").EnumerateArray());
        Assert.Empty(data.GetProperty("features").EnumerateArray());
        Assert.Equal(world.Tenant.ToString(), data.GetProperty("tenant_id").GetString());
    }

    [Fact]
    public async Task Store_SortsAndNumbersTheTiers_KeepsTheFeatures_AndStoresPerSeatAsPerUnit()
    {
        var world = await factory.SeedInvoicingWorldAsync("PlTiers");
        var revenue = await SeedAccountAsync(world.Tenant, "8000");
        var deferred = await SeedAccountAsync(world.Tenant, "2300");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var tiered = await client.PostAsJsonAsync(Plans, new
        {
            plan_code = "TIER",
            name = "Tiered",
            billing_interval = "quarterly",
            interval_count = 2,
            billing_alignment = "calendar",
            pricing_model = "tiered",
            base_price = 0,
            setup_fee = 12.345,
            trial_period_days = 14,
            min_commitment_cycles = 3,
            renewal_price_increase_percent = 3.5,
            revenue_account_id = revenue,
            deferred_revenue_account_id = deferred,
            tiers = new object[]
            {
                new { from_quantity = 10, to_quantity = (decimal?)null, unit_price = 1, flat_fee = 0 },
                new { from_quantity = 0, to_quantity = 10, unit_price = 2, flat_fee = 5 },
            },
            features = new object[]
            {
                new { feature_code = "seats", name = "Seats", metric_type = "metered_quota", included_quantity = 5, overage_unit_price = 0.5 },
                new { feature_code = "sso", name = "SSO", metric_type = "boolean" },
                new { feature_code = "api", name = "API" },
            },
        });
        using var perSeat = await client.PostAsJsonAsync(Plans, new { plan_code = "SEAT", name = "Per seat", billing_interval = "annual", pricing_model = "per_seat", base_price = 3 });

        Assert.Equal(HttpStatusCode.Created, tiered.StatusCode);
        var data = await tiered.ReportDataAsync();
        var tiers = data.GetProperty("tiers").EnumerateArray().ToArray();
        Assert.Equal((2, 2, "calendar", "tiered", 12.35m, 14, 3.5m), (data.GetProperty("interval_count").GetInt32(), tiers.Length, data.GetProperty("billing_alignment").GetString(), data.GetProperty("pricing_model").GetString(), data.GetProperty("setup_fee").GetDecimal(), data.GetProperty("trial_period_days").GetInt32(), data.GetProperty("renewal_price_increase_percent").GetDecimal()));
        Assert.Equal((1, 0m, 10m, 2m, 5m), (tiers[0].GetProperty("tier_number").GetInt32(), tiers[0].GetProperty("from_quantity").GetDecimal(), tiers[0].GetProperty("to_quantity").GetDecimal(), tiers[0].GetProperty("unit_price").GetDecimal(), tiers[0].GetProperty("flat_fee").GetDecimal()));
        Assert.Equal((2, 10m, JsonValueKind.Null), (tiers[1].GetProperty("tier_number").GetInt32(), tiers[1].GetProperty("from_quantity").GetDecimal(), tiers[1].GetProperty("to_quantity").ValueKind));
        Assert.Equal(revenue.ToString(), data.GetProperty("revenue_account_id").GetString());
        Assert.Equal(deferred.ToString(), data.GetProperty("deferred_revenue_account_id").GetString());
        var features = data.GetProperty("features").EnumerateArray().ToDictionary(f => f.GetProperty("feature_code").GetString()!);
        Assert.Equal(("metered_quota", 5m, 0.5m), (features["seats"].GetProperty("metric_type").GetString(), features["seats"].GetProperty("included_quantity").GetDecimal(), features["seats"].GetProperty("overage_unit_price").GetDecimal()));
        Assert.Equal("boolean", features["sso"].GetProperty("metric_type").GetString());
        Assert.Equal(("metered_quota", 0m), (features["api"].GetProperty("metric_type").GetString(), features["api"].GetProperty("included_quantity").GetDecimal()));
        Assert.Equal("per_unit", (await perSeat.ReportDataAsync()).GetProperty("pricing_model").GetString());
    }

    [Fact]
    public async Task Store_RefusesMissingAndInvalidFields()
    {
        var world = await factory.SeedInvoicingWorldAsync("PlInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await client.PostAsJsonAsync(Plans, new { });
        using var invalid = await client.PostAsJsonAsync(Plans, new
        {
            plan_code = new string('c', 51),
            name = new string('n', 151),
            description = new string('d', 5001),
            billing_interval = "weekly",
            interval_count = 13,
            billing_alignment = "moon",
            pricing_model = "barter",
            currency = "EU",
            setup_fee = -1,
            base_price = 1_000_000_000,
            tax_rate = 101,
            trial_period_days = 731,
            min_commitment_cycles = 0,
            renewal_price_increase_percent = 101,
            product_id = Guid.NewGuid(),
            revenue_account_id = Guid.NewGuid(),
            deferred_revenue_account_id = Guid.NewGuid(),
        });
        using var typed = await client.PostAsJsonAsync(Plans, new { plan_code = "T", name = "T", billing_interval = "monthly", base_price = "free", tiers = "none", features = 3, metadata = "text", interval_count = "two" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        (await empty.ReadJsonAsync()).AssertErrors("plan_code", "name", "billing_interval", "base_price");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("plan_code", "name", "description", "billing_interval", "interval_count", "billing_alignment", "pricing_model", "currency", "setup_fee", "base_price", "tax_rate", "trial_period_days", "min_commitment_cycles", "renewal_price_increase_percent", "product_id", "revenue_account_id", "deferred_revenue_account_id");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        (await typed.ReadJsonAsync()).AssertErrors("base_price", "tiers", "features", "metadata", "interval_count");
    }

    [Fact]
    public async Task Store_RefusesADuplicateCode_ButAnotherCompanyMayUseIt()
    {
        var world = await factory.SeedInvoicingWorldAsync("PlDuplicate");
        var other = await factory.SeedInvoicingWorldAsync("PlDuplicateOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var body = new { plan_code = "SAME", name = "Same", billing_interval = "monthly", base_price = 1 };

        using var first = await client.PostAsJsonAsync(Plans, body);
        using var second = await client.PostAsJsonAsync(Plans, body);
        using var elsewhere = await foreign.PostAsJsonAsync(Plans, body);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, second.StatusCode);
        (await second.ReadJsonAsync()).AssertErrors("plan_code");
        Assert.Equal(HttpStatusCode.Created, elsewhere.StatusCode);
    }

    [Fact]
    public async Task Store_ChecksTheTierLadder_TheFeatures_AndTheLimits()
    {
        var world = await factory.SeedInvoicingWorldAsync("PlLadder");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        async Task<JsonElement> RefusedAsync(string code, object tiers, string model = "tiered")
        {
            using var response = await client.PostAsJsonAsync(Plans, new { plan_code = code, name = code, billing_interval = "monthly", pricing_model = model, base_price = 1, tiers });
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
            return await response.ReadJsonAsync();
        }

        var needed = await RefusedAsync("L1", Array.Empty<object>());
        var gap = await RefusedAsync("L2", new object[] { new { from_quantity = 0, to_quantity = 10, unit_price = 1 }, new { from_quantity = 15, unit_price = 1 } }, "volume");
        var open = await RefusedAsync("L3", new object[] { new { from_quantity = 0, unit_price = 1 }, new { from_quantity = 10, unit_price = 1 } });
        var empty = await RefusedAsync("L4", new object[] { new { from_quantity = 0, to_quantity = 0, unit_price = 1 } });
        var rows = await RefusedAsync("L5", new object[] { new { to_quantity = -1, flat_fee = -1 } });
        var many = await RefusedAsync("L6", Enumerable.Range(0, 51).Select(i => new { from_quantity = i, unit_price = 1 }).Cast<object>().ToArray(), "flat_fee");
        using var features = await client.PostAsJsonAsync(Plans, new { plan_code = "F1", name = "F", billing_interval = "monthly", base_price = 1, features = new object[] { new { feature_code = "a", name = "A", metric_type = "other", included_quantity = -1, overage_unit_price = -1 }, new { feature_code = "a", name = "A" }, new { name = new string('n', 151), feature_code = new string('c', 51) } } });
        using var tooMany = await client.PostAsJsonAsync(Plans, new { plan_code = "F2", name = "F", billing_interval = "monthly", base_price = 1, features = Enumerable.Range(0, 51).Select(i => new { feature_code = "f" + i.ToString(System.Globalization.CultureInfo.InvariantCulture), name = "F" + i.ToString(System.Globalization.CultureInfo.InvariantCulture) }).ToArray() });

        needed.AssertErrors("tiers");
        gap.AssertErrors("tiers");
        open.AssertErrors("tiers");
        empty.AssertErrors("tiers");
        rows.AssertErrors("tiers.0.from_quantity", "tiers.0.to_quantity", "tiers.0.unit_price", "tiers.0.flat_fee");
        many.AssertErrors("tiers");
        (await features.ReadJsonAsync()).AssertErrors("features.0.metric_type", "features.0.included_quantity", "features.0.overage_unit_price", "features.1.feature_code", "features.2.name", "features.2.feature_code");
        (await tooMany.ReadJsonAsync()).AssertErrors("features");
    }

    [Fact]
    public async Task Index_ListsByNameWithTiersAndFeatures_AndFiltersByIntervalAndAvailability()
    {
        var world = await factory.SeedInvoicingWorldAsync("PlIndex");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var annual = await CreatePlanAsync(client, "IDX-B", "Beta", "annual");
        _ = await CreatePlanAsync(client, "IDX-A", "Alpha", "monthly", features: true);
        var third = await CreatePlanAsync(client, "IDX-C", "Gamma", "monthly");
        using var withdraw = await client.PutAsJsonAsync($"{Plans}/{third}", new { is_active = false });

        var all = await NamesAsync(client, string.Empty);
        var monthly = await NamesAsync(client, "?interval=monthly");
        var active = await NamesAsync(client, "?is_active=true");
        var withdrawn = await NamesAsync(client, "?is_active=false");
        var sorted = await NamesAsync(client, "?sort_by=plan_code&sort_dir=desc");
        using var paged = await client.GetAtAsync(Plans + "?per_page=1&page=2");
        using var values = await client.GetAtAsync(Plans + "?grid_values=billing_interval");
        using var first = await client.GetAtAsync(Plans + "?filter_like[name]=alp");

        Assert.Equal(["Alpha", "Beta", "Gamma"], all);
        Assert.Equal(["Alpha", "Gamma"], monthly);
        Assert.Equal(["Alpha", "Beta"], active);
        Assert.Equal(["Gamma"], withdrawn);
        Assert.Equal(["Gamma", "Beta", "Alpha"], sorted);
        var page = await paged.ReadJsonAsync();
        Assert.Equal(("Beta", 3), (page.GetProperty("data")[0].GetProperty("name").GetString(), page.GetProperty("meta").GetProperty("total").GetInt32()));
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
        Assert.Equal(1, (await first.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        using var annualOnly = await client.GetAtAsync(Plans + "?interval=annual");
        Assert.Equal(annual.ToString(), (await annualOnly.ReadJsonAsync()).GetProperty("data")[0].GetProperty("id").GetString());
        using var alpha = await client.GetAtAsync(Plans + "?interval=monthly&sort_by=name");
        Assert.Equal(1, (await alpha.ReadJsonAsync()).GetProperty("data")[0].GetProperty("features").GetArrayLength());
    }

    [Fact]
    public async Task Show_ReturnsAPlanWithItsTiersAndFeatures_AndIsolatesCompanies()
    {
        var world = await factory.SeedInvoicingWorldAsync("PlShow");
        var other = await factory.SeedInvoicingWorldAsync("PlShowOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var id = await CreatePlanAsync(client, "SHOW-1", "Show", "monthly", features: true);

        using var shown = await client.GetAtAsync($"{Plans}/{id}");
        using var unknown = await client.GetAtAsync($"{Plans}/{Guid.NewGuid()}");
        using var cross = await foreign.GetAtAsync($"{Plans}/{id}");
        using var crossUpdate = await foreign.PutAsJsonAsync($"{Plans}/{id}", new { name = "Hijack" });
        using var crossList = await foreign.GetAtAsync(Plans);

        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        var data = await shown.ReportDataAsync();
        Assert.Equal((id.ToString(), 1, 1), (data.GetProperty("id").GetString(), data.GetProperty("tiers").GetArrayLength(), data.GetProperty("features").GetArrayLength()));
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, cross.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, crossUpdate.StatusCode);
        Assert.Empty((await crossList.ReadJsonAsync()).GetProperty("data").EnumerateArray());
    }

    [Fact]
    public async Task Update_ChangesOnlyWhatIsSent_AndNullClearsTheOptionalFields()
    {
        var world = await factory.SeedInvoicingWorldAsync("PlUpdate");
        var account = await SeedAccountAsync(world.Tenant, "8100");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await CreatePlanAsync(client, "UPD-1", "Original", "monthly", features: true);
        using var set = await client.PutAsJsonAsync($"{Plans}/{id}", new { name = "Renamed", description = "Text", is_active = false, tax_rate = 7.777, trial_period_days = 30, renewal_price_increase_percent = 4.123456, revenue_account_id = account, deferred_revenue_account_id = account });
        using var untouched = await client.PutAsJsonAsync($"{Plans}/{id}", new { });
        using var cleared = await client.PutAsJsonAsync($"{Plans}/{id}", new { description = (string?)null, tax_rate = (decimal?)null, revenue_account_id = (Guid?)null, deferred_revenue_account_id = (Guid?)null });

        var changed = await set.ReportDataAsync();
        Assert.Equal(("Renamed", "Text", false, 7.78m, 30, 4.1235m, account.ToString(), account.ToString()), (changed.GetProperty("name").GetString(), changed.GetProperty("description").GetString(), changed.GetProperty("is_active").GetBoolean(), changed.GetProperty("tax_rate").GetDecimal(), changed.GetProperty("trial_period_days").GetInt32(), changed.GetProperty("renewal_price_increase_percent").GetDecimal(), changed.GetProperty("revenue_account_id").GetString(), changed.GetProperty("deferred_revenue_account_id").GetString()));
        Assert.Equal(1, changed.GetProperty("tiers").GetArrayLength());
        var kept = await untouched.ReportDataAsync();
        Assert.Equal(("Renamed", 30), (kept.GetProperty("name").GetString(), kept.GetProperty("trial_period_days").GetInt32()));
        var after = await cleared.ReportDataAsync();
        Assert.Equal((JsonValueKind.Null, JsonValueKind.Null, JsonValueKind.Null, JsonValueKind.Null), (after.GetProperty("description").ValueKind, after.GetProperty("tax_rate").ValueKind, after.GetProperty("revenue_account_id").ValueKind, after.GetProperty("deferred_revenue_account_id").ValueKind));
    }

    [Fact]
    public async Task Update_RefusesInvalidValues_AndUnknownPlans()
    {
        var world = await factory.SeedInvoicingWorldAsync("PlUpdateInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await CreatePlanAsync(client, "UPD-2", "Plan", "monthly");

        using var invalid = await client.PutAsJsonAsync($"{Plans}/{id}", new { name = new string('n', 151), description = new string('d', 5001), tax_rate = 101, trial_period_days = 731, renewal_price_increase_percent = 101, revenue_account_id = Guid.NewGuid(), deferred_revenue_account_id = Guid.NewGuid() });
        using var nulls = await client.PutAsJsonAsync($"{Plans}/{id}", new { name = (string?)null, is_active = (bool?)null, trial_period_days = (int?)null, renewal_price_increase_percent = (decimal?)null });
        using var typed = await client.PutAsJsonAsync($"{Plans}/{id}", new { is_active = "maybe", trial_period_days = "soon" });
        using var unknown = await client.PutAsJsonAsync($"{Plans}/{Guid.NewGuid()}", new { name = "X" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("name", "description", "tax_rate", "trial_period_days", "renewal_price_increase_percent", "revenue_account_id", "deferred_revenue_account_id");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, nulls.StatusCode);
        (await nulls.ReadJsonAsync()).AssertErrors("name", "is_active", "trial_period_days", "renewal_price_increase_percent");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        (await typed.ReadJsonAsync()).AssertErrors("is_active", "trial_period_days");
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Plans_NeedAccessToTheSubscriptionsModule()
    {
        var world = await factory.SeedInvoicingWorldAsync("PlAccess");
        var (_, deniedEmail) = await factory.AddMemberAsync(world.Tenant, "PlDenied", TenantRoles.Member, "deny:subscriptions");
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var deniedList = await denied.GetAtAsync(Plans);
        using var readerList = await reader.GetAtAsync(Plans);
        using var readerStore = await reader.PostAsJsonAsync(Plans, new { plan_code = "X", name = "X", billing_interval = "monthly", base_price = 1 });
        using var readerUpdate = await reader.PutAsJsonAsync($"{Plans}/{Guid.NewGuid()}", new { name = "X" });
        using var anonymousList = await anonymous.GetAtAsync(Plans);

        Assert.Equal(HttpStatusCode.Forbidden, deniedList.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerStore.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousList.StatusCode);
    }

    private static async Task<Guid> CreatePlanAsync(HttpClient client, string code, string name, string interval, bool features = false)
    {
        using var response = await client.PostAsJsonAsync(Plans, new
        {
            plan_code = code,
            name,
            billing_interval = interval,
            base_price = 10,
            pricing_model = features ? "tiered" : "flat_fee",
            tiers = features ? new object[] { new { from_quantity = 0, unit_price = 1 } } : null,
            features = features ? new object[] { new { feature_code = "seats", name = "Seats" } } : null,
        });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return Guid.Parse((await response.ReportDataAsync()).GetProperty("id").GetString()!);
    }

    private static async Task<string[]> NamesAsync(HttpClient client, string query)
    {
        using var response = await client.GetAtAsync(Plans + query);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return [.. (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(p => p.GetProperty("name").GetString()!)];
    }

    private Task<Guid> SeedAccountAsync(Guid tenant, string code) =>
        factory.InGlobalScopeAsync(async ctx =>
        {
            var account = new LedgerAccount(code, "Account " + code, LedgerAccountTypes.Revenue, NormalBalances.Credit);
            account.AssignTenant(tenant);
            _ = ctx.Set<LedgerAccount>().Add(account);
            _ = await ctx.SaveChangesAsync();
            return account.Id;
        });
}
