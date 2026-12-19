// <copyright file="DmsApprovalDecisionsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The decisions on approval requests over HTTP: approve, reject and cancel.</summary>
/// <param name="factory">The API factory.</param>
public sealed class DmsApprovalDecisionsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Route = DmsTestSupport.Root + "/approval-requests";

    /// <summary>The approvers of a two-step route approve in turn; the last approval completes the request.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Approve_WalksTheRoute_ToCompletion()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsDecisionsApprove");
        var memberId = await factory.TravelUserIdAsync(world.MemberEmail);
        var (_, secondEmail) = await factory.AddMemberAsync(world.Tenant, "second", TenantRoles.Admin);
        var template = await factory.SeedTemplateAsync(world.Tenant, "Route", true, (DmsApproverTypes.User, memberId, null), (DmsApproverTypes.Role, null, "admin"));
        var request = await factory.SeedRequestAsync(world.Tenant, await factory.SeedDocumentAsync(world.Tenant, "Contract"), template, world.Owner, totalSteps: 2);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var second = await factory.CreateBearerClientAsync(secondEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var readerTry = await reader.PostAsJsonAsync($"{Route}/{request}/approve", new { });
        using var secondTooEarly = await second.PostAsJsonAsync($"{Route}/{request}/approve", new { });
        using var first = await member.PostAsJsonAsync($"{Route}/{request}/approve", new { comment = "Looks fine" });
        var afterFirst = (await first.ReadJsonAsync()).GetProperty("data");
        using var memberAgain = await member.PostAsJsonAsync($"{Route}/{request}/approve", new { });
        using var last = await second.PostAsync($"{Route}/{request}/approve", content: null);
        var afterLast = (await last.ReadJsonAsync()).GetProperty("data");
        using var afterDone = await second.PostAsJsonAsync($"{Route}/{request}/approve", new { });
        var stored = await factory.RequestAsync(request);

        Assert.Equal(HttpStatusCode.Forbidden, readerTry.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, secondTooEarly.StatusCode);
        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal("pending", afterFirst.GetProperty("status").GetString());
        Assert.Equal(2, afterFirst.GetProperty("current_step").GetInt32());
        Assert.Equal("role", afterFirst.GetProperty("current_step_detail").GetProperty("approver_type").GetString());
        var decision = Assert.Single(afterFirst.GetProperty("decisions").EnumerateArray());
        Assert.Equal("approved", decision.GetProperty("decision").GetString());
        Assert.Equal("Looks fine", decision.GetProperty("comment").GetString());
        Assert.Equal(memberId, decision.GetProperty("decided_by").GetGuid());
        Assert.Equal(HttpStatusCode.Forbidden, memberAgain.StatusCode);
        Assert.Equal(HttpStatusCode.OK, last.StatusCode);
        Assert.Equal("approved", afterLast.GetProperty("status").GetString());
        Assert.NotEqual(System.Text.Json.JsonValueKind.Null, afterLast.GetProperty("completed_at").ValueKind);
        Assert.Equal(2, afterLast.GetProperty("decisions").GetArrayLength());
        Assert.Equal(HttpStatusCode.Conflict, afterDone.StatusCode);
        Assert.Equal(DmsApprovalStatuses.Approved, stored.Status);
        Assert.NotNull(stored.CompletedAt);
    }

    /// <summary>The requester never decides their own request, even when named as the approver.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Approve_IsRefused_ToTheRequester()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsDecisionsRequester");
        var template = await factory.SeedTemplateAsync(world.Tenant, "Route", true, (DmsApproverTypes.User, world.Owner, null));
        var request = await factory.SeedRequestAsync(world.Tenant, await factory.SeedDocumentAsync(world.Tenant, "Contract"), template, world.Owner);
        var orphan = await factory.SeedRequestAsync(world.Tenant, await factory.SeedDocumentAsync(world.Tenant, "No route"), templateId: null, requestedBy: null);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var own = await owner.PostAsJsonAsync($"{Route}/{request}/approve", new { });
        using var withoutRoute = await owner.PostAsJsonAsync($"{Route}/{orphan}/approve", new { });
        using var missing = await owner.PostAsJsonAsync($"{Route}/{Guid.NewGuid()}/approve", new { });

        Assert.Equal(HttpStatusCode.Forbidden, own.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, withoutRoute.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(DmsApprovalStatuses.Pending, (await factory.RequestAsync(request)).Status);
    }

    /// <summary>Any member holding the role of the step decides it; a rejection needs a comment and ends the request.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Reject_NeedsAComment_AndEndsTheRequest()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsDecisionsReject");
        var template = await factory.SeedTemplateAsync(world.Tenant, "Route", true, (DmsApproverTypes.Role, null, "member"));
        var request = await factory.SeedRequestAsync(world.Tenant, await factory.SeedDocumentAsync(world.Tenant, "Contract"), template, world.Owner);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var noComment = await member.PostAsJsonAsync($"{Route}/{request}/reject", new { });
        using var blank = await member.PostAsJsonAsync($"{Route}/{request}/reject", new { comment = "   " });
        using var tooLong = await member.PostAsJsonAsync($"{Route}/{request}/reject", new { comment = new string('c', 1001) });
        using var wrongType = await member.PostAsJsonAsync($"{Route}/{request}/reject", new { comment = 5 });
        using var rejected = await member.PostAsJsonAsync($"{Route}/{request}/reject", new { comment = "Missing the annex" });
        var data = (await rejected.ReadJsonAsync()).GetProperty("data");
        using var again = await member.PostAsJsonAsync($"{Route}/{request}/reject", new { comment = "Twice" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, noComment.StatusCode);
        Assert.True((await noComment.ReadJsonAsync()).HasError("comment"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, blank.StatusCode);
        Assert.True((await tooLong.ReadJsonAsync()).HasError("comment"));
        Assert.True((await wrongType.ReadJsonAsync()).HasError("comment"));
        Assert.Equal(HttpStatusCode.OK, rejected.StatusCode);
        Assert.Equal("rejected", data.GetProperty("status").GetString());
        Assert.Equal("rejected", Assert.Single(data.GetProperty("decisions").EnumerateArray()).GetProperty("decision").GetString());
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        Assert.NotNull((await factory.RequestAsync(request)).CompletedAt);
    }

    /// <summary>The requester and managers cancel a pending request; others and finished requests cannot.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Cancel_IsAllowed_ToTheRequesterAndManagers()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsDecisionsCancel");
        var memberId = await factory.TravelUserIdAsync(world.MemberEmail);
        var (_, strangerEmail) = await factory.AddMemberAsync(world.Tenant, "stranger", TenantRoles.Member);
        var template = await factory.SeedTemplateAsync(world.Tenant, "Route", true, (DmsApproverTypes.Role, null, "admin"));
        var document = await factory.SeedDocumentAsync(world.Tenant, "Contract");
        var mine = await factory.SeedRequestAsync(world.Tenant, document, template, memberId);
        var theirs = await factory.SeedRequestAsync(world.Tenant, document, template, world.Owner);
        var finished = await factory.SeedRequestAsync(world.Tenant, document, template, memberId, status: DmsApprovalStatuses.Rejected);
        var secret = await factory.SeedRequestAsync(world.Tenant, await factory.SeedDocumentAsync(world.Tenant, "Secret", confidential: true), template, memberId);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var stranger = await factory.CreateBearerClientAsync(strangerEmail);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var notMine = await member.PostAsync($"{Route}/{theirs}/cancel", content: null);
        using var strangerTry = await stranger.PostAsync($"{Route}/{mine}/cancel", content: null);
        using var cancelled = await member.PostAsync($"{Route}/{mine}/cancel", content: null);
        var data = (await cancelled.ReadJsonAsync()).GetProperty("data");
        using var byManager = await owner.PostAsync($"{Route}/{theirs}/cancel", content: null);
        using var late = await owner.PostAsync($"{Route}/{finished}/cancel", content: null);
        using var invisible = await member.PostAsync($"{Route}/{secret}/cancel", content: null);
        using var missing = await owner.PostAsync($"{Route}/{Guid.NewGuid()}/cancel", content: null);

        Assert.Equal(HttpStatusCode.Forbidden, notMine.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, strangerTry.StatusCode);
        Assert.Equal(HttpStatusCode.OK, cancelled.StatusCode);
        Assert.Equal("cancelled", data.GetProperty("status").GetString());
        Assert.NotEqual(System.Text.Json.JsonValueKind.Null, data.GetProperty("completed_at").ValueKind);
        Assert.Equal(HttpStatusCode.OK, byManager.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, late.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, invisible.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(DmsApprovalStatuses.Cancelled, (await factory.RequestAsync(theirs)).Status);
    }
}
