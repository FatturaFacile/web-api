// <copyright file="ProcurementApprovalFlowsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Workflows;
using FatturaFacile.Infrastructure.Persistence.QueryFilters;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using static FatturaFacile.IntegrationTests.Support.ProcurementAgreementsTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementMatchingTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementOrdersTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The approvals of core procurement, decided through the workflow engine.</summary>
public sealed class ProcurementApprovalFlowsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string WorkflowsRoot = "/api/v1/workflows";

    [Fact]
    public async Task SupplierInvoice_IsApprovedBySomeoneElseAndReleasedForPayment()
    {
        var world = await factory.SeedProcurementWorldAsync("FlowInvoiceOk");
        var scenario = await factory.AddMatchScenarioAsync(world.Tenant);
        _ = await factory.AddMatrixAsync(world.Tenant, "Invoices", ApprovalMatrixTargets.PassiveInvoice);
        var (_, email) = await factory.AddApproverAsync(world.Tenant);
        await AwaitSubmissionAsync(scenario.Invoice);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var second = await factory.CreateBearerClientAsync(email);

        var submitted = await owner.PostForDataAsync($"{InvoicesRoot}/{scenario.Invoice}/submit-approval", new { }, HttpStatusCode.OK);
        using var again = await owner.PostNoBodyAsync($"{InvoicesRoot}/{scenario.Invoice}/submit-approval");
        using var own = await owner.PostNoBodyAsync($"{InvoicesRoot}/{scenario.Invoice}/approve");
        var approved = await second.PostForDataAsync($"{InvoicesRoot}/{scenario.Invoice}/approve", new { comment = "Checked" }, HttpStatusCode.OK);
        using var twice = await second.PostNoBodyAsync($"{InvoicesRoot}/{scenario.Invoice}/approve");

        Assert.Equal(("in_approval", true), (Status(submitted), submitted.GetProperty("is_payment_blocked").GetBoolean()));
        Assert.NotEqual(JsonValueKind.Null, submitted.GetProperty("workflow_instance_id").ValueKind);
        Assert.Equal("pending", Assert.Single(submitted.GetProperty("steps").EnumerateArray()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, own.StatusCode);
        Assert.Equal(("approved", false), (Status(approved), approved.GetProperty("is_payment_blocked").GetBoolean()));
        Assert.NotEqual(JsonValueKind.Null, approved.GetProperty("decided_at").ValueKind);
        Assert.Equal(HttpStatusCode.Conflict, twice.StatusCode);
    }

    [Fact]
    public async Task SupplierInvoice_RejectedStaysBlockedAndCanBeSubmittedAgain()
    {
        var world = await factory.SeedProcurementWorldAsync("FlowInvoiceReject");
        var scenario = await factory.AddMatchScenarioAsync(world.Tenant);
        _ = await factory.AddMatrixAsync(world.Tenant, "Invoices", ApprovalMatrixTargets.PassiveInvoice);
        var (_, email) = await factory.AddApproverAsync(world.Tenant);
        await AwaitSubmissionAsync(scenario.Invoice);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var second = await factory.CreateBearerClientAsync(email);
        _ = await owner.PostForDataAsync($"{InvoicesRoot}/{scenario.Invoice}/submit-approval", new { }, HttpStatusCode.OK);

        var rejected = await second.PostForDataAsync($"{InvoicesRoot}/{scenario.Invoice}/reject", new { comment = "Wrong price" }, HttpStatusCode.OK);
        var resubmitted = await owner.PostForDataAsync($"{InvoicesRoot}/{scenario.Invoice}/submit-approval", new { }, HttpStatusCode.OK);

        Assert.Equal(("rejected", true), (Status(rejected), rejected.GetProperty("is_payment_blocked").GetBoolean()));
        Assert.Equal("in_approval", Status(resubmitted));
        Assert.NotEqual(rejected.GetProperty("workflow_instance_id").GetString(), resubmitted.GetProperty("workflow_instance_id").GetString());
    }

    [Fact]
    public async Task SupplierInvoice_WithNobodyElseToApprove_IsNotSubmitted()
    {
        var world = await factory.SeedProcurementWorldAsync("FlowInvoiceAlone");
        var scenario = await factory.AddMatchScenarioAsync(world.Tenant);
        _ = await factory.AddMatrixAsync(world.Tenant, "Invoices", ApprovalMatrixTargets.PassiveInvoice);
        await AwaitSubmissionAsync(scenario.Invoice);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.PostNoBodyAsync($"{InvoicesRoot}/{scenario.Invoice}/submit-approval");
        var shown = await owner.ReadDataAsync($"{InvoicesRoot}/{scenario.Invoice}/approval");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal("pending", Status(shown));
    }

    [Fact]
    public async Task SupplierInvoice_DecisionWithoutARunningApprovalOrWithBadInput_IsRefused()
    {
        var world = await factory.SeedProcurementWorldAsync("FlowInvoiceIdle");
        var scenario = await factory.AddMatchScenarioAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var idle = await owner.PostNoBodyAsync($"{InvoicesRoot}/{scenario.Invoice}/reject");
        using var unknown = await owner.PostNoBodyAsync($"{InvoicesRoot}/{Guid.NewGuid()}/approve");
        using var tooLong = await owner.PostAsJsonBodyAsync($"{InvoicesRoot}/{scenario.Invoice}/approve", new { comment = new string('c', 2001) });
        using var badType = await owner.PostAsJsonBodyAsync($"{InvoicesRoot}/{scenario.Invoice}/approve", new { comment = 5 });

        Assert.Equal(HttpStatusCode.Conflict, idle.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badType.StatusCode);
    }

    [Fact]
    public async Task PurchaseOrder_NeedsEveryLevelOfTheMatrix()
    {
        var world = await factory.SeedProcurementWorldAsync("FlowPoLevels");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var matrix = await factory.AddMatrixAsync(world.Tenant, "Purchase spend");
        var (_, firstEmail) = await factory.AddApproverAsync(world.Tenant);
        var (lastId, lastEmail) = await factory.AddApproverAsync(world.Tenant);
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            var tier = new ApprovalMatrixTier(matrix, 2, ApproverTypes.User, lastId.ToString());
            tier.AssignTenant(world.Tenant);
            tier.SetThresholds(100m, null, "EUR");
            _ = ctx.Set<ApprovalMatrixTier>().Add(tier);
            return await ctx.SaveChangesAsync();
        });
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var first = await factory.CreateBearerClientAsync(firstEmail);
        using var last = await factory.CreateBearerClientAsync(lastEmail);
        var id = await owner.CreateProcurementOrderAsync(ValidOrderBody(supplier));
        using var submit = await owner.PostAsJsonBodyAsync($"{OrdersRoot}/{id}/submit-approval", new { });

        using var level1 = await first.PostAsJsonBodyAsync($"{OrdersRoot}/{id}/approve", new { });
        var afterFirst = (await factory.OrderStateAsync(id)).Status;
        using var twice = await first.PostAsJsonBodyAsync($"{OrdersRoot}/{id}/approve", new { });
        using var level2 = await last.PostAsJsonBodyAsync($"{OrdersRoot}/{id}/approve", new { });

        Assert.Equal((HttpStatusCode.OK, HttpStatusCode.OK, HttpStatusCode.OK), (submit.StatusCode, level1.StatusCode, level2.StatusCode));
        Assert.Equal("pending_approval", afterFirst);
        Assert.Equal(HttpStatusCode.Forbidden, twice.StatusCode);
        Assert.Equal("approved", (await factory.OrderStateAsync(id)).Status);
    }

    [Fact]
    public async Task PurchaseOrder_CancelledWhileInApproval_ClosesTheWorkflow()
    {
        var world = await factory.SeedProcurementWorldAsync("FlowPoCancel");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        _ = await factory.AddMatrixAsync(world.Tenant, "Purchase spend");
        _ = await factory.AddApproverAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await owner.CreateProcurementOrderAsync(ValidOrderBody(supplier));
        using var submit = await owner.PostAsJsonBodyAsync($"{OrdersRoot}/{id}/submit-approval", new { });

        using var cancel = await owner.PostAsJsonBodyAsync($"{OrdersRoot}/{id}/cancel", new { });
        var instance = await InstanceOfAsync(id);

        Assert.Equal((HttpStatusCode.OK, HttpStatusCode.OK), (submit.StatusCode, cancel.StatusCode));
        Assert.Equal(WorkflowInstanceStatuses.Cancelled, instance.Status);
        Assert.Equal("cancelled", (await factory.OrderStateAsync(id)).Status);
    }

    [Theory]
    [InlineData("approve", ThreeWayMatchStatuses.OverrideApproved)]
    [InlineData("reject", ThreeWayMatchStatuses.Rejected)]
    public async Task ThreeWayDiscrepancy_IsEscalatedAndDecidedByTheWorkflow(string decision, string expected)
    {
        var world = await factory.SeedProcurementWorldAsync("FlowMatch" + decision);
        var scenario = await factory.AddMatchScenarioAsync(world.Tenant, invoicePrice: 13m);
        var (_, email) = await factory.AddApproverAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var second = await factory.CreateBearerClientAsync(email);

        var match = await owner.PostForDataAsync(
            ThreeWayRoot + "/execute",
            new
            {
                purchase_order_id = scenario.Order,
                purchase_receipt_id = scenario.Receipt,
                passive_invoice_id = scenario.Invoice,
                invoice_total_amount = 130m,
            },
            HttpStatusCode.Created);
        var logId = match.IdOf();
        var instance = await InstanceOfAsync(logId);
        var step = await factory.InGlobalScopeAsync(ctx => ctx.Set<WorkflowInstanceStep>()
            .IgnoreQueryFilters([QueryFilterNames.Tenant])
            .Where(s => s.WorkflowInstanceId == instance.Id)
            .Select(s => s.Id)
            .FirstAsync());
        using var decided = await second.PostAsJsonBodyAsync($"{WorkflowsRoot}/steps/{step}/decide", new { decision, comment = "Reviewed" });
        var status = await factory.InGlobalScopeAsync(ctx => ctx.Set<ThreeWayMatchLog>()
            .IgnoreQueryFilters([QueryFilterNames.Tenant])
            .Where(l => l.Id == logId)
            .Select(l => l.MatchStatus)
            .SingleAsync());

        Assert.Equal(ThreeWayMatchStatuses.EscalatedToWorkflow, match.GetProperty("match_status").GetString());
        Assert.Equal(HttpStatusCode.OK, decided.StatusCode);
        Assert.Equal(expected, status);
    }

    private static string? Status(JsonElement approval) => approval.GetProperty("approval_status").GetString();

    private Task<WorkflowInstance> InstanceOfAsync(Guid documentId) => factory.InGlobalScopeAsync(ctx => ctx.Set<WorkflowInstance>()
        .IgnoreQueryFilters([QueryFilterNames.Tenant])
        .SingleAsync(i => i.ApprovableId == documentId));

    private Task<int> AwaitSubmissionAsync(Guid invoiceId) => factory.InGlobalScopeAsync(async ctx =>
    {
        var invoice = await ctx.PassiveInvoices.IgnoreQueryFilters([QueryFilterNames.Tenant]).SingleAsync(i => i.Id == invoiceId);
        invoice.AwaitSubmission();
        return await ctx.SaveChangesAsync();
    });
}
