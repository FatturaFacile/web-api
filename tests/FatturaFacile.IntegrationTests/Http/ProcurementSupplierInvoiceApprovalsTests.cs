// <copyright file="ProcurementSupplierInvoiceApprovalsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Infrastructure.Persistence.QueryFilters;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using static FatturaFacile.IntegrationTests.Support.ProcurementMatchingTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementOrdersTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ProcurementSupplierInvoiceApprovalsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Approval_ReturnsTheStatusAndThePlanOfAnInvoice()
    {
        var world = await factory.SeedProcurementWorldAsync("ApprovalShow");
        var scenario = await factory.AddMatchScenarioAsync(world.Tenant);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var approval = await http.ReadDataAsync($"{InvoicesRoot}/{scenario.Invoice}/approval");

        Assert.Equal(scenario.Invoice.ToString(), approval.GetProperty("invoice_id").GetString());
        Assert.True(approval.TryGetProperty("approval_status", out _));
        Assert.Equal(JsonValueKind.Array, approval.GetProperty("steps").ValueKind);
    }

    [Fact]
    public async Task Approval_OfUnknownOrForeignInvoices_Returns404()
    {
        var world = await factory.SeedProcurementWorldAsync("ApprovalShow404");
        var foreign = await factory.SeedProcurementWorldAsync("ApprovalShow404Foreign");
        var other = await factory.AddMatchScenarioAsync(foreign.Tenant);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var unknown = await http.GetAtAsync($"{InvoicesRoot}/{Guid.NewGuid()}/approval");
        using var hijack = await http.GetAtAsync($"{InvoicesRoot}/{other.Invoice}/approval");

        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, hijack.StatusCode);
    }

    [Fact]
    public async Task SubmitApproval_WithoutABody_SubmitsTheInvoice()
    {
        var world = await factory.SeedProcurementWorldAsync("ApprovalSubmit");
        var scenario = await factory.AddMatchScenarioAsync(world.Tenant);
        await AwaitApprovalAsync(scenario.Invoice);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostNoBodyAsync($"{InvoicesRoot}/{scenario.Invoice}/submit-approval");
        var approval = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(scenario.Invoice.ToString(), approval.GetProperty("invoice_id").GetString());
    }

    [Fact]
    public async Task SubmitApproval_WithACostCenter_KeepsItOnTheInvoice()
    {
        var world = await factory.SeedProcurementWorldAsync("ApprovalCostCenter");
        var scenario = await factory.AddMatchScenarioAsync(world.Tenant);
        await AwaitApprovalAsync(scenario.Invoice);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var costCenter = Guid.NewGuid();

        var approval = await http.PostForDataAsync($"{InvoicesRoot}/{scenario.Invoice}/submit-approval", new { cost_center_id = costCenter }, HttpStatusCode.OK);

        Assert.Equal(costCenter.ToString(), approval.GetProperty("cost_center_id").GetString());
    }

    [Fact]
    public async Task SubmitApproval_WithAMalformedCostCenter_Returns422()
    {
        var world = await factory.SeedProcurementWorldAsync("ApprovalSubmit422");
        var scenario = await factory.AddMatchScenarioAsync(world.Tenant);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var response = await http.PostAsJsonBodyAsync($"{InvoicesRoot}/{scenario.Invoice}/submit-approval", new { cost_center_id = "not-a-uuid" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Contains("cost_center_id", await response.ErrorKeysAsync());
    }

    [Fact]
    public async Task SubmitApproval_OfUnknownOrForeignInvoices_Returns404()
    {
        var world = await factory.SeedProcurementWorldAsync("ApprovalSubmit404");
        var foreign = await factory.SeedProcurementWorldAsync("ApprovalSubmit404Foreign");
        var other = await factory.AddMatchScenarioAsync(foreign.Tenant);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var unknown = await http.PostNoBodyAsync($"{InvoicesRoot}/{Guid.NewGuid()}/submit-approval");
        using var hijack = await http.PostNoBodyAsync($"{InvoicesRoot}/{other.Invoice}/submit-approval");

        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, hijack.StatusCode);
    }

    [Fact]
    public async Task SubmitApproval_WithTheSameIdempotencyKey_ReplaysTheResponse()
    {
        var world = await factory.SeedProcurementWorldAsync("ApprovalIdem");
        var scenario = await factory.AddMatchScenarioAsync(world.Tenant);
        await AwaitApprovalAsync(scenario.Invoice);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var first = await http.PostIdempotentAsync($"{InvoicesRoot}/{scenario.Invoice}/submit-approval", new { }, "approval-key-1");
        using var second = await http.PostIdempotentAsync($"{InvoicesRoot}/{scenario.Invoice}/submit-approval", new { }, "approval-key-1");

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
    }

    private Task<int> AwaitApprovalAsync(Guid invoiceId) => factory.InGlobalScopeAsync(async ctx =>
    {
        // Only an invoice that waits for a submission can be submitted
        var invoice = await ctx.PassiveInvoices.IgnoreQueryFilters([QueryFilterNames.Tenant]).SingleAsync(i => i.Id == invoiceId);
        ctx.Entry(invoice).Property(nameof(PassiveInvoice.ApprovalStatus)).CurrentValue = PassiveInvoiceStatuses.ApprovalPending;
        return await ctx.SaveChangesAsync();
    });
}
