// <copyright file="SubscriptionContractsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SubscriptionBilling;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The subscription contracts: the creation from a plan (trial, alignment, term, indexation, lines and recurring revenue), the
/// validation, the list, one subscription, the activation, the access and the isolation between companies.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class SubscriptionContractsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Contracts = "/api/v1/sub/contracts";

    private const string Plans = "/api/v1/subscriptions/plans";

    [Fact]
    public async Task Store_CreatesAnActiveSubscription_WithItsPeriod_Term_Lines_AndRecurringRevenue()
    {
        var world = await factory.SeedInvoicingWorldAsync("SbCreate");
        var customer = await factory.AddContactAsync(world.Tenant, "Acme SA");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var plan = await CreatePlanAsync(client, "SEATS", "Seats", pricingModel: "per_seat", basePrice: 10);

        using var response = await client.PostAsJsonAsync(Contracts, new
        {
            customer_id = customer,
            plan_id = plan,
            start_date = "2027-01-31",
            quantity = 2,
            notes = "First contract",
            metadata = new { channel = "web" },
            items = new object[] { new { item_type = "addon", description = "Backup", quantity = 1, unit_price = 30, discount_percentage = 10, tax_rate = 8.1 } },
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var data = await response.ReportDataAsync();
        Assert.StartsWith("SUB-2027-", data.GetProperty("subscription_number").GetString(), StringComparison.Ordinal);
        Assert.Equal(("Seats", "Seats", "Acme SA", "active", "2027-01-31", "anniversary"), (data.GetProperty("name").GetString(), data.GetProperty("plan_name").GetString(), data.GetProperty("customer_name").GetString(), data.GetProperty("status").GetString(), data.GetProperty("start_date").GetString(), data.GetProperty("billing_alignment").GetString()));
        Assert.Equal(("2027-01-31", "2027-02-27", "2027-01-31", "2028-01-30", 12, true), (data.GetProperty("current_period_start").GetString(), data.GetProperty("current_period_end").GetString(), data.GetProperty("next_billing_date").GetString(), data.GetProperty("term_end_date").GetString(), data.GetProperty("contract_term_months").GetInt32(), data.GetProperty("auto_renew").GetBoolean()));
        Assert.Equal((47m, 564m, 30, 30, 30, "sepa_direct_debit", "EUR"), (data.GetProperty("mrr").GetDecimal(), data.GetProperty("arr").GetDecimal(), data.GetProperty("payment_terms_days").GetInt32(), data.GetProperty("renewal_notice_days").GetInt32(), data.GetProperty("cancellation_notice_days").GetInt32(), data.GetProperty("payment_method").GetString(), data.GetProperty("currency").GetString()));
        Assert.Equal(JsonValueKind.Null, data.GetProperty("indexation_type").ValueKind);
        Assert.Equal(JsonValueKind.Null, data.GetProperty("indexation_ratio_pct").ValueKind);
        var items = data.GetProperty("items").EnumerateArray().ToArray();
        Assert.Equal((2, "plan", 20m, "addon", 27m, 8.1m, 10m), (items.Length, items[0].GetProperty("item_type").GetString(), items[0].GetProperty("subtotal_recurring").GetDecimal(), items[1].GetProperty("item_type").GetString(), items[1].GetProperty("subtotal_recurring").GetDecimal(), items[1].GetProperty("tax_rate").GetDecimal(), items[1].GetProperty("discount_percentage").GetDecimal()));
        var version = data.GetProperty("versions").EnumerateArray().Single();
        Assert.Equal((1, "initial", 0m, 47m, "Subscription created"), (version.GetProperty("version_number").GetInt32(), version.GetProperty("change_type").GetString(), version.GetProperty("mrr_before").GetDecimal(), version.GetProperty("mrr_after").GetDecimal(), version.GetProperty("change_reason").GetString()));
        Assert.Equal(("SEATS", "per_unit"), (data.GetProperty("plan").GetProperty("plan_code").GetString(), data.GetProperty("plan").GetProperty("pricing_model").GetString()));
    }

    [Fact]
    public async Task Store_StartsATrial_WhenThePlanOrTheRequestGivesTrialDays_AndCountsNoRevenueYet()
    {
        var world = await factory.SeedInvoicingWorldAsync("SbTrial");
        var customer = await factory.AddContactAsync(world.Tenant, "Trial SA");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var plan = await CreatePlanAsync(client, "TRIAL", "Trial plan", trialDays: 10);

        using var trial = await client.PostAsJsonAsync(Contracts, new { customer_id = customer, plan_id = plan, start_date = "2027-03-01", name = "Custom name" });
        using var noTrial = await client.PostAsJsonAsync(Contracts, new { customer_id = customer, plan_id = plan, start_date = "2027-03-01", trial_days = 0 });
        using var longer = await client.PostAsJsonAsync(Contracts, new { customer_id = customer, plan_id = plan, start_date = "2027-03-01", trial_days = 30 });

        var trialData = await trial.ReportDataAsync();
        Assert.Equal(("Custom name", "trialing", "2027-03-10", "2027-03-11", "2027-04-10", 0m), (trialData.GetProperty("name").GetString(), trialData.GetProperty("status").GetString(), trialData.GetProperty("trial_end_date").GetString(), trialData.GetProperty("current_period_start").GetString(), trialData.GetProperty("current_period_end").GetString(), trialData.GetProperty("mrr").GetDecimal()));
        var noTrialData = await noTrial.ReportDataAsync();
        Assert.Equal(("active", JsonValueKind.Null, 10m), (noTrialData.GetProperty("status").GetString(), noTrialData.GetProperty("trial_end_date").ValueKind, noTrialData.GetProperty("mrr").GetDecimal()));
        Assert.Equal("2027-03-30", (await longer.ReportDataAsync()).GetProperty("trial_end_date").GetString());
    }

    [Fact]
    public async Task Store_AlignsTheFirstPeriodToTheCalendar_AndTakesTheTermAndRenewalSettings()
    {
        var world = await factory.SeedInvoicingWorldAsync("SbCalendar");
        var customer = await factory.AddContactAsync(world.Tenant, "Calendar SA");
        var account = await factory.AddBankAccountAsync(world.Tenant, ledgerAccountId: null);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var plan = await CreatePlanAsync(client, "CAL", "Calendar plan", interval: "quarterly", basePrice: 90);

        using var response = await client.PostAsJsonAsync(Contracts, new
        {
            customer_id = customer,
            plan_id = plan,
            start_date = "2027-02-10",
            billing_alignment = "calendar",
            contract_term_months = 24,
            auto_renew = false,
            renewal_notice_days = 60,
            cancellation_notice_days = 15,
            renewal_price_increase_percent = 2.5,
            billing_day_of_month = 5,
            payment_terms_days = 45,
            payment_method = "bank_transfer",
            bank_account_id = account,
        });

        var data = await response.ReportDataAsync();
        Assert.Equal(("calendar", "2027-02-10", "2027-03-31", "2029-02-09", false, 60, 15), (data.GetProperty("billing_alignment").GetString(), data.GetProperty("current_period_start").GetString(), data.GetProperty("current_period_end").GetString(), data.GetProperty("term_end_date").GetString(), data.GetProperty("auto_renew").GetBoolean(), data.GetProperty("renewal_notice_days").GetInt32(), data.GetProperty("cancellation_notice_days").GetInt32()));
        Assert.Equal((2.5m, 45, "bank_transfer", 30m), (data.GetProperty("renewal_price_increase_percent").GetDecimal(), data.GetProperty("payment_terms_days").GetInt32(), data.GetProperty("payment_method").GetString(), data.GetProperty("mrr").GetDecimal()));
    }

    [Fact]
    public async Task Store_SchedulesTheIndexation_WhenAnIndexIsGiven()
    {
        var world = await factory.SeedInvoicingWorldAsync("SbIndexed");
        var customer = await factory.AddContactAsync(world.Tenant, "Indexed SA");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var plan = await CreatePlanAsync(client, "IDX", "Indexed plan");

        using var indexed = await client.PostAsJsonAsync(Contracts, new { customer_id = customer, plan_id = plan, start_date = "2027-03-15", indexation_type = "istat_foi", indexation_ratio_pct = 80, indexation_cap_pct = 3, indexation_base_month = "2026-11" });
        using var defaults = await client.PostAsJsonAsync(Contracts, new { customer_id = customer, plan_id = plan, start_date = "2027-03-15", indexation_type = "lik" });

        var data = await indexed.ReportDataAsync();
        Assert.Equal(("istat_foi", 80m, 3m, "2028-03-15"), (data.GetProperty("indexation_type").GetString(), data.GetProperty("indexation_ratio_pct").GetDecimal(), data.GetProperty("indexation_cap_pct").GetDecimal(), data.GetProperty("next_indexation_date").GetString()));
        var other = await defaults.ReportDataAsync();
        Assert.Equal(("lik", 100m, JsonValueKind.Null), (other.GetProperty("indexation_type").GetString(), other.GetProperty("indexation_ratio_pct").GetDecimal(), other.GetProperty("indexation_cap_pct").ValueKind));
    }

    [Fact]
    public async Task Store_RefusesMissingInvalidAndUnknownValues()
    {
        var world = await factory.SeedInvoicingWorldAsync("SbInvalid");
        var customer = await factory.AddContactAsync(world.Tenant, "Invalid SA");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var plan = await CreatePlanAsync(client, "INV", "Invalid plan");
        var withdrawn = await CreatePlanAsync(client, "OLD", "Old plan");
        using var withdraw = await client.PutAsJsonAsync($"{Plans}/{withdrawn}", new { is_active = false });

        using var empty = await client.PostAsJsonAsync(Contracts, new { });
        using var unknown = await client.PostAsJsonAsync(Contracts, new { customer_id = Guid.NewGuid(), plan_id = withdrawn, start_date = "2027-01-01", bank_account_id = Guid.NewGuid() });
        using var invalid = await client.PostAsJsonAsync(Contracts, new
        {
            customer_id = customer,
            plan_id = plan,
            start_date = "2027-01-01",
            name = new string('n', 256),
            quantity = 0,
            trial_days = 731,
            billing_alignment = "moon",
            contract_term_months = 121,
            renewal_notice_days = 366,
            cancellation_notice_days = -1,
            renewal_price_increase_percent = 101,
            billing_day_of_month = 32,
            payment_terms_days = 366,
            payment_method = "barter",
            indexation_type = "cpi",
            indexation_ratio_pct = 101,
            indexation_cap_pct = -1,
            indexation_base_month = "2026-13-01",
            notes = new string('x', 2001),
        });
        using var lines = await client.PostAsJsonAsync(Contracts, new
        {
            customer_id = customer,
            plan_id = plan,
            start_date = "2027-01-01",
            items = new object[]
            {
                new { item_type = "gift", quantity = -1, unit_price = -1, discount_percentage = 101, tax_rate = 101 },
                new { description = "Meter", metric_id = Guid.NewGuid() },
            },
        });
        using var tooMany = await client.PostAsJsonAsync(Contracts, new { customer_id = customer, plan_id = plan, start_date = "2027-01-01", items = Enumerable.Range(0, 51).Select(i => new { description = "L" + i.ToString(System.Globalization.CultureInfo.InvariantCulture) }).ToArray() });
        using var typed = await client.PostAsJsonAsync(Contracts, new { customer_id = "x", plan_id = plan, start_date = "soon", quantity = "many", auto_renew = "maybe", items = "none", metadata = "text" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        (await empty.ReadJsonAsync()).AssertErrors("customer_id", "plan_id", "start_date");
        (await unknown.ReadJsonAsync()).AssertErrors("customer_id", "plan_id", "bank_account_id");
        (await invalid.ReadJsonAsync()).AssertErrors("name", "quantity", "trial_days", "billing_alignment", "contract_term_months", "renewal_notice_days", "cancellation_notice_days", "renewal_price_increase_percent", "billing_day_of_month", "payment_terms_days", "payment_method", "indexation_type", "indexation_ratio_pct", "indexation_cap_pct", "indexation_base_month", "notes");
        (await lines.ReadJsonAsync()).AssertErrors("items.0.item_type", "items.0.description", "items.0.quantity", "items.0.unit_price", "items.0.discount_percentage", "items.0.tax_rate", "items.1.metric_id");
        (await tooMany.ReadJsonAsync()).AssertErrors("items");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        (await typed.ReadJsonAsync()).AssertErrors("customer_id", "start_date", "quantity", "auto_renew", "items", "metadata");
    }

    [Fact]
    public async Task Index_ListsNewestFirst_AndFiltersBySearchStatusAndCustomer()
    {
        var world = await factory.SeedInvoicingWorldAsync("SbIndex");
        var acme = await factory.AddContactAsync(world.Tenant, "Acme Industries");
        var globex = await factory.AddContactAsync(world.Tenant, "Globex Corp");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var gold = await CreatePlanAsync(client, "GOLD", "Gold plan");
        var silver = await CreatePlanAsync(client, "SILVER", "Silver plan");
        var first = await CreateSubscriptionAsync(client, acme, gold, name: "Alpha deal");
        var second = await CreateSubscriptionAsync(client, globex, silver, name: "Beta deal");
        var third = await CreateSubscriptionAsync(client, acme, silver, trialDays: 5);

        var all = await IdsAsync(client, string.Empty);
        var byName = await IdsAsync(client, "?search=alpha");
        var byPlan = await IdsAsync(client, "?search=SILVER");
        var byCustomer = await IdsAsync(client, "?search=globex");
        var byNumber = await IdsAsync(client, "?search=SUB-2027");
        var trialing = await IdsAsync(client, "?status=trialing");
        var ofAcme = await IdsAsync(client, $"?customer_id={acme}");
        var none = await IdsAsync(client, "?search=zzz");
        using var paged = await client.GetAtAsync(Contracts + "?per_page=2&page=2");
        using var values = await client.GetAtAsync(Contracts + "?grid_values=status");
        using var sorted = await client.GetAtAsync(Contracts + "?sort_by=mrr&sort_dir=desc");

        Assert.Equal([third, second, first], all);
        Assert.Equal([first], byName);
        Assert.Equal([third, second], byPlan);
        Assert.Equal([second], byCustomer);
        Assert.Equal(all, byNumber);
        Assert.Equal([third], trialing);
        Assert.Equal([third, first], ofAcme);
        Assert.Empty(none);
        var page = await paged.ReadJsonAsync();
        Assert.Equal((1, 3), (page.GetProperty("data").GetArrayLength(), page.GetProperty("meta").GetProperty("total").GetInt32()));
        var row = page.GetProperty("data")[0];
        Assert.Equal(("Acme Industries", "Gold plan"), (row.GetProperty("customer_name").GetString(), row.GetProperty("plan_name").GetString()));
        Assert.Empty(row.GetProperty("items").EnumerateArray());
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
        Assert.Equal(HttpStatusCode.OK, sorted.StatusCode);
    }

    [Fact]
    public async Task Show_ReturnsASubscription_AndIsolatesCompanies()
    {
        var world = await factory.SeedInvoicingWorldAsync("SbShow");
        var other = await factory.SeedInvoicingWorldAsync("SbShowOther");
        var customer = await factory.AddContactAsync(world.Tenant, "Show SA");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var plan = await CreatePlanAsync(client, "SHOW", "Show plan");
        var id = await CreateSubscriptionAsync(client, customer, plan);

        using var shown = await client.GetAtAsync($"{Contracts}/{id}");
        using var unknown = await client.GetAtAsync($"{Contracts}/{Guid.NewGuid()}");
        using var cross = await foreign.GetAtAsync($"{Contracts}/{id}");
        using var crossActivate = await foreign.PostAsJsonAsync($"{Contracts}/{id}/activate", new { });
        using var crossList = await foreign.GetAtAsync(Contracts);

        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        var data = await shown.ReportDataAsync();
        Assert.Equal((id, 1, 1), (data.GetProperty("id").GetGuid(), data.GetProperty("items").GetArrayLength(), data.GetProperty("versions").GetArrayLength()));
        Assert.Equal("Show plan", data.GetProperty("plan").GetProperty("name").GetString());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, cross.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, crossActivate.StatusCode);
        Assert.Empty((await crossList.ReadJsonAsync()).GetProperty("data").EnumerateArray());
    }

    [Fact]
    public async Task Activate_StartsAPendingSubscription_ComputesItsRevenue_AndRecordsAVersion()
    {
        var world = await factory.SeedInvoicingWorldAsync("SbActivate");
        var customer = await factory.AddContactAsync(world.Tenant, "Activate SA");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var plan = await CreatePlanAsync(client, "ACT", "Activate plan", basePrice: 12);
        var pending = await SeedWaitingSubscriptionAsync(world.Tenant, customer, plan, SubscriptionStatuses.Pending, trialEnd: null);
        var draft = await SeedWaitingSubscriptionAsync(world.Tenant, customer, plan, SubscriptionStatuses.Draft, trialEnd: DateOnly.FromDateTime(DateTime.UtcNow).AddDays(30));

        using var activated = await client.PostAsJsonAsync($"{Contracts}/{pending}/activate", new { });
        using var again = await client.PostAsJsonAsync($"{Contracts}/{pending}/activate", new { });
        using var trialing = await client.PostAsJsonAsync($"{Contracts}/{draft}/activate", new { });
        using var unknown = await client.PostAsJsonAsync($"{Contracts}/{Guid.NewGuid()}/activate", new { });

        Assert.Equal(HttpStatusCode.OK, activated.StatusCode);
        var data = await activated.ReportDataAsync();
        Assert.Equal(("active", 12m, 144m, false), (data.GetProperty("status").GetString(), data.GetProperty("mrr").GetDecimal(), data.GetProperty("arr").GetDecimal(), data.GetProperty("is_locked").GetBoolean()));
        var version = data.GetProperty("versions").EnumerateArray().Single();
        Assert.Equal(("activation", 0m, 12m, "Subscription activated"), (version.GetProperty("change_type").GetString(), version.GetProperty("mrr_before").GetDecimal(), version.GetProperty("mrr_after").GetDecimal(), version.GetProperty("change_reason").GetString()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        (await again.ReadJsonAsync()).AssertErrors("status");
        var trialData = await trialing.ReportDataAsync();
        Assert.Equal(("trialing", 0m), (trialData.GetProperty("status").GetString(), trialData.GetProperty("mrr").GetDecimal()));
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Subscriptions_NeedAccessToTheSubscriptionsModule()
    {
        var world = await factory.SeedInvoicingWorldAsync("SbAccess");
        var (_, deniedEmail) = await factory.AddMemberAsync(world.Tenant, "SbDenied", TenantRoles.Member, "deny:subscriptions");
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var deniedList = await denied.GetAtAsync(Contracts);
        using var readerList = await reader.GetAtAsync(Contracts);
        using var readerStore = await reader.PostAsJsonAsync(Contracts, new { });
        using var readerActivate = await reader.PostAsJsonAsync($"{Contracts}/{Guid.NewGuid()}/activate", new { });
        using var anonymousList = await anonymous.GetAtAsync(Contracts);

        Assert.Equal(HttpStatusCode.Forbidden, deniedList.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerStore.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerActivate.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousList.StatusCode);
    }

    private static async Task<Guid> CreatePlanAsync(HttpClient client, string code, string name, string interval = "monthly", string pricingModel = "flat_fee", decimal basePrice = 10m, int trialDays = 0)
    {
        using var response = await client.PostAsJsonAsync(Plans, new { plan_code = code, name, billing_interval = interval, pricing_model = pricingModel, base_price = basePrice, trial_period_days = trialDays });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReportDataAsync()).GetProperty("id").GetGuid();
    }

    private static async Task<Guid> CreateSubscriptionAsync(HttpClient client, Guid customer, Guid plan, string? name = null, int? trialDays = null)
    {
        using var response = await client.PostAsJsonAsync(Contracts, new { customer_id = customer, plan_id = plan, start_date = "2027-01-15", name, trial_days = trialDays });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReportDataAsync()).GetProperty("id").GetGuid();
    }

    private static async Task<Guid[]> IdsAsync(HttpClient client, string query)
    {
        using var response = await client.GetAtAsync(Contracts + query);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return [.. (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(s => s.GetProperty("id").GetGuid())];
    }

    private Task<Guid> SeedWaitingSubscriptionAsync(Guid tenant, Guid customer, Guid planId, string status, DateOnly? trialEnd) =>
        factory.InGlobalScopeAsync(async ctx =>
        {
            var plan = await ctx.Set<SubscriptionPlan>().IgnoreQueryFilters().FirstAsync(p => p.Id == planId);
            var start = new DateOnly(2027, 1, 1);
            var subscription = new Subscription("SUB-TEST-" + Guid.NewGuid().ToString("N")[..8], customer, plan, status, new SubscriptionOpening { StartDate = start, BillingAnchorDate = start, CurrentPeriodStart = start, CurrentPeriodEnd = start.AddMonths(1).AddDays(-1), TrialEndDate = trialEnd });
            subscription.AssignTenant(tenant);
            var line = new SubscriptionItem(subscription.Id, SubscriptionItemTypes.Plan, plan.Name, 1m, plan.BasePrice);
            line.AssignTenant(tenant);
            _ = ctx.Set<Subscription>().Add(subscription);
            _ = ctx.Set<SubscriptionItem>().Add(line);
            _ = await ctx.SaveChangesAsync();
            return subscription.Id;
        });
}
