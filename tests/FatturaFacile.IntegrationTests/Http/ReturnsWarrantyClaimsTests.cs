// <copyright file="ReturnsWarrantyClaimsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ReturnsTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The warranty claims: opening, validity against the warranty, decision, resolution, the link to a return authorisation, access and
/// company isolation.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class ReturnsWarrantyClaimsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Claims = Root + "/claims";

    [Fact]
    public async Task Claim_IsOpenedShownListedAndDecided()
    {
        var world = await factory.SeedReturnsWorldAsync("ClaimFlow");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var warranty = await client.RegisterWarrantyAsync(world, "SN-CLAIM", Today.AddDays(-10), Today.AddDays(20));

        using var created = await client.PostAsJsonAsync(Claims, new { warranty_id = warranty, description = "Dead on arrival" });
        var data = (await created.ReadJsonAsync()).GetProperty("data");
        var id = data.Id();
        using var second = await client.PostAsJsonAsync(Claims, new { warranty_id = warranty, description = "Fan noise", claim_date = Day(Today.AddDays(-1)) });
        var secondData = (await second.ReadJsonAsync()).GetProperty("data");
        using var shown = await client.GetAtAsync($"{Claims}/{id}");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.NotNull(created.Headers.Location);
        Assert.Equal((Claim(1), warranty, "SN-CLAIM", "open", true, "Dead on arrival"), (data.GetProperty("claim_number").GetString(), data.GetProperty("warranty_id").GetString(), data.GetProperty("serial_number").GetString(), data.GetProperty("status").GetString(), data.GetProperty("is_valid").GetBoolean(), data.GetProperty("description").GetString()));
        Assert.Equal((Day(Today), JsonValueKind.Null, JsonValueKind.Null, JsonValueKind.Null), (data.GetProperty("claim_date").GetString(), data.GetProperty("rma_id").ValueKind, data.GetProperty("decided_at").ValueKind, data.GetProperty("resolved_at").ValueKind));
        Assert.Equal((Claim(2), Day(Today.AddDays(-1))), (secondData.GetProperty("claim_number").GetString(), secondData.GetProperty("claim_date").GetString()));
        Assert.Equal((HttpStatusCode.OK, id), (shown.StatusCode, (await shown.ReadJsonAsync()).GetProperty("data").Id()));

        async Task<JsonElement> ListAsync(string query)
        {
            using var response = await client.GetAtAsync(Claims + query);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            return (await response.ReadJsonAsync()).Clone();
        }

        var accepted = await client.DoClaimAsync(id, "accept", new { notes = "Replace the unit" });
        var rejectedId = secondData.Id();
        var rejected = await client.DoClaimAsync(rejectedId, "reject", new { reason = "Misuse" });
        var resolved = await client.DoClaimAsync(id, "resolve", new { });

        Assert.Equal(("accepted", "Replace the unit"), (accepted.GetProperty("status").GetString(), accepted.GetProperty("decision_notes").GetString()));
        Assert.NotEqual(JsonValueKind.Null, accepted.GetProperty("decided_at").ValueKind);
        Assert.Equal(("rejected", "Misuse"), (rejected.GetProperty("status").GetString(), rejected.GetProperty("decision_notes").GetString()));
        Assert.Equal("resolved", resolved.GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null, resolved.GetProperty("resolved_at").ValueKind);

        var totals = new List<int>();
        foreach (var query in new[] { string.Empty, "?status=resolved", "?status=rejected", "?status=open", $"?warranty_id={warranty}", $"?warranty_id={Guid.NewGuid()}", $"?rma_id={Guid.NewGuid()}" })
        {
            totals.Add((await ListAsync(query)).GetProperty("meta").GetProperty("total").GetInt32());
        }

        Assert.Equal([2, 1, 1, 0, 2, 0, 0], totals);
        var sorted = await ListAsync("?sort_by=claim_number&sort_dir=asc");
        Assert.Equal([Claim(1), Claim(2)], [.. sorted.GetProperty("data").EnumerateArray().Select(c => c.GetProperty("claim_number").GetString()!)]);
    }

    [Fact]
    public async Task Claim_FollowsItsStatusRules()
    {
        var world = await factory.SeedReturnsWorldAsync("ClaimRules");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var warranty = await client.RegisterWarrantyAsync(world, "SN-RULES", Today.AddDays(-10), Today.AddDays(20));
        var claim = (await client.OpenClaimAsync(new { warranty_id = warranty, description = "Broken" })).Id();

        using var resolveEarly = await client.PostAsJsonAsync($"{Claims}/{claim}/resolve", new { });
        using var noReason = await client.PostAsJsonAsync($"{Claims}/{claim}/reject", new { });
        using var longNotes = await client.PostAsJsonAsync($"{Claims}/{claim}/accept", new { notes = new string('n', 2001) });
        using var badOverride = await client.PostAsJsonAsync($"{Claims}/{claim}/accept", new { override_validity = "yes" });
        _ = await client.DoClaimAsync(claim, "accept", new { });
        using var acceptAgain = await client.PostAsJsonAsync($"{Claims}/{claim}/accept", new { });
        using var rejectAccepted = await client.PostAsJsonAsync($"{Claims}/{claim}/reject", new { reason = "Late" });
        _ = await client.DoClaimAsync(claim, "resolve", new { });
        using var resolveAgain = await client.PostAsJsonAsync($"{Claims}/{claim}/resolve", new { });
        using var missing = await client.GetAtAsync($"{Claims}/{Guid.NewGuid()}");
        using var missingAccept = await client.PostAsJsonAsync($"{Claims}/{Guid.NewGuid()}/accept", new { });

        Assert.Equal((HttpStatusCode.UnprocessableEntity, "status", "claim_status_expected"), (resolveEarly.StatusCode, await resolveEarly.ErrorKeyListAsync(), await resolveEarly.ProblemCodeAsync()));
        Assert.Equal(["reason"], await noReason.ErrorKeysAsync());
        Assert.Equal(["notes"], await longNotes.ErrorKeysAsync());
        Assert.Equal(["override_validity"], await badOverride.ErrorKeysAsync());
        Assert.Equal(["status"], await acceptAgain.ErrorKeysAsync());
        Assert.Equal(["status"], await rejectAccepted.ErrorKeysAsync());
        Assert.Equal(["status"], await resolveAgain.ErrorKeysAsync());
        Assert.Equal((HttpStatusCode.NotFound, "claim_not_found", HttpStatusCode.NotFound), (missing.StatusCode, await missing.ProblemCodeAsync(), missingAccept.StatusCode));
    }

    [Fact]
    public async Task Claim_IsValidatedWhenOpened()
    {
        var world = await factory.SeedReturnsWorldAsync("ClaimValidate");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var warranty = await client.RegisterWarrantyAsync(world, "SN-VALID", Today.AddDays(-10), Today.AddDays(20));

        using var empty = await client.PostAsJsonAsync(Claims, new { });
        using var badTypes = await client.PostAsJsonAsync(Claims, new { warranty_id = "x", rma_id = 3, claim_date = "tomorrow", description = 5 });
        using var longDescription = await client.PostAsJsonAsync(Claims, new { warranty_id = warranty, description = new string('d', 4001) });
        using var unknownWarranty = await client.PostAsJsonAsync(Claims, new { warranty_id = Guid.NewGuid(), description = "x" });
        using var unknownRma = await client.PostAsJsonAsync(Claims, new { warranty_id = warranty, rma_id = Guid.NewGuid(), description = "x" });
        using var badFilter = await client.GetAtAsync(Claims + "?status=gone&warranty_id=x&rma_id=y");

        Assert.Equal(["description", "warranty_id"], await empty.ErrorKeysAsync());
        Assert.Equal(["claim_date", "description", "rma_id", "warranty_id"], await badTypes.ErrorKeysAsync());
        Assert.Equal(["description"], await longDescription.ErrorKeysAsync());
        Assert.Equal((HttpStatusCode.UnprocessableEntity, "warranty_id", "claim_warranty_unknown"), (unknownWarranty.StatusCode, await unknownWarranty.ErrorKeyListAsync(), await unknownWarranty.ProblemCodeAsync()));
        Assert.Equal(("rma_id", "claim_rma_mismatch"), (await unknownRma.ErrorKeyListAsync(), await unknownRma.ProblemCodeAsync()));
        Assert.Equal(["rma_id", "status", "warranty_id"], await badFilter.ErrorKeysAsync());
    }

    [Fact]
    public async Task Claim_OutsideTheWarranty_NeedsAnOverrideFromAnApprover()
    {
        var world = await factory.SeedReturnsWorldAsync("ClaimOverride");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var expired = await client.RegisterWarrantyAsync(world, "SN-OLD", Today.AddDays(-60), Today.AddDays(-30));

        var data = await client.OpenClaimAsync(new { warranty_id = expired, description = "Late claim" });
        var id = data.Id();
        using var refused = await client.PostAsJsonAsync($"{Claims}/{id}/accept", new { });
        using var explicitNo = await client.PostAsJsonAsync($"{Claims}/{id}/accept", new { override_validity = false });
        var accepted = await client.DoClaimAsync(id, "accept", new { override_validity = true, notes = "Goodwill" });

        Assert.Equal((false, "expired"), (data.GetProperty("is_valid").GetBoolean(), data.GetProperty("validity_note").GetString()));
        Assert.Equal((HttpStatusCode.UnprocessableEntity, "status", "claim_not_valid"), (refused.StatusCode, await refused.ErrorKeyListAsync(), await refused.ProblemCodeAsync()));
        Assert.Equal(["status"], await explicitNo.ErrorKeysAsync());
        Assert.Equal(("accepted", false, "Goodwill"), (accepted.GetProperty("status").GetString(), accepted.GetProperty("is_valid").GetBoolean(), accepted.GetProperty("decision_notes").GetString()));
    }

    [Fact]
    public async Task Claim_OfAnRma_IsResolvedWithTheReturnAndCountedInTheSummary()
    {
        var world = await factory.SeedReturnsWorldAsync("ClaimRma");
        _ = await factory.AddWarehouseAsync(world.Tenant, "Main", primary: true);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var warranty = await client.RegisterWarrantyAsync(world, "SN-RMA", Today.AddDays(-10), Today.AddDays(20));
        var sale = await client.SellAsync(world, 3);
        var rma = await client.RequestRmaAsync(world, sale, 1m, "defective");
        var other = await client.RegisterWarrantyAsync(world, "SN-OTHER", Today.AddDays(-10), Today.AddDays(20));

        var linked = await client.OpenClaimAsync(new { warranty_id = warranty, rma_id = rma.Id(), description = "Router broken" });
        _ = await client.OpenClaimAsync(new { warranty_id = other, description = "Still open" });
        var accepted = await client.DoClaimAsync(linked.Id(), "accept", new { });
        using var summaryBefore = await client.GetAtAsync(Root + "/summary");
        var before = (await summaryBefore.ReadJsonAsync()).GetProperty("data").GetProperty("totals").GetProperty("open_warranty_claims").GetInt32();

        _ = await client.DoAsync(rma.Id(), "approve", new { });
        var received = await client.DoAsync(rma.Id(), "receive", new { });
        _ = await client.DoAsync(rma.Id(), "inspect", new { lines = new[] { new { id = received.GetProperty("lines")[0].Id(), disposition = "scrap" } } });
        _ = await client.DoAsync(rma.Id(), "resolve", new { resolution_type = "repair" });
        using var after = await client.GetAtAsync($"{Claims}/{linked.Id()}");
        using var list = await client.GetAtAsync($"{Claims}?rma_id={rma.Id()}");

        Assert.Equal((rma.Id(), "accepted"), (linked.GetProperty("rma_id").GetString(), accepted.GetProperty("status").GetString()));
        Assert.Equal(1, before);
        Assert.Equal(("resolved", 1), ((await after.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString(), (await list.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32()));
    }

    [Fact]
    public async Task Claim_AnRmaOfAnotherCustomer_IsRefused()
    {
        var world = await factory.SeedReturnsWorldAsync("ClaimOtherRma");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var warranty = await client.RegisterWarrantyAsync(world, "SN-OTHER-RMA", Today.AddDays(-10), Today.AddDays(20));
        var (order, item) = await factory.AddSalesOrderAsync(world, world.OtherCustomer, 5, confirmed: true);
        using var rma = await client.PostAsJsonAsync(Root + "/rmas", new { contact_id = world.OtherCustomer, sales_order_id = order, reason_code = "wrong_item", lines = new[] { new { sales_order_item_id = item, quantity = 1 } } });
        var rmaId = (await rma.ReadJsonAsync()).GetProperty("data").Id();

        using var refused = await client.PostAsJsonAsync(Claims, new { warranty_id = warranty, rma_id = rmaId, description = "Mismatch" });

        Assert.Equal((HttpStatusCode.UnprocessableEntity, "rma_id"), (refused.StatusCode, await refused.ErrorKeyListAsync()));
    }

    [Fact]
    public async Task Claim_IsDecidedOnlyByAnApprover()
    {
        var world = await factory.SeedReturnsWorldAsync("ClaimApprover");
        var requester = await factory.AddRequesterAsync(world);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(requester);
        var warranty = await owner.RegisterWarrantyAsync(world, "SN-APP", Today.AddDays(-10), Today.AddDays(20));

        var own = await member.OpenClaimAsync(new { warranty_id = warranty, description = "Mine" });
        using var accept = await member.PostAsJsonAsync($"{Claims}/{own.Id()}/accept", new { });
        using var reject = await member.PostAsJsonAsync($"{Claims}/{own.Id()}/reject", new { reason = "No" });
        var accepted = await owner.DoClaimAsync(own.Id(), "accept", new { });
        var resolved = await member.DoClaimAsync(own.Id(), "resolve", new { });

        Assert.Equal((HttpStatusCode.Forbidden, HttpStatusCode.Forbidden), (accept.StatusCode, reject.StatusCode));
        Assert.Equal(("accepted", "resolved"), (accepted.GetProperty("status").GetString(), resolved.GetProperty("status").GetString()));
    }

    [Fact]
    public async Task Claim_ReadsAndWritesOnlyWithTheModuleAccess()
    {
        var world = await factory.SeedReturnsWorldAsync("ClaimAccess");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        var warranty = await owner.RegisterWarrantyAsync(world, "SN-ACCESS", Today.AddDays(-10), Today.AddDays(20));
        var id = (await owner.OpenClaimAsync(new { warranty_id = warranty, description = "Access" })).Id();

        async Task<HttpStatusCode[]> TryAsync(HttpClient client)
        {
            using var list = await client.GetAtAsync(Claims);
            using var show = await client.GetAtAsync($"{Claims}/{id}");
            using var store = await client.PostAsJsonAsync(Claims, new { warranty_id = warranty, description = "x" });
            using var accept = await client.PostAsJsonAsync($"{Claims}/{id}/accept", new { });
            using var reject = await client.PostAsJsonAsync($"{Claims}/{id}/reject", new { reason = "x" });
            using var resolve = await client.PostAsJsonAsync($"{Claims}/{id}/resolve", new { });
            return [list.StatusCode, show.StatusCode, store.StatusCode, accept.StatusCode, reject.StatusCode, resolve.StatusCode];
        }

        const HttpStatusCode forbidden = HttpStatusCode.Forbidden;
        Assert.Equal([HttpStatusCode.OK, HttpStatusCode.OK, forbidden, forbidden, forbidden, forbidden], await TryAsync(reader));
        Assert.Equal(Enumerable.Repeat(forbidden, 6), await TryAsync(denied));
    }

    [Fact]
    public async Task Claim_OfAnotherCompanyIsInvisible()
    {
        var world = await factory.SeedReturnsWorldAsync("ClaimTenantA");
        var other = await factory.SeedReturnsWorldAsync("ClaimTenantB");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var warranty = await client.RegisterWarrantyAsync(world, "SN-TENANT", Today.AddDays(-10), Today.AddDays(20));
        var id = (await client.OpenClaimAsync(new { warranty_id = warranty, description = "Mine" })).Id();

        using var show = await foreign.GetAtAsync($"{Claims}/{id}");
        using var list = await foreign.GetAtAsync(Claims);
        using var accept = await foreign.PostAsJsonAsync($"{Claims}/{id}/accept", new { });
        using var store = await foreign.PostAsJsonAsync(Claims, new { warranty_id = warranty, description = "Theirs" });

        Assert.Equal((HttpStatusCode.NotFound, 0, HttpStatusCode.NotFound), (show.StatusCode, (await list.ReadJsonAsync()).GetProperty("data").GetArrayLength(), accept.StatusCode));
        Assert.Equal((HttpStatusCode.UnprocessableEntity, "warranty_id"), (store.StatusCode, await store.ErrorKeyListAsync()));
    }

    private static string Claim(int sequence) => string.Create(CultureInfo.InvariantCulture, $"CLM-{Today.Year}-{sequence:0000}");
}
