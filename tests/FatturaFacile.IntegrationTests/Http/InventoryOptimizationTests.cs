// <copyright file="InventoryOptimizationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ConsignmentStockTestSupport;
using static FatturaFacile.IntegrationTests.Support.InventoryOptimizationTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// HTTP integration tests of the multi-echelon inventory optimization.
/// </summary>
/// <param name="factory">The API factory.</param>
public sealed class InventoryOptimizationTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    /// <summary>A policy is saved, the parameters are calculated and an excess covers a shortage.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Recalculate_SuggestsAndApprovesATransfer()
    {
        var tenant = await factory.SeedInvoicingWorldAsync("MeioFlow");
        var stock = await factory.SeedStockAsync(tenant.Tenant);
        var branch = await factory.AddConsumingBranchAsync(tenant.Tenant, stock);
        using var client = await factory.CreateBearerClientAsync(tenant.OwnerEmail);

        using var badShares = await client.PutJsonAsync($"{Root}/policies", new { abc_a_pct = 80, abc_b_pct = 15, abc_c_pct = 10 });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badShares.StatusCode);
        using var saved = await client.PutJsonAsync($"{Root}/policies", new { ordering_cost = 50, default_lead_time_days = 10 });
        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        var policies = await DataAsync(client, $"{Root}/policies");
        Assert.Equal(10, policies.GetProperty("default").GetProperty("default_lead_time_days").GetInt32());

        using var recalculated = await client.PostJsonAsync($"{Root}/recalculate", new { });
        Assert.Equal(HttpStatusCode.OK, recalculated.StatusCode);

        _ = await DataAsync(client, $"{Root}/matrix");
        Assert.NotEqual(0, (await DataAsync(client, $"{Root}/matrix/items?warehouse_id={branch}")).GetArrayLength());
        _ = await DataAsync(client, $"{Root}/seasonal-indices?warehouse_id={branch}");
        var parameters = await DataAsync(client, $"{Root}/parameters?warehouse_id={branch}&reorder_status=below_rop");
        Assert.Equal(2, parameters.GetArrayLength());
        _ = await DataAsync(client, $"{Root}/parameters/{parameters[0].Id()}");

        var transfers = await DataAsync(client, $"{Root}/transfers?status=PENDING");
        var transfer = Assert.Single(transfers.EnumerateArray().ToList());
        using var approved = await client.PostJsonAsync($"{Root}/transfers/{transfer.Id()}/approve", new { });
        var data = (await approved.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data");
        Assert.Equal("APPROVED", data.GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("generated_transfer_order_id").ValueKind);
        using var again = await client.PostJsonAsync($"{Root}/transfers/{transfer.Id()}/approve", new { });
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        using var rejectedLate = await client.PostJsonAsync($"{Root}/transfers/{transfer.Id()}/reject", new { reason = "late" });
        Assert.Equal(HttpStatusCode.Conflict, rejectedLate.StatusCode);

        var analytics = await DataAsync(client, $"{Root}/analytics");
        Assert.True(analytics.GetProperty("immobilized_capital").GetDecimal() > 0m);
        var levels = new { service_levels = new Dictionary<string, double> { ["AX"] = 99.5, ["BX"] = 99.5, ["CX"] = 99.5 } };
        using var simulated = await client.PostJsonAsync($"{Root}/simulate", levels);
        Assert.Equal(HttpStatusCode.OK, simulated.StatusCode);
        using var applied = await client.PostJsonAsync($"{Root}/simulate/apply", levels);
        Assert.Equal(HttpStatusCode.OK, applied.StatusCode);
        using var empty = await client.PostJsonAsync($"{Root}/simulate/apply", new { });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);

        var stranger = await factory.SeedInvoicingWorldAsync("MeioStranger");
        using var other = await factory.CreateBearerClientAsync(stranger.OwnerEmail);
        using var hidden = await other.GetAtAsync($"{Root}/parameters/{parameters[0].Id()}");
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
    }

    /// <summary>A rejected transfer goes back to purchase, which becomes a requisition draft once.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Reject_ThenDraftsThePurchase()
    {
        var tenant = await factory.SeedInvoicingWorldAsync("MeioDraft");
        var stock = await factory.SeedStockAsync(tenant.Tenant);
        var branch = await factory.AddConsumingBranchAsync(tenant.Tenant, stock);
        using var client = await factory.CreateBearerClientAsync(tenant.OwnerEmail);
        using var recalculated = await client.PostJsonAsync($"{Root}/recalculate", new { });
        Assert.Equal(HttpStatusCode.OK, recalculated.StatusCode);

        var transfer = Assert.Single((await DataAsync(client, $"{Root}/transfers")).EnumerateArray().ToList());
        using var rejected = await client.PostJsonAsync($"{Root}/transfers/{transfer.Id()}/reject", new { reason = "No truck" });
        Assert.Equal(HttpStatusCode.OK, rejected.StatusCode);

        var parameters = await DataAsync(client, $"{Root}/parameters?warehouse_id={branch}&suggested_action=EXTERNAL_PO");
        var ids = parameters.EnumerateArray().Where(p => p.GetProperty("suggested_po_qty").GetDecimal() > 0m).Select(p => p.Id()).ToArray();
        Assert.Equal(2, ids.Length);
        var draft = await PostCreatedAsync(client, $"{Root}/purchase-drafts", new { calculation_ids = ids });
        Assert.Equal(2, draft.GetProperty("lines").GetInt32());
        using var twice = await client.PostJsonAsync($"{Root}/purchase-drafts", new { calculation_ids = ids });
        Assert.Equal(HttpStatusCode.Conflict, twice.StatusCode);
        using var unknown = await client.PostJsonAsync($"{Root}/purchase-drafts", new { calculation_ids = new[] { Guid.NewGuid() } });
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(2, (await DataAsync(client, $"{Root}/purchase-drafts")).GetArrayLength());
    }

    /// <summary>A consortium takes in a second company only with its consent, orders and charges the demand.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Consortium_RunsFromInvitationToStatements()
    {
        var coordinator = await factory.SeedInvoicingWorldAsync("MeioLead");
        var partner = await factory.SeedInvoicingWorldAsync("MeioPartner");
        var stock = await factory.SeedStockAsync(coordinator.Tenant);
        _ = await factory.AddConsumingBranchAsync(coordinator.Tenant, stock);
        using var client = await factory.CreateBearerClientAsync(coordinator.OwnerEmail);
        using var other = await factory.CreateBearerClientAsync(partner.OwnerEmail);
        using var recalculated = await client.PostJsonAsync($"{Root}/recalculate", new { });
        Assert.Equal(HttpStatusCode.OK, recalculated.StatusCode);

        var consortium = await PostCreatedAsync(client, $"{Root}/consortia", new { code = "BUY-1", name = "Buying group", currency = "EUR" });
        var root = $"{Root}/consortia/{consortium.Id()}";
        using var duplicate = await client.PostJsonAsync($"{Root}/consortia", new { code = "BUY-1", name = "Again" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        using var renamed = await client.PutJsonAsync(root, new { name = "Buying group north" });
        Assert.Equal(HttpStatusCode.OK, renamed.StatusCode);
        using var breaks = await client.PutJsonAsync($"{root}/price-breaks", new { breaks = new[] { new { min_quantity = 1, unit_price = 1 } } });
        Assert.Equal(HttpStatusCode.OK, breaks.StatusCode);

        var member = await PostCreatedAsync(client, $"{root}/members", new { member_tenant_id = partner.Tenant });
        using var shared = await client.PutJsonAsync($"{root}/members/{member.Id()}", new { share_pct = 40 });
        Assert.Equal(HttpStatusCode.OK, shared.StatusCode);
        var invitation = Assert.Single((await DataAsync(other, $"{Root}/consortium-invitations")).EnumerateArray().ToList());
        using var accepted = await other.PostJsonAsync($"{Root}/consortium-invitations/{invitation.Id()}/respond", new { decision = "accept" });
        var answer = (await accepted.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data");
        Assert.Equal("ACCEPTED", answer.GetProperty("status").GetString());
        using var repeated = await other.PostJsonAsync($"{Root}/consortium-invitations/{invitation.Id()}/respond", new { decision = "accept" });
        Assert.Equal(HttpStatusCode.Conflict, repeated.StatusCode);
        using var foreignRead = await other.GetAtAsync(root);
        Assert.Equal(HttpStatusCode.NotFound, foreignRead.StatusCode);

        var run = await PostCreatedAsync(client, $"{root}/runs", new { });
        Assert.Equal(1, run.GetProperty("items_count").GetInt32());
        Assert.True(run.GetProperty("savings_amount").GetDecimal() > 0m);
        var runRoot = $"{Root}/consortium-runs/{run.Id()}";
        using var early = await client.PostJsonAsync($"{runRoot}/order", new { });
        Assert.Equal(HttpStatusCode.Conflict, early.StatusCode);
        using var approved = await client.PostJsonAsync($"{runRoot}/approve", new { });
        Assert.Equal(HttpStatusCode.OK, approved.StatusCode);
        using var ordered = await client.PostJsonAsync($"{runRoot}/order", new { });
        var order = (await ordered.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data");
        Assert.NotEqual(JsonValueKind.Null, order.GetProperty("purchase_requisition_id").ValueKind);
        using var cancelled = await client.PostJsonAsync($"{runRoot}/cancel", new { });
        Assert.Equal(HttpStatusCode.Conflict, cancelled.StatusCode);

        Assert.Equal(1, (await DataAsync(client, $"{root}/runs")).GetArrayLength());
        Assert.Equal(1, (await DataAsync(client, $"{runRoot}/statements")).GetArrayLength());
        Assert.Equal(1, (await DataAsync(client, $"{Root}/consortium-statements")).GetArrayLength());
        Assert.Equal(0, (await DataAsync(other, $"{Root}/consortium-statements")).GetArrayLength());
        Assert.Equal(2, (await DataAsync(client, root)).GetProperty("members").GetArrayLength());
        Assert.Equal(1, (await DataAsync(client, $"{Root}/consortia")).GetArrayLength());

        using var withdrawn = await other.PostJsonAsync($"{Root}/consortium-invitations/{invitation.Id()}/respond", new { decision = "withdraw" });
        Assert.Equal(HttpStatusCode.OK, withdrawn.StatusCode);
        using var removed = await client.DeleteAsync(new Uri($"{root}/members/{member.Id()}", UriKind.Relative));
        Assert.Equal(HttpStatusCode.OK, removed.StatusCode);
    }
}
