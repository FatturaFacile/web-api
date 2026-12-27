// <copyright file="AiGovernanceHitlTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.AiGovernance;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class AiGovernanceHitlTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = AiGovernanceTestSupport.Root;

    public static TheoryData<string> Decisions { get; } = ["approve", "reject"];

    [Theory]
    [MemberData(nameof(Decisions))]
    public async Task Decision_RequiresAuthentication(string decision)
    {
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var response = await anonymous.PostAsJsonAsync($"{Root}/hitl/{Guid.NewGuid()}/{decision}", new { notes = "x" });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [MemberData(nameof(Decisions))]
    public async Task Decision_IsClosedToMembersReadersAndDeniedAdministrators(string decision)
    {
        var world = await factory.SeedAiWorldAsync("GovHitlModules");
        var id = await Pending(world.Tenant);
        var (_, deniedEmail) = await factory.AddMemberAsync(world.Tenant, "govhdenied", TenantRoles.Admin, "deny:ai_governance");
        var (_, viewerEmail) = await factory.AddMemberAsync(world.Tenant, "viewer", TenantRoles.Member, "ai_governance.view");

        foreach (var email in new[] { world.MemberEmail, world.ReaderEmail, deniedEmail, viewerEmail })
        {
            using var client = await factory.CreateBearerClientAsync(email);
            using var response = await client.PostAsJsonAsync($"{Root}/hitl/{id}/{decision}", new { notes = "nope" });
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            // A read-only role is refused by the tenant context before the module check on every write.
            Assert.Equal(string.Equals(email, world.ReaderEmail, StringComparison.Ordinal) ? "read_only_access" : "module_access_denied", await response.ProblemCodeAsync());
        }
    }

    [Fact]
    public async Task AMemberGrantedTheReviewPermissionDecides()
    {
        var world = await factory.SeedAiWorldAsync("GovHitlReviewer");
        var id = await Pending(world.Tenant);
        var (reviewerId, reviewerEmail) = await factory.AddMemberAsync(world.Tenant, "reviewer", TenantRoles.Member, "ai_governance.review_hitl");
        using var reviewer = await factory.CreateBearerClientAsync(reviewerEmail);

        using var response = await reviewer.PostAsJsonAsync($"{Root}/hitl/{id}/approve", new { notes = "checked" });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(reviewerId, (await response.ReadJsonAsync()).GetProperty("data").GetProperty("hitl_reviewed_by").GetGuid());
    }

    [Fact]
    public async Task Approve_RecordsTheDecisionOnceAndKeepsTheHashIntact()
    {
        var world = await factory.SeedAiWorldAsync("GovHitlApprove");
        var id = await Pending(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.PostAsJsonAsync($"{Root}/hitl/{id}/approve", new { notes = "numbers match the invoice" });
        using var again = await owner.PostAsJsonAsync($"{Root}/hitl/{id}/approve", new { });
        using var verify = await owner.GetAtAsync(Root + "/audit-logs/verify");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("approved", data.GetProperty("hitl_status").GetString());
        Assert.Equal("hitl_approved", data.GetProperty("status").GetString());
        Assert.Equal("numbers match the invoice", data.GetProperty("hitl_notes").GetString());
        Assert.NotEqual(Guid.Empty, data.GetProperty("hitl_reviewed_by").GetGuid());
        Assert.Equal(JsonValueKind.String, data.GetProperty("hitl_reviewed_at").ValueKind);
        Assert.True(data.GetProperty("content_intact").GetBoolean());
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        Assert.Equal("hitl_not_pending", await again.ProblemCodeAsync());
        Assert.True((await verify.ReadJsonAsync()).GetProperty("data").GetProperty("valid").GetBoolean());
    }

    [Fact]
    public async Task Approve_AcceptsAnEmptyBodyWithoutNotes()
    {
        var world = await factory.SeedAiWorldAsync("GovHitlNoNotes");
        var id = await Pending(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.PostAsJsonAsync($"{Root}/hitl/{id}/approve", new { notes = (string?)null });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(JsonValueKind.Null, (await response.ReadJsonAsync()).GetProperty("data").GetProperty("hitl_notes").ValueKind);
    }

    [Fact]
    public async Task Reject_RequiresNotes()
    {
        var world = await factory.SeedAiWorldAsync("GovHitlReject");
        var id = await Pending(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var missing = await owner.PostAsJsonAsync($"{Root}/hitl/{id}/reject", new { });
        using var blank = await owner.PostAsJsonAsync($"{Root}/hitl/{id}/reject", new { notes = "   " });
        using var rejected = await owner.PostAsJsonAsync($"{Root}/hitl/{id}/reject", new { notes = "the amount is wrong" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.Equal("hitl_notes_required", await missing.ProblemCodeAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, blank.StatusCode);
        Assert.Equal(HttpStatusCode.OK, rejected.StatusCode);
        var data = (await rejected.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("rejected", data.GetProperty("hitl_status").GetString());
        Assert.Equal("hitl_rejected", data.GetProperty("status").GetString());
    }

    [Fact]
    public async Task Decision_ValidatesTheNotes()
    {
        var world = await factory.SeedAiWorldAsync("GovHitlNotes");
        var id = await Pending(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var tooLong = await owner.PostAsJsonAsync($"{Root}/hitl/{id}/reject", new { notes = new string('n', 2001) });
        using var wrongType = await owner.PostAsJsonAsync($"{Root}/hitl/{id}/approve", new { notes = 123 });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        Assert.Equal(["notes"], await tooLong.ErrorFieldsAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongType.StatusCode);
        Assert.Equal(["notes"], await wrongType.ErrorFieldsAsync());
    }

    [Theory]
    [MemberData(nameof(Decisions))]
    public async Task Decision_FailsWith404ForAnUnknownRecordAndForOneOfAnotherCompany(string decision)
    {
        var world = await factory.SeedAiWorldAsync("GovHitl404");
        var foreign = await Pending(world.Foreign);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var unknown = await owner.PostAsJsonAsync($"{Root}/hitl/{Guid.NewGuid()}/{decision}", new { notes = "x" });
        using var other = await owner.PostAsJsonAsync($"{Root}/hitl/{foreign}/{decision}", new { notes = "x" });

        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, other.StatusCode);
    }

    [Fact]
    public async Task Decision_IsRefusedForARecordThatNeverNeededAReview()
    {
        var world = await factory.SeedAiWorldAsync("GovHitlNotPending");
        var id = await factory.AddAuditLogAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var approve = await owner.PostAsJsonAsync($"{Root}/hitl/{id}/approve", new { });
        using var reject = await owner.PostAsJsonAsync($"{Root}/hitl/{id}/reject", new { notes = "x" });

        Assert.Equal(HttpStatusCode.Conflict, approve.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, reject.StatusCode);
    }

    [Fact]
    public async Task Approve_HonoursAnIdempotencyKey()
    {
        var world = await factory.SeedAiWorldAsync("GovHitlIdempotency");
        var id = await Pending(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var first = await owner.SendWithKeyAsync(HttpMethod.Post, $"{Root}/hitl/{id}/approve", new { notes = "ok" }, "gov-hitl-1");
        using var second = await owner.SendWithKeyAsync(HttpMethod.Post, $"{Root}/hitl/{id}/approve", new { notes = "ok" }, "gov-hitl-1");

        Assert.Equal((HttpStatusCode.OK, HttpStatusCode.OK), (first.StatusCode, second.StatusCode));
        Assert.Equal((await first.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetGuid(), (await second.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetGuid());
    }

    private Task<Guid> Pending(Guid tenantId) =>
        factory.AddAuditLogAsync(tenantId, e => e with { RequiresHitl = true, HitlStatus = HitlStatuses.Pending, Status = AuditStatuses.PendingHitlApproval, ActionCategory = ActionCategories.Accounting });
}
