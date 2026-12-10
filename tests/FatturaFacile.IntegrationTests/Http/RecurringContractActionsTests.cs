// <copyright file="RecurringContractActionsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The lifecycle actions and the indexation of the recurring contracts: activate, suspend, cancel, renew and apply-indexation.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class RecurringContractActionsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/recurring-contracts";
    private const string Rates = "/api/v1/price-indices";
    private const string Contacts = "/api/v1/crm/contacts";

    [Fact]
    public async Task Lifecycle_MovesTheContractThroughItsStates()
    {
        var world = await factory.SeedInvoicingWorldAsync("RcaLifecycle");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await CreateAsync(client, await CustomerAsync(client));

        using var activated = await client.PostAsJsonAsync($"{Root}/{id}/activate", new { });
        using var suspended = await client.PostAsJsonAsync($"{Root}/{id}/suspend", new { });
        using var cancelled = await client.PostAsJsonAsync($"{Root}/{id}/cancel", new { cancellation_reason = "Customer left" });
        using var shown = await client.GetAtAsync($"{Root}/{id}");

        Assert.Equal(HttpStatusCode.OK, activated.StatusCode);
        Assert.Equal("active", (await DataAsync(activated)).GetProperty("status").GetString());
        Assert.Equal("suspended", (await DataAsync(suspended)).GetProperty("status").GetString());
        var cancelledData = await DataAsync(cancelled);
        Assert.Equal("cancelled", cancelledData.GetProperty("status").GetString());
        Assert.Equal("Customer left", cancelledData.GetProperty("cancellation_reason").GetString());
        Assert.NotEqual(JsonValueKind.Null, cancelledData.GetProperty("cancelled_at").ValueKind);
        Assert.Equal(1, cancelledData.GetProperty("lines").GetArrayLength());
        Assert.False(cancelledData.TryGetProperty("indexation_logs", out _));
        Assert.Equal("Customer left", (await DataAsync(shown)).GetProperty("cancellation_reason").GetString());
    }

    [Fact]
    public async Task Cancel_WithoutABody_StoresNoReason()
    {
        var world = await factory.SeedInvoicingWorldAsync("RcaCancelEmpty");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await CreateAsync(client, await CustomerAsync(client));

        using var response = await client.PostAsync($"{Root}/{id}/cancel", content: null);
        var data = await DataAsync(response);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("cancelled", data.GetProperty("status").GetString());
        Assert.Equal(JsonValueKind.Null, data.GetProperty("cancellation_reason").ValueKind);
    }

    [Fact]
    public async Task Renew_ExtendsTheEnd_ByTheMonthsOfTheRequestOrTheContract()
    {
        var world = await factory.SeedInvoicingWorldAsync("RcaRenew");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var customer = await CustomerAsync(client);
        var explicitMonths = await CreateAsync(client, customer, tweak: body =>
        {
            body["status"] = "expired";
            body["end_date"] = "2026-01-31";
        });
        var contractMonths = await CreateAsync(client, customer, tweak: body =>
        {
            body["end_date"] = "2026-12-31";
            body["auto_renew"] = true;
            body["renewal_period_months"] = 6;
        });
        var evergreen = await CreateAsync(client, customer);

        using var first = await client.PostAsJsonAsync($"{Root}/{explicitMonths}/renew", new { renewal_months = 1 });
        using var second = await client.PostAsync($"{Root}/{contractMonths}/renew", content: null);
        using var third = await client.PostAsJsonAsync($"{Root}/{evergreen}/renew", new { });

        var firstData = await DataAsync(first);
        Assert.Equal("2026-02-28", firstData.GetProperty("end_date").GetString());
        Assert.Equal("active", firstData.GetProperty("status").GetString());
        Assert.Equal("2027-06-30", (await DataAsync(second)).GetProperty("end_date").GetString());
        var evergreenData = await DataAsync(third);
        Assert.NotEqual(JsonValueKind.Null, evergreenData.GetProperty("end_date").ValueKind);
        Assert.Equal("active", evergreenData.GetProperty("status").GetString());
    }

    [Fact]
    public async Task Actions_ValidateTheirBodies_AndFindTheContract()
    {
        var world = await factory.SeedInvoicingWorldAsync("RcaErrors");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await CreateAsync(client, await CustomerAsync(client));
        var missing = Guid.NewGuid();

        using var longReason = await client.PostAsJsonAsync($"{Root}/{id}/cancel", new { cancellation_reason = new string('x', 501) });
        using var badReason = await client.PostAsJsonAsync($"{Root}/{id}/cancel", new { cancellation_reason = 5 });
        using var zeroMonths = await client.PostAsJsonAsync($"{Root}/{id}/renew", new { renewal_months = 0 });
        using var textMonths = await client.PostAsJsonAsync($"{Root}/{id}/renew", new { renewal_months = "many" });
        var notFound = new[]
        {
            await client.PostAsJsonAsync($"{Root}/{missing}/activate", new { }),
            await client.PostAsJsonAsync($"{Root}/{missing}/suspend", new { }),
            await client.PostAsJsonAsync($"{Root}/{missing}/cancel", new { }),
            await client.PostAsJsonAsync($"{Root}/{missing}/renew", new { }),
            await client.PostAsJsonAsync($"{Root}/{missing}/bill-now", new { }),
        };

        Assert.Equal(HttpStatusCode.UnprocessableEntity, longReason.StatusCode);
        Assert.True((await longReason.ReadJsonAsync()).HasError("cancellation_reason"));
        Assert.True((await badReason.ReadJsonAsync()).HasError("cancellation_reason"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, zeroMonths.StatusCode);
        Assert.True((await zeroMonths.ReadJsonAsync()).HasError("renewal_months"));
        Assert.True((await textMonths.ReadJsonAsync()).HasError("renewal_months"));
        Assert.All(notFound, r => Assert.Equal(HttpStatusCode.NotFound, r.StatusCode));
        foreach (var response in notFound)
        {
            response.Dispose();
        }
    }

    [Fact]
    public async Task Activate_WithAnIdempotencyKey_RepeatsTheSameAnswer()
    {
        var world = await factory.SeedInvoicingWorldAsync("RcaIdem");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await CreateAsync(client, await CustomerAsync(client));
        var key = "rca-" + Guid.NewGuid().ToString("N");

        using var first = await client.PostIdempotentAsync($"{Root}/{id}/activate", new { }, key);
        using var replay = await client.PostIdempotentAsync($"{Root}/{id}/activate", new { }, key);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, replay.StatusCode);
        Assert.Equal((await DataAsync(first)).Id(), (await DataAsync(replay)).Id());
    }

    [Fact]
    public async Task ApplyIndexation_RepricesTheLines_MovesTheClauseAndLogsTheChange()
    {
        var world = await factory.SeedInvoicingWorldAsync("RcaIndex");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await CreateAsync(client, await CustomerAsync(client), tweak: body =>
        {
            body["lines"] = new[] { Line("Support", 1m, 100m, 0m), Line("Hosting", 2m, 50m, 7.7m) };
            body["indexation_clause"] = new { index_type = "istat_foi", base_index_value = 100, base_index_period = "2026-01", next_adjustment_date = "2027-01-01", cap_percent = 5 };
        });
        var rate = await RateAsync(client, "istat_foi", "2026-12", 103m);
        var bigger = await RateAsync(client, "istat_foi", "2027-12", 120m);

        using var first = await client.PostAsJsonAsync($"{Root}/{id}/apply-indexation", new { price_index_rate_id = rate });
        var log = await DataAsync(first);
        using var afterFirst = await client.GetAtAsync($"{Root}/{id}");
        using var second = await client.PostAsJsonAsync($"{Root}/{id}/apply-indexation", new { price_index_rate_id = bigger });
        var capped = await DataAsync(second);
        using var afterSecond = await client.GetAtAsync($"{Root}/{id}");

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(id, log.GetProperty("recurring_contract_id").GetString());
        Assert.Equal("2026-01", log.GetProperty("period_from").GetString());
        Assert.Equal("2026-12", log.GetProperty("period_to").GetString());
        Assert.Equal("100.0000", log.GetProperty("old_index_value").GetString());
        Assert.Equal("103.0000", log.GetProperty("new_index_value").GetString());
        Assert.Equal("3.0000", log.GetProperty("raw_delta_percent").GetString());
        Assert.Equal("3.0000", log.GetProperty("applied_delta_percent").GetString());
        Assert.Equal("207.7000", log.GetProperty("old_recurring_total").GetString());
        Assert.Equal("213.9310", log.GetProperty("new_recurring_total").GetString());
        Assert.NotEqual(JsonValueKind.Null, log.GetProperty("applied_by_user_id").ValueKind);
        var shown = await DataAsync(afterFirst);
        Assert.Equal(["103.0000", "51.5000"], shown.GetProperty("lines").EnumerateArray().Select(l => l.GetProperty("unit_price").GetString()!));
        var clause = shown.GetProperty("indexation_clause");
        Assert.Equal("103.0000", clause.GetProperty("base_index_value").GetString());
        Assert.Equal("2026-12", clause.GetProperty("base_index_period").GetString());
        Assert.Equal("2028-01-01", clause.GetProperty("next_adjustment_date").GetString());
        Assert.NotEqual(JsonValueKind.Null, clause.GetProperty("last_adjusted_at").ValueKind);
        Assert.Equal(1, shown.GetProperty("indexation_logs").GetArrayLength());

        Assert.Equal("16.5048", capped.GetProperty("raw_delta_percent").GetString());
        Assert.Equal("5.0000", capped.GetProperty("applied_delta_percent").GetString());
        Assert.Equal(2, (await DataAsync(afterSecond)).GetProperty("indexation_logs").GetArrayLength());
    }

    [Fact]
    public async Task ApplyIndexation_RefusesWhatCannotBeApplied()
    {
        var world = await factory.SeedInvoicingWorldAsync("RcaIndexErrors");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var customer = await CustomerAsync(client);
        var withClause = await CreateAsync(client, customer, tweak: body =>
            body["indexation_clause"] = new { index_type = "istat_foi", base_index_value = 100, base_index_period = "2026-01", next_adjustment_date = "2027-01-01" });
        var withoutClause = await CreateAsync(client, customer);
        var foi = await RateAsync(client, "istat_foi", "2026-12", 103m);
        var ipc = await RateAsync(client, "swiss_ipc", "2026-12", 103m);

        using var noBody = await client.PostAsync($"{Root}/{withClause}/apply-indexation", content: null);
        using var unknownRate = await client.PostAsJsonAsync($"{Root}/{withClause}/apply-indexation", new { price_index_rate_id = Guid.NewGuid() });
        using var badRate = await client.PostAsJsonAsync($"{Root}/{withClause}/apply-indexation", new { price_index_rate_id = "nope" });
        using var mismatch = await client.PostAsJsonAsync($"{Root}/{withClause}/apply-indexation", new { price_index_rate_id = ipc });
        using var noClause = await client.PostAsJsonAsync($"{Root}/{withoutClause}/apply-indexation", new { price_index_rate_id = foi });
        using var missing = await client.PostAsJsonAsync($"{Root}/{Guid.NewGuid()}/apply-indexation", new { price_index_rate_id = foi });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, noBody.StatusCode);
        Assert.True((await noBody.ReadJsonAsync()).HasError("price_index_rate_id"));
        Assert.True((await unknownRate.ReadJsonAsync()).HasError("price_index_rate_id"));
        Assert.True((await badRate.ReadJsonAsync()).HasError("price_index_rate_id"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, mismatch.StatusCode);
        Assert.True((await mismatch.ReadJsonAsync()).HasError("price_index_rate_id"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noClause.StatusCode);
        Assert.True((await noClause.ReadJsonAsync()).HasError("indexation_clause"));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Actions_AreGuardedByModuleTenantAndAuthentication()
    {
        var world = await factory.SeedInvoicingWorldAsync("RcaAccess");
        var other = await factory.SeedInvoicingWorldAsync("RcaAccessOther");
        var (_, blockedEmail) = await factory.AddMemberAsync(world.Tenant, "RcaBlocked", TenantRoles.Member, "deny:invoicing");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var blocked = await factory.CreateBearerClientAsync(blockedEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var id = await CreateAsync(owner, await CustomerAsync(owner));
        var rate = await RateAsync(owner, "istat_foi", "2026-12", 103m);
        var actions = new[] { "activate", "suspend", "cancel", "renew", "apply-indexation", "bill-now" };

        var forbidden = new List<HttpResponseMessage>();
        var hidden = new List<HttpResponseMessage>();
        var unauthorized = new List<HttpResponseMessage>();
        foreach (var action in actions)
        {
            var body = new { price_index_rate_id = rate };
            forbidden.Add(await reader.PostAsJsonAsync($"{Root}/{id}/{action}", body));
            forbidden.Add(await blocked.PostAsJsonAsync($"{Root}/{id}/{action}", body));
            hidden.Add(await stranger.PostAsJsonAsync($"{Root}/{id}/{action}", body));
            unauthorized.Add(await anonymous.PostAsJsonAsync($"{Root}/{id}/{action}", body));
        }

        Assert.All(forbidden, r => Assert.Equal(HttpStatusCode.Forbidden, r.StatusCode));
        Assert.All(hidden, r => Assert.NotEqual(HttpStatusCode.OK, r.StatusCode));
        Assert.All(unauthorized, r => Assert.Equal(HttpStatusCode.Unauthorized, r.StatusCode));
        using var unchanged = await owner.GetAtAsync($"{Root}/{id}");
        Assert.Equal("draft", (await DataAsync(unchanged)).GetProperty("status").GetString());
        foreach (var response in forbidden.Concat(hidden).Concat(unauthorized))
        {
            response.Dispose();
        }
    }

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response) => (await response.ReadJsonAsync()).GetProperty("data");

    private static async Task<string> CustomerAsync(HttpClient client)
    {
        var contact = await client.CreateAsync(Contacts, new { type = "customer", company_name = "Acme " + Guid.NewGuid().ToString("N")[..6], country = "CH" });
        return contact.Id();
    }

    private static async Task<string> RateAsync(HttpClient client, string type, string period, decimal value)
    {
        using var response = await client.PostAsJsonAsync(Rates, new { index_type = type, period, index_value = value });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await DataAsync(response)).Id();
    }

    private static object Line(string description, decimal quantity, decimal price, decimal tax) =>
        new { description, quantity, unit_price = price, tax_rate = tax };

    private static async Task<string> CreateAsync(HttpClient client, string customer, Action<Dictionary<string, object?>>? tweak = null)
    {
        var body = new Dictionary<string, object?>
        {
            ["customer_id"] = customer,
            ["title"] = "Maintenance " + Guid.NewGuid().ToString("N")[..6],
            ["contract_type"] = "maintenance",
            ["start_date"] = "2026-01-01",
            ["billing_frequency"] = "monthly",
            ["billing_timing"] = "in_advance",
            ["currency"] = "EUR",
            ["lines"] = new[] { Line("Support", 2m, 100m, 22m) },
        };
        tweak?.Invoke(body);
        using var response = await client.PostAsJsonAsync(Root, body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await DataAsync(response)).Id();
    }
}
