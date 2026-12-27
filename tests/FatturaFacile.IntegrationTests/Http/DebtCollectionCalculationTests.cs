// <copyright file="DebtCollectionCalculationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Sales;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The option lists and the interest and fee calculation of the dunning module.</summary>
/// <param name="factory">The API host.</param>
public sealed class DebtCollectionCalculationTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/debt-collection";

    [Fact]
    public async Task Lookups_ListTheOptionsOfTheModule()
    {
        var world = await factory.SeedPurchasesWorldAsync("DcLookups");
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var response = await reader.GetAtAsync($"{Root}/lookups");
        using var denied = await member.GetAtAsync($"{Root}/lookups");

        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal([0, 1, 2, 3], data.GetProperty("levels").EnumerateArray().Select(l => l.GetInt32()));
        Assert.Equal(["email", "sms", "whatsapp", "pec", "registered_mail"], Strings(data, "channels"));
        Assert.Equal(["CH", "IT"], Strings(data, "jurisdictions"));
        Assert.Equal(["manual", "dispute", "legal_hold"], Strings(data, "exclusion_types"));
        Assert.Equal(["reminder", "messa_in_mora"], Strings(data, "notice_kinds"));
        Assert.Equal(6, data.GetProperty("notice_statuses").GetArrayLength());
        Assert.Equal(["accettazione", "consegna", "mancata_consegna", "non_accettazione"], Strings(data, "receipt_kinds"));
        Assert.Equal(["actual_365", "actual_360", "actual_actual"], Strings(data, "interest_bases"));
        Assert.Equal(["statutory_ch", "ecb_it", "contractual"], Strings(data, "interest_kinds"));
        Assert.Equal(["CHF", "EUR"], Strings(data, "currencies"));
        Assert.Equal(["active", "completed", "defaulted", "cancelled"], Strings(data, "plan_statuses"));
        Assert.Equal(5, data.GetProperty("template_codes").GetArrayLength());
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
    }

    [Fact]
    public async Task Calculation_OfAnAmount_FollowsTheRatesOfTheJurisdiction()
    {
        var world = await factory.SeedPurchasesWorldAsync("DcCalcAmount");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var italian = await client.PostAsJsonAsync($"{Root}/calculate", new { amount = 1000m, due_date = "2025-01-01", jurisdiction = "IT", as_of = "2025-01-11", level = 2 });
        using var swiss = await client.PostAsJsonAsync($"{Root}/calculate", new { amount = 1000m, due_date = "2025-01-01", jurisdiction = "CH", as_of = "2025-01-11", currency = "CHF" });
        using var crossing = await client.PostAsJsonAsync($"{Root}/calculate", new { amount = 1000m, due_date = "2025-06-25", jurisdiction = "IT", as_of = "2025-07-05" });
        using var notDue = await client.PostAsJsonAsync($"{Root}/calculate", new { amount = 1000m, due_date = "2025-03-01", jurisdiction = "IT", as_of = "2025-03-01", level = 3 });
        using var withoutDefaultsOfTheDay = await client.PostAsJsonAsync($"{Root}/calculate", new { amount = 1000m, due_date = "2010-01-01", jurisdiction = "IT", as_of = "2010-02-01" });
        using var companyDefault = await client.PostAsJsonAsync($"{Root}/calculate", new { amount = 100m, due_date = "2025-01-01", as_of = "2025-01-11" });
        using var today = await client.PostAsJsonAsync($"{Root}/calculate", new { amount = 100m, due_date = "2024-01-01" });

        var it = (await italian.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, italian.StatusCode);
        Assert.Equal((1000m, 3.05m, 20m, 1023.05m, 10, 11.15m, "actual_365", 0m), (Number(it, "principal"), Number(it, "interest"), Number(it, "fee"), Number(it, "total"), it.GetProperty("interest_days").GetInt32(), Number(it, "rate_percent"), Text(it, "basis"), Number(it, "already_posted")));
        var segment = Assert.Single(it.GetProperty("segments").EnumerateArray());
        Assert.Equal(("2025-01-02", "2025-01-11", 10, 11.15m, 3.05m), (Text(segment, "from"), Text(segment, "to"), segment.GetProperty("days").GetInt32(), Number(segment, "rate_percent"), Number(segment, "interest")));
        var ch = (await swiss.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((1.37m, 0m, 1001.37m, 5m), (Number(ch, "interest"), Number(ch, "fee"), Number(ch, "total"), Number(ch, "rate_percent")));
        var split = (await crossing.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((2.92m, 10, 10.15m), (Number(split, "interest"), split.GetProperty("interest_days").GetInt32(), Number(split, "rate_percent")));
        var pieces = split.GetProperty("segments").EnumerateArray().ToList();
        Assert.Equal([1.53m, 1.39m], pieces.Select(p => Number(p, "interest")));
        Assert.Equal(["2025-06-30", "2025-07-05"], pieces.Select(p => Text(p, "to")));
        var idle = (await notDue.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((0m, 0, 40m, 1040m), (Number(idle, "interest"), idle.GetProperty("interest_days").GetInt32(), Number(idle, "fee"), Number(idle, "total")));
        Assert.Equal("debt_collection_no_interest_rate", (await withoutDefaultsOfTheDay.ReadJsonAsync()).RuleCode());
        Assert.Equal(HttpStatusCode.OK, companyDefault.StatusCode);
        Assert.Equal(5m, Number((await companyDefault.ReadJsonAsync()).GetProperty("data"), "rate_percent"));
        Assert.Equal(HttpStatusCode.OK, today.StatusCode);
        Assert.True(Number((await today.ReadJsonAsync()).GetProperty("data"), "interest") > 0m);
    }

    [Fact]
    public async Task Calculation_UsesThePolicyAndTheRatesOfTheCompany()
    {
        var world = await factory.SeedPurchasesWorldAsync("DcCalcOwn");
        _ = await factory.UseSwissPaymentsAsync(world.Tenant, "IT");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var request = new { amount = 1000m, due_date = "2025-01-01", as_of = "2025-01-11" };

        using var standard = await client.PostAsJsonAsync($"{Root}/calculate", request);
        using var policy = await client.PostAsJsonAsync($"{Root}/policies", new
        {
            name = "Contract",
            jurisdiction = "IT",
            is_default = true,
            interest_basis = "actual_360",
            contractual_rate_percent = 15m,
            levels = new object[] { new { level = 0, min_days_overdue = 1, fee_amount = 7.5m, channels = new[] { "email" } } },
        });
        using var contractual = await client.PostAsJsonAsync($"{Root}/calculate", new { amount = 1000m, due_date = "2025-01-01", as_of = "2025-01-11", level = 0 });
        using var ownRate = await client.PostAsJsonAsync($"{Root}/interest-rates", new { jurisdiction = "IT", base_rate_percent = 20m, effective_from = "2020-01-01" });
        using var replaced = await client.PostAsJsonAsync($"{Root}/calculate", new { amount = 1000m, due_date = "2025-01-01", as_of = "2025-01-11", level = 1 });

        Assert.Equal(11.15m, Number((await standard.ReadJsonAsync()).GetProperty("data"), "rate_percent"));
        Assert.Equal(HttpStatusCode.Created, policy.StatusCode);
        var agreed = (await contractual.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((15m, 4.17m, 7.5m, "actual_360"), (Number(agreed, "rate_percent"), Number(agreed, "interest"), Number(agreed, "fee"), Text(agreed, "basis")));
        Assert.Equal(HttpStatusCode.Created, ownRate.StatusCode);
        var own = (await replaced.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((20m, 0m), (Number(own, "rate_percent"), Number(own, "fee")));
    }

    [Fact]
    public async Task Calculation_OfAnOpenItem_TakesTheAmountTheDueDateAndTheJurisdictionOfTheCustomer()
    {
        var world = await factory.SeedPurchasesWorldAsync("DcCalcItem");
        _ = await factory.UseSwissPaymentsAsync(world.Tenant, "IT");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var swiss = await factory.AddContactAsync(world.Tenant, "Cliente Svizzero", country: "CH");
        var foreign = await factory.AddContactAsync(world.Tenant, "Client Français", country: "FR");
        var swissItem = await AddItemAsync(world.Tenant, swiss, 500m);
        var foreignItem = await AddItemAsync(world.Tenant, foreign, 500m);
        var gone = await factory.AddContactAsync(world.Tenant, "Cliente Cancellato", country: "IT");
        var orphanItem = await AddItemAsync(world.Tenant, gone, 500m);
        await DeleteContactAsync(gone);

        using var swissCalc = await client.PostAsJsonAsync($"{Root}/calculate", new { receivable_item_id = swissItem, as_of = "2025-01-11" });
        using var foreignCalc = await client.PostAsJsonAsync($"{Root}/calculate", new { receivable_item_id = foreignItem, as_of = "2025-01-11" });
        using var unknownItem = await client.PostAsJsonAsync($"{Root}/calculate", new { receivable_item_id = Guid.NewGuid() });
        using var unknownCustomer = await client.PostAsJsonAsync($"{Root}/calculate", new { receivable_item_id = orphanItem });

        var ch = (await swissCalc.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((500m, 0.68m, 5m), (Number(ch, "principal"), Number(ch, "interest"), Number(ch, "rate_percent")));
        var fr = (await foreignCalc.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((1.53m, 11.15m), (Number(fr, "interest"), Number(fr, "rate_percent")));
        Assert.Equal(HttpStatusCode.NotFound, unknownItem.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownCustomer.StatusCode);
    }

    [Fact]
    public async Task Calculation_IsRefused_WhenTheFormIsWrong()
    {
        var world = await factory.SeedPurchasesWorldAsync("DcCalcRules");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var empty = await client.PostAsJsonAsync($"{Root}/calculate", new { });
        using var noDate = await client.PostAsJsonAsync($"{Root}/calculate", new { amount = 10m });
        using var invalid = await client.PostAsJsonAsync($"{Root}/calculate", new { amount = 0m, due_date = "2025-01-01", currency = "EURO", jurisdiction = "FR", level = 4 });
        using var wrongTypes = await client.PostAsJsonAsync($"{Root}/calculate", new { amount = "ten", due_date = "soon", receivable_item_id = "nope", as_of = 3, level = "high" });
        using var denied = await member.PostAsJsonAsync($"{Root}/calculate", new { amount = 10m, due_date = "2025-01-01" });

        (await empty.ReadJsonAsync()).AssertErrors("receivable_item_id", "amount", "due_date");
        (await noDate.ReadJsonAsync()).AssertErrors("due_date");
        (await invalid.ReadJsonAsync()).AssertErrors("amount", "currency", "jurisdiction", "level");
        (await wrongTypes.ReadJsonAsync()).AssertErrors("amount", "due_date", "receivable_item_id", "as_of", "level");
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
    }

    private static string[] Strings(JsonElement data, string name) => [.. data.GetProperty(name).EnumerateArray().Select(v => v.GetString()!)];

    private static string Text(JsonElement row, string name) => row.GetProperty(name).GetString()!;

    private static decimal Number(JsonElement row, string name) => row.GetProperty(name).AsDecimal();

    private Task<int> DeleteContactAsync(Guid contactId) =>
        factory.InGlobalScopeAsync(async ctx =>
        {
            var contact = await ctx.Contacts.IgnoreQueryFilters().SingleAsync(c => c.Id == contactId);
            _ = ctx.Contacts.Remove(contact);
            return await ctx.SaveChangesAsync();
        });

    private async Task<Guid> AddItemAsync(Guid tenant, Guid customer, decimal amount) =>
        await factory.InGlobalScopeAsync(async ctx =>
        {
            var item = new ReceivableOpenItem(customer, null, 1);
            item.AssignTenant(tenant);
            item.Describe(customer, ReceivableOpenItem.DocumentInvoice, "INV-DC-" + Guid.NewGuid().ToString("N")[..6], "EUR", amount, new DateOnly(2024, 12, 1), new DateOnly(2025, 1, 1));
            ctx.ReceivableItems.Add(item);
            _ = await ctx.SaveChangesAsync();
            return item.Id;
        });
}
