// <copyright file="DebtCollectionHoldsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.DunningTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The exclusions and the payment plans of the dunning module, and how they hold items out of the proposal.</summary>
/// <param name="factory">The API host.</param>
public sealed class DebtCollectionHoldsTests(DunningFactory factory) : IClassFixture<DunningFactory>
{
    [Fact]
    public async Task Exclusions_AreCreatedListedAndReleased_AndHoldTheItemsOutOfTheProposal()
    {
        var (world, client, customer) = await SeedAsync("DcExclusions");
        var item = await factory.AddOverdueItemAsync(world.Tenant, customer);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var before = await ProposedGroupsAsync(client, customer);

        using var created = await client.PostAsJsonAsync($"{Root}/exclusions", new { customer_id = customer, type = "dispute", reason = "The goods were damaged", notes = "Claim 17" });
        var exclusion = (await created.ReadJsonAsync()).GetProperty("data");
        var id = exclusion.GetProperty("id").GetGuid();
        var held = await ProposedGroupsAsync(client, customer);
        using var excluded = await client.GetAtAsync($"{Root}/proposals?as_of={AsOf}&customer_id={customer}&include_excluded=true");
        using var active = await reader.GetAtAsync($"{Root}/exclusions?customer_id={customer}&active=true");
        using var all = await reader.GetAtAsync($"{Root}/exclusions");
        using var denied = await member.GetAtAsync($"{Root}/exclusions");

        Assert.Equal(1, before);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal("dispute", exclusion.GetProperty("type").GetString());
        Assert.Equal(0, held);
        var row = (await excluded.ReadJsonAsync()).GetProperty("data").GetProperty("items").EnumerateArray().Single(i => i.GetProperty("receivable_item_id").GetGuid() == item);
        Assert.Equal("excluded", row.GetProperty("status").GetString());
        Assert.Equal("dispute", row.GetProperty("exclusion_reason").GetString());
        Assert.Single((await active.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.NotEmpty((await all.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);

        using var noNote = await client.PostAsJsonAsync($"{Root}/exclusions/{id}/release", new { });
        using var forbidden = await reader.PostAsJsonAsync($"{Root}/exclusions/{id}/release", new { note = "Settled" });
        using var released = await client.PostAsJsonAsync($"{Root}/exclusions/{id}/release", new { note = "The dispute was settled" });
        using var twice = await client.PostAsJsonAsync($"{Root}/exclusions/{id}/release", new { note = "Again" });
        using var missing = await client.PostAsJsonAsync($"{Root}/exclusions/{Guid.NewGuid()}/release", new { note = "Nothing" });
        using var none = await client.GetAtAsync($"{Root}/exclusions?customer_id={customer}&active=true");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, noNote.StatusCode);
        (await noNote.ReadJsonAsync()).AssertErrors("note");
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.OK, released.StatusCode);
        Assert.NotEqual(JsonValueKind.Null, (await released.ReadJsonAsync()).GetProperty("data").GetProperty("released_at").ValueKind);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, twice.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Empty((await none.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(1, await ProposedGroupsAsync(client, customer));
    }

    [Fact]
    public async Task Exclusions_OfOneItem_LeaveTheOtherItemsOfTheCustomerInTheProposal()
    {
        var (world, client, customer) = await SeedAsync("DcExclusionItem");
        var held = await factory.AddOverdueItemAsync(world.Tenant, customer);
        var open = await factory.AddOverdueItemAsync(world.Tenant, customer);

        using var created = await client.PostAsJsonAsync($"{Root}/exclusions", new { customer_id = customer, receivable_item_id = held, type = "legal_hold", reason = "Lawyer asked to wait" });
        using var proposal = await client.GetAtAsync($"{Root}/proposals?as_of={AsOf}&customer_id={customer}&include_excluded=true");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var items = (await proposal.ReadJsonAsync()).GetProperty("data").GetProperty("items").EnumerateArray().ToList();
        Assert.Equal("excluded", items.Single(i => i.GetProperty("receivable_item_id").GetGuid() == held).GetProperty("status").GetString());
        Assert.Equal("proposed", items.Single(i => i.GetProperty("receivable_item_id").GetGuid() == open).GetProperty("status").GetString());
    }

    [Fact]
    public async Task Exclusions_RejectInvalidRequests_AndUnknownRecords()
    {
        var (world, client, customer) = await SeedAsync("DcExclusionInvalid");
        var other = await factory.AddContactAsync(world.Tenant, "Altro cliente", country: "IT");
        var foreignItem = await factory.AddOverdueItemAsync(world.Tenant, other);

        using var empty = await client.PostAsJsonAsync($"{Root}/exclusions", new { });
        using var badType = await client.PostAsJsonAsync($"{Root}/exclusions", new { customer_id = customer, type = "forever", reason = "x" });
        using var unknownCustomer = await client.PostAsJsonAsync($"{Root}/exclusions", new { customer_id = Guid.NewGuid(), type = "manual", reason = "x" });
        using var wrongItem = await client.PostAsJsonAsync($"{Root}/exclusions", new { customer_id = customer, receivable_item_id = foreignItem, type = "manual", reason = "x" });
        using var badFilter = await client.GetAtAsync($"{Root}/exclusions?customer_id=nope&active=maybe");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        (await empty.ReadJsonAsync()).AssertErrors("customer_id", "type", "reason");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badType.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownCustomer.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, wrongItem.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badFilter.StatusCode);
    }

    [Fact]
    public async Task PaymentPlans_AreRecorded_HoldDunning_AndAreClosedOnce()
    {
        var (world, client, customer) = await SeedAsync("DcPlans");
        _ = await factory.AddOverdueItemAsync(world.Tenant, customer);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var plan = new
        {
            customer_id = customer,
            currency = "EUR",
            total_amount = 500,
            start_date = "2025-02-01",
            end_date = "2025-04-01",
            installments = new[] { new { due_date = "2025-03-01", amount = 250 }, new { due_date = "2025-04-01", amount = 250 } },
            notes = "Agreed by phone",
        };

        using var created = await client.PostAsJsonAsync($"{Root}/payment-plans", plan);
        var body = (await created.ReadJsonAsync()).GetProperty("data");
        var id = body.GetProperty("id").GetGuid();
        var held = await ProposedGroupsAsync(client, customer);
        using var excluded = await client.GetAtAsync($"{Root}/proposals?as_of={AsOf}&customer_id={customer}&include_excluded=true");
        using var listed = await reader.GetAtAsync($"{Root}/payment-plans?customer_id={customer}");
        using var denied = await member.GetAtAsync($"{Root}/payment-plans");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal("active", body.GetProperty("status").GetString());
        Assert.Equal(2, body.GetProperty("installments").GetArrayLength());
        Assert.Equal(0, held);
        var reason = (await excluded.ReadJsonAsync()).GetProperty("data").GetProperty("items").EnumerateArray().Single().GetProperty("exclusion_reason").GetString();
        Assert.Equal("payment_plan", reason);
        Assert.Single((await listed.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);

        using var forbidden = await reader.PostAsync($"{Root}/payment-plans/{id}/complete", content: null);
        using var completed = await client.PostAsync($"{Root}/payment-plans/{id}/complete", content: null);
        using var again = await client.PostAsync($"{Root}/payment-plans/{id}/cancel", content: null);
        using var unknownTransition = await client.PostAsync($"{Root}/payment-plans/{id}/explode", content: null);
        using var missing = await client.PostAsync($"{Root}/payment-plans/{Guid.NewGuid()}/default", content: null);

        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.OK, completed.StatusCode);
        Assert.Equal("completed", (await completed.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownTransition.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(1, await ProposedGroupsAsync(client, customer));
    }

    [Fact]
    public async Task PaymentPlans_CanDefaultOrBeCancelled_AndCoverChosenItemsOnly()
    {
        var (world, client, customer) = await SeedAsync("DcPlansClose");
        var covered = await factory.AddOverdueItemAsync(world.Tenant, customer);
        _ = await factory.AddOverdueItemAsync(world.Tenant, customer);

        using var first = await client.PostAsJsonAsync($"{Root}/payment-plans", new { customer_id = customer, currency = "eur", total_amount = 100.5, start_date = "2025-02-01", end_date = "2025-02-01", receivable_item_ids = new[] { covered } });
        using var second = await client.PostAsJsonAsync($"{Root}/payment-plans", new { customer_id = customer, currency = "EUR", total_amount = 10, start_date = "2025-02-01", end_date = "2025-03-01" });
        var firstId = (await first.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetGuid();
        var secondId = (await second.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetGuid();
        using var defaulted = await client.PostAsync($"{Root}/payment-plans/{firstId}/default", content: null);
        using var cancelled = await client.PostAsync($"{Root}/payment-plans/{secondId}/cancel", content: null);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal("EUR", (await first.ReadJsonAsync()).GetProperty("data").GetProperty("currency").GetString());
        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
        Assert.Equal("defaulted", (await defaulted.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal("cancelled", (await cancelled.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
    }

    [Fact]
    public async Task PaymentPlans_RejectInvalidRequests()
    {
        var (_, client, customer) = await SeedAsync("DcPlansInvalid");

        using var empty = await client.PostAsJsonAsync($"{Root}/payment-plans", new { });
        using var badDates = await client.PostAsJsonAsync($"{Root}/payment-plans", new { customer_id = customer, currency = "EUR", total_amount = 100, start_date = "2025-03-01", end_date = "2025-02-01", receivable_item_ids = new[] { "nope" }, installments = new[] { new { due_date = string.Empty, amount = 0 } } });
        using var badSchedule = await client.PostAsJsonAsync($"{Root}/payment-plans", new { customer_id = customer, currency = "EUR", total_amount = 100, start_date = "2025-02-01", end_date = "2025-03-01", installments = new[] { new { due_date = "2025-02-15", amount = 40 }, new { due_date = "2025-03-01", amount = 40 } } });
        using var unknownCustomer = await client.PostAsJsonAsync($"{Root}/payment-plans", new { customer_id = Guid.NewGuid(), currency = "EUR", total_amount = 100, start_date = "2025-02-01", end_date = "2025-03-01" });
        using var wrongTypes = await client.PostAsJsonAsync($"{Root}/payment-plans", new { customer_id = customer, currency = "EUR", total_amount = "lots", start_date = "yesterday", end_date = 5, installments = "none" });
        using var badFilter = await client.GetAtAsync($"{Root}/payment-plans?customer_id=nope");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        (await empty.ReadJsonAsync()).AssertErrors("customer_id", "currency", "total_amount", "start_date", "end_date");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badDates.StatusCode);
        (await badDates.ReadJsonAsync()).AssertErrors("end_date", "receivable_item_ids.0", "installments.0.amount");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badSchedule.StatusCode);
        Assert.Equal("debt_collection_plan_invalid_schedule", (await badSchedule.ReadJsonAsync()).RuleCode());
        Assert.Equal(HttpStatusCode.NotFound, unknownCustomer.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongTypes.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badFilter.StatusCode);
    }

    private static async Task<int> ProposedGroupsAsync(HttpClient client, Guid customer)
    {
        using var response = await client.GetAtAsync($"{Root}/proposals?as_of={AsOf}&customer_id={customer}");
        return (await response.ReadJsonAsync()).GetProperty("data").GetProperty("groups").GetArrayLength();
    }

    private async Task<(PurchasesWorld World, HttpClient Client, Guid Customer)> SeedAsync(string label)
    {
        var world = await factory.SeedPurchasesWorldAsync(label);
        _ = await factory.UseSwissPaymentsAsync(world.Tenant, "IT");
        var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var customer = await factory.AddContactAsync(world.Tenant, "Cliente " + label, country: "IT", configure: c => c.SetChannels(label.ToLowerInvariant() + "@example.test", null));
        return (world, client, customer);
    }
}
