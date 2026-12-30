// <copyright file="ProcurementRequisitionsWorkflowTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ProcurementAgreementsTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementOrdersTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementRequisitionsTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ProcurementRequisitionsWorkflowTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task BudgetPreview_ReturnsTheCheckWithoutSavingAnything()
    {
        var world = await factory.SeedProcurementWorldAsync("ReqBudget");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync($"{V1}/budget-preview", new { cost_center_id = Guid.NewGuid(), currency = "CHF", fiscal_year = 2026, lines = new[] { new { quantity = 3, estimated_unit_price = 10 } } });
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        var list = await http.ReadDataAsync(V1);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(("CHF", 2026, 30m, false), (data.GetProperty("currency").GetString(), data.GetProperty("fiscal_year").GetInt32(), data.GetProperty("requested_amount").AsDecimal(), data.GetProperty("is_over_budget").GetBoolean()));
        Assert.Equal(0, list.GetArrayLength());
    }

    [Fact]
    public async Task BudgetPreview_RejectsInvalidPayloads()
    {
        var world = await factory.SeedProcurementWorldAsync("ReqBudgetInvalid");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await http.PostAsJsonAsync($"{V1}/budget-preview", new { });
        using var currency = await http.PostAsJsonAsync($"{V1}/budget-preview", new { currency = "USD", fiscal_year = 1999, lines = new[] { new { quantity = 1, estimated_unit_price = 1 } } });
        using var noCostCenter = await http.PostAsJsonAsync($"{V1}/budget-preview", new { lines = new[] { new { quantity = 1, estimated_unit_price = 1 } } });
        using var lineCostCenter = await http.PostAsJsonAsync($"{V1}/budget-preview", new { lines = new[] { new { quantity = 1, estimated_unit_price = 1, cost_center_id = Guid.NewGuid() } } });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(["lines"], await empty.ErrorKeysAsync());
        Assert.Equal(["currency", "fiscal_year"], await currency.ErrorKeysAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noCostCenter.StatusCode);
        Assert.Equal(HttpStatusCode.OK, lineCostCenter.StatusCode);
    }

    [Fact]
    public async Task Submit_WithTheDefaultChain_LocksTheRequisitionPendingTheFirstTier()
    {
        var world = await factory.SeedProcurementWorldAsync("ReqSubmit");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await http.CreateRequisitionAsync(Draft("Submit me", 50m, 2m));

        using var response = await http.PostAsJsonAsync($"{V1}/{id}/submit", new { channel = "web" });
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(("pending_approval", 1, true), (data.GetProperty("status").GetString(), data.GetProperty("current_approval_level").GetInt32(), data.GetProperty("is_locked").GetBoolean()));
        Assert.Equal(1, await factory.ApprovalLogCountAsync(id, "submitted"));
        Assert.Equal(1, await factory.ApprovalLogCountAsync(id, "budget_checked"));
    }

    [Fact]
    public async Task Submit_WithoutABody_UsesTheWebChannel()
    {
        var world = await factory.SeedProcurementWorldAsync("ReqSubmitNoBody");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await http.CreateRequisitionAsync(Draft());

        using var response = await http.PostAsync(new Uri($"{V1}/{id}/submit", UriKind.Relative), content: null);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("pending_approval", (await factory.RequisitionStateAsync(id)).Status);
    }

    [Fact]
    public async Task Submit_WithAnApprovalMatrix_FollowsItsTiersOrApprovesWhenNoTierCoversTheAmount()
    {
        var world = await factory.SeedProcurementWorldAsync("ReqMatrix");
        _ = await factory.AddMatrixAsync(world.Tenant, "Requisitions", ApprovalMatrixTargets.PurchaseRequisition);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var covered = await http.CreateRequisitionAsync(Draft("Covered", 100m, 1m));
        var small = await http.CreateRequisitionAsync(Draft("Small", 40m, 1m));

        using var coveredResponse = await http.PostAsJsonAsync($"{V1}/{covered}/submit", new { });
        using var smallResponse = await http.PostAsJsonAsync($"{V1}/{small}/submit", new { });
        using var shown = await http.GetAtAsync($"{V1}/{covered}");
        var steps = (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("approval_steps");

        Assert.Equal("pending_approval", (await coveredResponse.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal("approved", (await smallResponse.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(1, steps.GetArrayLength());
        Assert.Equal(("admin", "pending"), (steps[0].GetProperty("approver_value").GetString(), steps[0].GetProperty("status").GetString()));
        Assert.False((await factory.RequisitionStateAsync(small)).IsLocked);
    }

    [Fact]
    public async Task Submit_FailsWith404And422AndRefusesAStranger()
    {
        var world = await factory.SeedProcurementWorldAsync("ReqSubmitFail");
        var approved = await factory.AddRequisitionAsync(world.Tenant, RequisitionStatuses.Approved);
        var noLines = await factory.AddRequisitionAsync(world.Tenant, seed: new RequisitionSeed { LineCount = 0 });
        var draft = await factory.AddRequisitionAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (_, memberEmail) = await factory.AddRoleUserAsync(world.Tenant, TenantRoles.Member);
        using var member = await factory.CreateBearerClientAsync(memberEmail);

        using var unknown = await owner.PostAsJsonAsync($"{V1}/{Guid.CreateVersion7()}/submit", new { });
        using var wrongStatus = await owner.PostAsJsonAsync($"{V1}/{approved}/submit", new { });
        using var empty = await owner.PostAsJsonAsync($"{V1}/{noLines}/submit", new { });
        using var badChannel = await owner.PostAsJsonAsync($"{V1}/{draft}/submit", new { channel = "fax" });
        using var stranger = await member.PostAsJsonAsync($"{V1}/{draft}/submit", new { });

        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongStatus.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(["lines"], await empty.ErrorKeysAsync());
        Assert.Equal(["channel"], await badChannel.ErrorKeysAsync());
        Assert.Equal(HttpStatusCode.Forbidden, stranger.StatusCode);
        Assert.Equal("draft", (await factory.RequisitionStateAsync(draft)).Status);
    }

    [Fact]
    public async Task Approve_ByAnotherApprover_ApprovesASingleTierRequisition()
    {
        var world = await factory.SeedProcurementWorldAsync("ReqApprove");
        var (_, approverEmail) = await factory.AddApproverAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var approver = await factory.CreateBearerClientAsync(approverEmail);
        var id = await SubmittedAsync(owner, 100m);

        using var response = await approver.PostAsJsonAsync($"{V1}/{id}/approve", new { comment = "Fine", channel = "mobile" });
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(("approved", false), (data.GetProperty("status").GetString(), data.GetProperty("is_locked").GetBoolean()));
        Assert.Equal(1, await factory.ApprovalLogCountAsync(id, "approved"));
        Assert.Equal(JsonValueKind.Null, data.GetProperty("current_approval_level").ValueKind);
    }

    [Fact]
    public async Task Approve_AndReject_AreRefusedForTheRequesterAndForARoleWithoutTheTier()
    {
        var world = await factory.SeedProcurementWorldAsync("ReqForbidden");
        var (_, memberEmail) = await factory.AddRoleUserAsync(world.Tenant, TenantRoles.Member);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(memberEmail);
        var id = await SubmittedAsync(owner, 100m);

        using var ownApprove = await owner.PostAsJsonAsync($"{V1}/{id}/approve", new { });
        using var ownReject = await owner.PostAsJsonAsync($"{V1}/{id}/reject", new { comment = "Changed my mind" });
        using var memberApprove = await member.PostAsJsonAsync($"{V1}/{id}/approve", new { });
        using var memberReject = await member.PostAsJsonAsync($"{V1}/{id}/reject", new { comment = "Not mine" });

        Assert.All([ownApprove, ownReject, memberApprove, memberReject], response => Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode));
        Assert.Equal("pending_approval", (await factory.RequisitionStateAsync(id)).Status);
    }

    [Fact]
    public async Task Approve_AndReject_FailWith404And422WhenNothingIsPending()
    {
        var world = await factory.SeedProcurementWorldAsync("ReqNotPending");
        var draft = await factory.AddRequisitionAsync(world.Tenant);
        var (_, approverEmail) = await factory.AddApproverAsync(world.Tenant);
        using var approver = await factory.CreateBearerClientAsync(approverEmail);

        using var approve = await approver.PostAsJsonAsync($"{V1}/{draft}/approve", new { });
        using var reject = await approver.PostAsJsonAsync($"{V1}/{draft}/reject", new { comment = "Not needed" });
        using var unknownApprove = await approver.PostAsJsonAsync($"{V1}/{Guid.CreateVersion7()}/approve", new { });
        using var unknownReject = await approver.PostAsJsonAsync($"{V1}/{Guid.CreateVersion7()}/reject", new { comment = "Missing" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, approve.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, reject.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownApprove.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownReject.StatusCode);
    }

    [Fact]
    public async Task Reject_NeedsACommentAndRejectsTheRequisition()
    {
        var world = await factory.SeedProcurementWorldAsync("ReqReject");
        var (_, approverEmail) = await factory.AddApproverAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var approver = await factory.CreateBearerClientAsync(approverEmail);
        var id = await SubmittedAsync(owner, 100m);

        using var noComment = await approver.PostAsJsonAsync($"{V1}/{id}/reject", new { });
        using var shortComment = await approver.PostAsJsonAsync($"{V1}/{id}/reject", new { comment = "no" });
        using var badChannel = await approver.PostAsJsonAsync($"{V1}/{id}/approve", new { channel = "sms" });
        using var rejected = await approver.PostAsJsonAsync($"{V1}/{id}/reject", new { comment = "Too expensive" });
        var data = (await rejected.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, noComment.StatusCode);
        Assert.Equal(["comment"], await noComment.ErrorKeysAsync());
        Assert.Equal(["comment"], await shortComment.ErrorKeysAsync());
        Assert.Equal(["channel"], await badChannel.ErrorKeysAsync());
        Assert.Equal(HttpStatusCode.OK, rejected.StatusCode);
        Assert.Equal(("rejected", "Too expensive"), (data.GetProperty("status").GetString(), data.GetProperty("rejection_reason").GetString()));
        Assert.Equal(1, await factory.ApprovalLogCountAsync(id, "rejected"));
    }

    [Fact]
    public async Task Approve_AdvancesThroughEveryTierWithADifferentApproverEachTime()
    {
        var world = await factory.SeedProcurementWorldAsync("ReqTiers");
        var (_, firstEmail) = await factory.AddApproverAsync(world.Tenant);
        var (_, secondEmail) = await factory.AddApproverAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var first = await factory.CreateBearerClientAsync(firstEmail);
        using var second = await factory.CreateBearerClientAsync(secondEmail);
        var id = await SubmittedAsync(owner, 1500m);

        using var tierOne = await first.PostAsJsonAsync($"{V1}/{id}/approve", new { });
        using var again = await first.PostAsJsonAsync($"{V1}/{id}/approve", new { });
        using var tierTwo = await second.PostAsJsonAsync($"{V1}/{id}/approve", new { });
        using var shown = await owner.GetAtAsync($"{V1}/{id}");
        var steps = (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("approval_steps");

        Assert.Equal("pending_approval", (await tierOne.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.Forbidden, again.StatusCode);

        // One entry per tier: the refused second decision of the first approver adds none
        Assert.Equal(2, await factory.ApprovalLogCountAsync(id, "approved"));
        Assert.Equal("approved", (await tierTwo.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(["approved", "approved"], steps.EnumerateArray().Select(s => s.GetProperty("status").GetString()!));
    }

    [Fact]
    public async Task Reject_AtASecondTier_StopsTheChain()
    {
        var world = await factory.SeedProcurementWorldAsync("ReqTierReject");
        var (_, firstEmail) = await factory.AddApproverAsync(world.Tenant);
        var (_, secondEmail) = await factory.AddApproverAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var first = await factory.CreateBearerClientAsync(firstEmail);
        using var second = await factory.CreateBearerClientAsync(secondEmail);
        var id = await SubmittedAsync(owner, 1500m);

        using var tierOne = await first.PostAsJsonAsync($"{V1}/{id}/approve", new { });
        using var tierTwo = await second.PostAsJsonAsync($"{V1}/{id}/reject", new { comment = "Director says no" });

        Assert.Equal(HttpStatusCode.OK, tierOne.StatusCode);
        Assert.Equal("rejected", (await tierTwo.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal("rejected", (await factory.RequisitionStateAsync(id)).Status);
    }

    [Fact]
    public async Task PendingApprovals_ListsWhatTheCallerCanDecideNow()
    {
        var world = await factory.SeedProcurementWorldAsync("ReqPending");
        var strangers = await factory.AddRequisitionAsync(world.Tenant, RequisitionStatuses.PendingApproval);
        var (_, approverEmail) = await factory.AddApproverAsync(world.Tenant);
        var (_, memberEmail) = await factory.AddRoleUserAsync(world.Tenant, TenantRoles.Member);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var approver = await factory.CreateBearerClientAsync(approverEmail);
        using var member = await factory.CreateBearerClientAsync(memberEmail);
        var mine = await SubmittedAsync(owner, 100m);

        var forOwner = await owner.ReadDataAsync($"{V1}/pending-approvals");
        var forApprover = await approver.ReadDataAsync($"{V1}/pending-approvals");
        var forMember = await member.ReadDataAsync($"{V1}/pending-approvals");
        using var approved = await approver.PostAsJsonAsync($"{V1}/{mine}/approve", new { });
        var afterApproval = await approver.ReadDataAsync($"{V1}/pending-approvals");

        Assert.Equal([strangers.ToString()], forOwner.EnumerateArray().Select(r => r.Id()));
        Assert.Equal(new[] { mine.ToString(), strangers.ToString() }.Order(StringComparer.Ordinal), forApprover.EnumerateArray().Select(r => r.Id()).Order(StringComparer.Ordinal));
        Assert.Equal(0, forMember.GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, approved.StatusCode);
        Assert.Equal([strangers.ToString()], afterApproval.EnumerateArray().Select(r => r.Id()));
    }

    [Fact]
    public async Task ReadOnlyUser_CannotSubmitApproveRejectOrConvert()
    {
        var world = await factory.SeedProcurementWorldAsync("ReqReaderFlow");
        var pending = await factory.AddRequisitionAsync(world.Tenant, RequisitionStatuses.PendingApproval);
        var line = (await factory.RequisitionLineIdsAsync(pending))[0];
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var submit = await reader.PostAsJsonAsync($"{V1}/{pending}/submit", new { });
        using var approve = await reader.PostAsJsonAsync($"{V1}/{pending}/approve", new { });
        using var reject = await reader.PostAsJsonAsync($"{V1}/{pending}/reject", new { comment = "No" });
        using var convert = await reader.PostAsJsonAsync($"{V1}/convert", ConvertBody("rfq", null, (line, 1m)));

        Assert.All([submit, approve, reject, convert], response => Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode));
        Assert.Equal("pending_approval", (await factory.RequisitionStateAsync(pending)).Status);
    }

    [Fact]
    public async Task DeniedUser_IsRejectedWith403OnEveryEndpoint()
    {
        var world = await factory.SeedProcurementWorldAsync("ReqDenied");
        var id = await factory.AddRequisitionAsync(world.Tenant);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);

        var statuses = await SendAllAsync(denied, id);

        Assert.All(statuses, status => Assert.Equal(HttpStatusCode.Forbidden, status));
        Assert.Equal("draft", (await factory.RequisitionStateAsync(id)).Status);
    }

    [Fact]
    public async Task Anonymous_RequestsAreRejectedWith401()
    {
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        var statuses = await SendAllAsync(anonymous, Guid.NewGuid());

        Assert.All(statuses, status => Assert.Equal(HttpStatusCode.Unauthorized, status));
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419OnEveryUnsafeRoute()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);
        var id = Guid.CreateVersion7();

        var responses = new[]
        {
            await client.PostAsJsonAsync(V1, new { }),
            await client.PostAsJsonAsync($"{V1}/budget-preview", new { }),
            await client.PostAsJsonAsync($"{V1}/convert", new { }),
            await client.PutAsJsonAsync($"{V1}/{id}", new { }),
            await client.PatchAsJsonAsync($"{V1}/{id}", new { }),
            await client.DeleteAsync(new Uri($"{V1}/{id}", UriKind.Relative)),
            await client.PostAsJsonAsync($"{V1}/{id}/submit", new { }),
            await client.PostAsJsonAsync($"{V1}/{id}/approve", new { }),
            await client.PostAsJsonAsync($"{V1}/{id}/reject", new { }),
            await client.PostAsJsonAsync(Legacy, new { }),
            await client.PutAsJsonAsync($"{Legacy}/{id}", new { }),
            await client.PatchAsJsonAsync($"{Legacy}/{id}", new { }),
            await client.DeleteAsync(new Uri($"{Legacy}/{id}", UriKind.Relative)),
            await client.PostAsJsonAsync($"{Legacy}/{id}/submit-approval", new { }),
            await client.PostAsJsonAsync($"{Legacy}/{id}/approve", new { }),
            await client.PostAsJsonAsync($"{Legacy}/{id}/reject", new { }),
            await client.PostAsJsonAsync($"{Legacy}/{id}/cancel", new { }),
        };

        Assert.All(responses, response => Assert.Equal(419, (int)response.StatusCode));
        foreach (var response in responses)
        {
            response.Dispose();
        }
    }

    private static async Task<Guid> SubmittedAsync(HttpClient requester, decimal total)
    {
        var id = await requester.CreateRequisitionAsync(Draft("Flow", total, 1m));
        using var submit = await requester.PostAsJsonAsync($"{V1}/{id}/submit", new { });
        Assert.Equal(HttpStatusCode.OK, submit.StatusCode);
        return id;
    }

    private static async Task<HttpStatusCode[]> SendAllAsync(HttpClient client, Guid id)
    {
        var responses = new[]
        {
            await client.GetAtAsync(V1),
            await client.GetAtAsync($"{V1}/{id}"),
            await client.GetAtAsync($"{V1}/pending-approvals"),
            await client.PostAsJsonAsync($"{V1}/budget-preview", new { }),
            await client.PostAsJsonAsync(V1, Draft()),
            await client.PutAsJsonAsync($"{V1}/{id}", new { title = "X" }),
            await client.PatchAsJsonAsync($"{V1}/{id}", new { title = "X" }),
            await client.DeleteAtAsync($"{V1}/{id}"),
            await client.PostAsJsonAsync($"{V1}/{id}/submit", new { }),
            await client.PostAsJsonAsync($"{V1}/{id}/approve", new { }),
            await client.PostAsJsonAsync($"{V1}/{id}/reject", new { comment = "No" }),
            await client.PostAsJsonAsync($"{V1}/convert", ConvertBody("rfq", null, (id, 1m))),
            await client.GetAtAsync(Legacy),
            await client.GetAtAsync($"{Legacy}/{id}"),
            await client.PostAsJsonAsync(Legacy, LegacyDraft()),
            await client.PutAsJsonAsync($"{Legacy}/{id}", new { title = "X" }),
            await client.PatchAsJsonAsync($"{Legacy}/{id}", new { title = "X" }),
            await client.DeleteAtAsync($"{Legacy}/{id}"),
            await client.PostAsJsonAsync($"{Legacy}/{id}/submit-approval", new { }),
            await client.PostAsJsonAsync($"{Legacy}/{id}/approve", new { }),
            await client.PostAsJsonAsync($"{Legacy}/{id}/reject", new { }),
            await client.PostAsJsonAsync($"{Legacy}/{id}/cancel", new { }),
        };
        var statuses = responses.Select(response => response.StatusCode).ToArray();
        foreach (var response in responses)
        {
            response.Dispose();
        }

        return statuses;
    }
}
