// <copyright file="ProcurementRequisitionOneClickTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Application.Buying.Requisitions;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using static FatturaFacile.IntegrationTests.Support.ProcurementOrdersTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementRequisitionsTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ProcurementRequisitionOneClickTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string OneClick = V1 + "/one-click-action";

    private static readonly string Token = new('a', 40);

    [Fact]
    public async Task OneClick_ValidatesTheBodyWithoutASession()
    {
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var empty = await anonymous.PostAsJsonAsync(OneClick, new { });
        using var shortToken = await anonymous.PostAsJsonAsync(OneClick, new { token = "short", action = "approve" });
        using var badAction = await anonymous.PostAsJsonAsync(OneClick, new { token = Token, action = "maybe" });
        using var noComment = await anonymous.PostAsJsonAsync(OneClick, new { token = Token, action = "reject" });
        using var shortComment = await anonymous.PostAsJsonAsync(OneClick, new { token = Token, action = "reject", comment = "no" });
        using var longToken = await anonymous.PostAsJsonAsync(OneClick, new { token = new string('b', 5000), action = "approve" });

        Assert.All([empty, shortToken, badAction, noComment, shortComment, longToken], response => Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode));
        Assert.Equal(["action", "token"], await empty.ErrorKeysAsync());
        Assert.Equal(["token"], await shortToken.ErrorKeysAsync());
        Assert.Equal(["action"], await badAction.ErrorKeysAsync());
        Assert.Equal(["comment"], await noComment.ErrorKeysAsync());
        Assert.Equal(["comment"], await shortComment.ErrorKeysAsync());
        Assert.Equal(["token"], await longToken.ErrorKeysAsync());
    }

    [Fact]
    public async Task OneClick_RefusesEveryWellFormedTokenOnTheTokenField()
    {
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var approve = await anonymous.PostAsJsonAsync(OneClick, new { token = Token, action = "approve" });
        using var reject = await anonymous.PostAsJsonAsync(OneClick, new { token = Token, action = "reject", comment = "Not acceptable" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, approve.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, reject.StatusCode);
        Assert.Equal(["token"], await approve.ErrorKeysAsync());
        Assert.Equal(["token"], await reject.ErrorKeysAsync());
    }

    [Fact]
    public async Task OneClick_WithoutABody_IsAValidationProblem()
    {
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var response = await anonymous.PostAsync(new Uri(OneClick, UriKind.Relative), content: null);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal(["action", "token"], await response.ErrorKeysAsync());
    }

    [Fact]
    public async Task OneClick_AlsoWorksForASignedInUserAndLeavesTheRequisitionAlone()
    {
        var world = await factory.SeedProcurementWorldAsync("ReqOneClick");
        var id = await factory.AddRequisitionAsync(world.Tenant, "pending_approval");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.PostAsJsonAsync(OneClick, new { token = Token, action = "approve" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal("pending_approval", (await factory.RequisitionStateAsync(id)).Status);
    }

    [Fact]
    public async Task OneClick_ASignedLinkApprovesOnceWithoutASession()
    {
        var world = await factory.SeedProcurementWorldAsync("ReqOneClickSigned");
        var (approver, _) = await factory.AddRoleUserAsync(world.Tenant, "admin");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await owner.CreateRequisitionAsync(Draft());
        using var submitted = await owner.PostAsJsonAsync($"{V1}/{id}/submit", new { channel = "web" });
        Assert.Equal(HttpStatusCode.OK, submitted.StatusCode);
        var token = await TokenAsync(world.Tenant, id, approver);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var approved = await anonymous.PostAsJsonAsync(OneClick, new { token, action = "approve" });
        using var again = await anonymous.PostAsJsonAsync(OneClick, new { token, action = "approve" });

        Assert.Equal(HttpStatusCode.OK, approved.StatusCode);
        Assert.Equal("approved", (await factory.RequisitionStateAsync(id)).Status);
        Assert.Equal(1, await factory.ApprovalLogCountAsync(id, RequisitionApprovalLog.Approved));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.Equal(["token"], await again.ErrorKeysAsync());
        Assert.Empty(await factory.OrdersOfRequisitionAsync(id));
    }

    [Fact]
    public async Task OneClick_IsOnlyReachableWithPost()
    {
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var get = await anonymous.GetAtAsync(OneClick);

        Assert.True(get.StatusCode is HttpStatusCode.MethodNotAllowed or HttpStatusCode.NotFound);
    }

    private async Task<string> TokenAsync(Guid tenantId, Guid requisitionId, Guid approverId)
    {
        var (level, submittedAt) = await factory.InGlobalScopeAsync(async ctx =>
        {
            var row = await ctx.Set<PurchaseRequisition>().IgnoreQueryFilters().SingleAsync(r => r.Id == requisitionId);
            return (row.CurrentApprovalLevel!.Value, row.SubmittedAt);
        });
        await using var scope = factory.Services.CreateAsyncScope();
        return scope.ServiceProvider.GetRequiredService<RequisitionOneClickTokens>().Issue(new RequisitionOneClickPayload(
            tenantId,
            requisitionId,
            level,
            RequisitionOneClickPayload.SubmissionOf(submittedAt),
            approverId,
            "approve",
            RequisitionOneClickPayload.EmailChannel,
            DateTimeOffset.UtcNow.AddHours(1).ToUnixTimeSeconds()));
    }
}
