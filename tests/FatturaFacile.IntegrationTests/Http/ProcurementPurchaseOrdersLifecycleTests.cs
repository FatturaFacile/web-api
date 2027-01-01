// <copyright file="ProcurementPurchaseOrdersLifecycleTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using System.Text.Json;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ProcurementAgreementsTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementOrdersTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementTestSupport;

#pragma warning disable SA1312, IDE0059 // Deconstructed tuple elements keep the names of the recorded values.

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ProcurementPurchaseOrdersLifecycleTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Submit_WithoutAnApprovalMatrix_ApprovesTheOrderAtOnce()
    {
        var world = await factory.SeedProcurementWorldAsync("PoSubmitFree");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await http.CreateProcurementOrderAsync(ValidOrderBody(supplier));

        using var response = await http.PostAsJsonAsync($"{OrdersRoot}/{id}/submit-approval", new { });
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        var (Status, IsLocked, Total, CreatedBy) = await factory.OrderStateAsync(id);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(("approved", false), (data.GetProperty("status").GetString(), data.GetProperty("is_locked").GetBoolean()));
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("submitted_at").ValueKind);
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("approved_at").ValueKind);
        Assert.Equal(CreatedBy.ToString(), data.GetProperty("approved_by").GetString());
    }

    [Fact]
    public async Task Submit_AboveTheMatrixThreshold_WaitsForApprovalAndLocksTheOrder()
    {
        var world = await factory.SeedProcurementWorldAsync("PoSubmitMatrix");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        _ = await factory.AddMatrixAsync(world.Tenant, "Purchase spend");
        _ = await factory.AddApproverAsync(world.Tenant);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await http.CreateProcurementOrderAsync(ValidOrderBody(supplier));

        using var response = await http.PostAsJsonAsync($"{OrdersRoot}/{id}/submit-approval", new { });
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        using var update = await http.PutAsJsonAsync($"{OrdersRoot}/{id}", new { notes = "X" });
        using var delete = await http.DeleteAsync($"{OrdersRoot}/{id}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(("pending_approval", true), (data.GetProperty("status").GetString(), data.GetProperty("is_locked").GetBoolean()));
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("submitted_at").ValueKind);
        Assert.Equal(JsonValueKind.Null, data.GetProperty("approved_at").ValueKind);
        Assert.Equal(HttpStatusCode.Forbidden, update.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, delete.StatusCode);
        var (Status, IsLocked, Total, CreatedBy) = await factory.OrderStateAsync(id);
        Assert.Equal(("pending_approval", true), (Status, IsLocked));
    }

    [Fact]
    public async Task Submit_BelowTheMatrixThreshold_ApprovesTheOrderAtOnce()
    {
        var world = await factory.SeedProcurementWorldAsync("PoSubmitBelow");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        _ = await factory.AddMatrixAsync(world.Tenant, "Purchase spend");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await http.CreateProcurementOrderAsync(ValidOrderBody(supplier, quantity: 1m));

        using var response = await http.PostAsJsonAsync($"{OrdersRoot}/{id}/submit-approval", new { });
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(("approved", false, "11.00"), (data.GetProperty("status").GetString(), data.GetProperty("is_locked").GetBoolean(), data.GetProperty("total_amount").GetString()));
    }

    [Fact]
    public async Task Submit_IgnoresInactiveMatricesAndMatricesOfOtherDocuments()
    {
        var world = await factory.SeedProcurementWorldAsync("PoSubmitIgnored");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        _ = await factory.AddMatrixAsync(world.Tenant, "Inactive", active: false);
        _ = await factory.AddMatrixAsync(world.Tenant, "Requisitions", ApprovalMatrixTargets.PurchaseRequisition);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await http.CreateProcurementOrderAsync(ValidOrderBody(supplier));

        using var response = await http.PostAsJsonAsync($"{OrdersRoot}/{id}/submit-approval", new { });

        Assert.Equal("approved", (await response.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
    }

    [Theory]
    [InlineData("pending_approval")]
    [InlineData("approved")]
    [InlineData("sent")]
    [InlineData("rejected")]
    [InlineData("cancelled")]
    public async Task Submit_IsForbiddenWhenTheOrderIsNotADraft(string status)
    {
        var world = await factory.SeedProcurementWorldAsync("PoSubmitStatus");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, status);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync($"{OrdersRoot}/{order}/submit-approval", new { });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal(status, (await factory.OrderStateAsync(order)).Status);
    }

    [Fact]
    public async Task Submit_IsForbiddenForALockedDraft()
    {
        var world = await factory.SeedProcurementWorldAsync("PoSubmitLocked");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier);
        await factory.ForceAsync<PurchaseOrder>(order, nameof(PurchaseOrder.IsLocked), value: true);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync($"{OrdersRoot}/{order}/submit-approval", new { });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal("draft", (await factory.OrderStateAsync(order)).Status);
    }

    [Fact]
    public async Task Submit_AnOrderWithoutLinesIsRejectedWith422()
    {
        var world = await factory.SeedProcurementWorldAsync("PoSubmitEmpty");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, withLine: false);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync($"{OrdersRoot}/{order}/submit-approval", new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal(["lines"], await response.ErrorKeysAsync());
        Assert.Equal("draft", (await factory.OrderStateAsync(order)).Status);
    }

    [Fact]
    public async Task Submit_WithAnIdempotencyKey_RunsOnlyOnce()
    {
        var world = await factory.SeedProcurementWorldAsync("PoSubmitIdem");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await http.CreateProcurementOrderAsync(ValidOrderBody(supplier));
        var key = "submit-" + Guid.NewGuid().ToString("N");

        using var first = await http.PostIdempotentAsync($"{OrdersRoot}/{id}/submit-approval", new { }, key);
        using var replay = await http.PostIdempotentAsync($"{OrdersRoot}/{id}/submit-approval", new { }, key);
        using var withoutKey = await http.PostAsJsonAsync($"{OrdersRoot}/{id}/submit-approval", new { });

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, replay.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal(HttpStatusCode.Forbidden, withoutKey.StatusCode);
    }

    [Fact]
    public async Task Approve_BySecondUser_ApprovesTheOrderAndTheCreatorIsRefused()
    {
        var world = await factory.SeedProcurementWorldAsync("PoApprove");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        _ = await factory.AddMatrixAsync(world.Tenant, "Purchase spend");
        var (Id, Email) = await factory.AddApproverAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var second = await factory.CreateBearerClientAsync(Email);
        var id = await owner.CreateProcurementOrderAsync(ValidOrderBody(supplier));
        using var submit = await owner.PostAsJsonAsync($"{OrdersRoot}/{id}/submit-approval", new { });

        using var self = await owner.PostAsJsonAsync($"{OrdersRoot}/{id}/approve", new { });
        var (Status, IsLocked, Total, CreatedBy) = await factory.OrderStateAsync(id);
        using var approve = await second.PostAsJsonAsync($"{OrdersRoot}/{id}/approve", new { reason = "Within budget", notes = "Checked" });
        var data = (await approve.ReadJsonAsync()).GetProperty("data");
        using var again = await second.PostAsJsonAsync($"{OrdersRoot}/{id}/approve", new { });

        Assert.Equal(HttpStatusCode.Forbidden, self.StatusCode);
        Assert.Equal(HttpStatusCode.OK, submit.StatusCode);
        Assert.Equal(("pending_approval", true), (Status, IsLocked));
        Assert.Equal(HttpStatusCode.OK, approve.StatusCode);
        Assert.Equal(("approved", false, Id.ToString()), (data.GetProperty("status").GetString(), data.GetProperty("is_locked").GetBoolean(), data.GetProperty("approved_by").GetString()));
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("approved_at").ValueKind);
        Assert.Equal(HttpStatusCode.Forbidden, again.StatusCode);
    }

    [Fact]
    public async Task Approve_WithoutABody_ApprovesTheOrder()
    {
        var world = await factory.SeedProcurementWorldAsync("PoApproveEmpty");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.PendingApproval);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await PostEmptyAsync(http, $"{OrdersRoot}/{order}/approve");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("approved", (await factory.OrderStateAsync(order)).Status);
    }

    [Theory]
    [InlineData("draft")]
    [InlineData("approved")]
    [InlineData("sent")]
    [InlineData("rejected")]
    [InlineData("cancelled")]
    public async Task Approve_IsForbiddenWhenTheOrderWaitsForNoApproval(string status)
    {
        var world = await factory.SeedProcurementWorldAsync("PoApproveStatus");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, status);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync($"{OrdersRoot}/{order}/approve", new { });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal(status, (await factory.OrderStateAsync(order)).Status);
    }

    [Fact]
    public async Task Approve_AndReject_RejectInvalidBodiesWith422()
    {
        var world = await factory.SeedProcurementWorldAsync("PoDecisionBad");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.PendingApproval);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var approve = await http.PostAsJsonAsync($"{OrdersRoot}/{order}/approve", new { reason = new string('r', 1001), notes = new string('n', 2001) });
        using var reject = await http.PostAsJsonAsync($"{OrdersRoot}/{order}/reject", new { reason = 5, delegate_to_user_id = "x" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, approve.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, reject.StatusCode);
        Assert.Equal(["notes", "reason"], await approve.ErrorKeysAsync());
        Assert.Equal(["delegate_to_user_id", "reason"], await reject.ErrorKeysAsync());
        Assert.Equal("pending_approval", (await factory.OrderStateAsync(order)).Status);
    }

    [Fact]
    public async Task Reject_UnlocksTheOrderAndCanBeDoneByTheCreator()
    {
        var world = await factory.SeedProcurementWorldAsync("PoReject");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        _ = await factory.AddMatrixAsync(world.Tenant, "Purchase spend");
        _ = await factory.AddApproverAsync(world.Tenant);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await http.CreateProcurementOrderAsync(ValidOrderBody(supplier));
        using var submit = await http.PostAsJsonAsync($"{OrdersRoot}/{id}/submit-approval", new { });

        using var reject = await http.PostAsJsonAsync($"{OrdersRoot}/{id}/reject", new { reason = "Too expensive" });
        var data = (await reject.ReadJsonAsync()).GetProperty("data");
        using var rejectAgain = await http.PostAsJsonAsync($"{OrdersRoot}/{id}/reject", new { });
        using var update = await http.PutAsJsonAsync($"{OrdersRoot}/{id}", new { notes = "X" });
        using var cancel = await http.PostAsJsonAsync($"{OrdersRoot}/{id}/cancel", new { });

        Assert.Equal(HttpStatusCode.OK, submit.StatusCode);
        Assert.Equal(HttpStatusCode.OK, reject.StatusCode);
        Assert.Equal(("rejected", false), (data.GetProperty("status").GetString(), data.GetProperty("is_locked").GetBoolean()));
        Assert.Equal(HttpStatusCode.Forbidden, rejectAgain.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, update.StatusCode);
        Assert.Equal(HttpStatusCode.OK, cancel.StatusCode);
    }

    [Theory]
    [InlineData("draft")]
    [InlineData("approved")]
    [InlineData("sent")]
    [InlineData("cancelled")]
    public async Task Reject_IsForbiddenWhenTheOrderWaitsForNoApproval(string status)
    {
        var world = await factory.SeedProcurementWorldAsync("PoRejectStatus");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, status);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await PostEmptyAsync(http, $"{OrdersRoot}/{order}/reject");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal(status, (await factory.OrderStateAsync(order)).Status);
    }

    [Theory]
    [InlineData("draft")]
    [InlineData("pending_approval")]
    [InlineData("approved")]
    [InlineData("sent")]
    [InlineData("confirmed")]
    [InlineData("rejected")]
    public async Task Cancel_CancelsTheOrderFromEveryOpenStatus(string status)
    {
        var world = await factory.SeedProcurementWorldAsync("PoCancel");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, status);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync($"{OrdersRoot}/{order}/cancel", new { reason = "No longer needed" });
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(("cancelled", false), (data.GetProperty("status").GetString(), data.GetProperty("is_locked").GetBoolean()));
        Assert.Equal("cancelled", (await factory.OrderStateAsync(order)).Status);
    }

    [Fact]
    public async Task Cancel_ReleasesTheBudgetCommitment()
    {
        var world = await factory.SeedProcurementWorldAsync("PoCancelBudget");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Approved);
        await factory.ForceAsync<PurchaseOrder>(order, nameof(PurchaseOrder.IsBudgetEncumbered), value: true);
        await factory.ForceAsync<PurchaseOrder>(order, nameof(PurchaseOrder.BudgetCommittedAmount), 55m);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var before = await http.ReadDataAsync($"{OrdersRoot}/{order}");

        using var response = await PostEmptyAsync(http, $"{OrdersRoot}/{order}/cancel");
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal((true, "55.00"), (before.GetProperty("is_budget_encumbered").GetBoolean(), before.GetProperty("budget_committed_amount").GetString()));
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal((false, "0.00"), (data.GetProperty("is_budget_encumbered").GetBoolean(), data.GetProperty("budget_committed_amount").GetString()));
    }

    [Fact]
    public async Task Cancel_ReleasesTheAgreementConsumption()
    {
        var world = await factory.SeedProcurementWorldAsync("PoCancelAgreement");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var contract = await factory.AddContractAsync(world.Tenant, supplier, configure: c => c.ChangeStatus("active"));
        var line = await factory.AddContractLineAsync(world.Tenant, contract, configure: l => l.SetCommittedQuantity(10m));
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await http.CreateProcurementOrderAsync(new { supplier_id = supplier, supplier_contract_id = contract, order_date = DateText(0), expected_delivery_date = DateText(10), lines = new[] { new { supplier_contract_line_id = line, quantity_ordered = 5 } } });
        var consumed = await factory.ContractUsageAsync(contract, line);

        using var cancel = await http.PostAsJsonAsync($"{OrdersRoot}/{id}/cancel", new { });
        var released = await factory.ContractUsageAsync(contract, line);

        Assert.Equal((50m, 5m), consumed);
        Assert.Equal(HttpStatusCode.OK, cancel.StatusCode);
        Assert.Equal((0m, 0m), released);
    }

    [Fact]
    public async Task Cancel_IsForbiddenWhenTheOrderIsCancelledOrClosed()
    {
        var world = await factory.SeedProcurementWorldAsync("PoCancelRefused");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var cancelled = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Cancelled);
        var closed = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Closed);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var again = await http.PostAsJsonAsync($"{OrdersRoot}/{cancelled}/cancel", new { });
        using var afterClose = await http.PostAsJsonAsync($"{OrdersRoot}/{closed}/cancel", new { });

        Assert.Equal(HttpStatusCode.Forbidden, again.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, afterClose.StatusCode);
        Assert.Equal("closed", (await factory.OrderStateAsync(closed)).Status);
    }

    [Fact]
    public async Task Cancel_IsRefusedWith422WhenGoodsWereReceived()
    {
        var world = await factory.SeedProcurementWorldAsync("PoCancelReceived");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent);
        var lineId = Assert.Single(await factory.LineIdsAsync(order));
        await factory.ForceAsync<PurchaseOrderLine>(lineId, nameof(PurchaseOrderLine.QuantityReceived), 4m);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync($"{OrdersRoot}/{order}/cancel", new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal(["status"], await response.ErrorKeysAsync());
        Assert.Equal("sent", (await factory.OrderStateAsync(order)).Status);
    }

    [Fact]
    public async Task Cancel_IgnoresABodyThatIsNotAnObjectWithAReason()
    {
        var world = await factory.SeedProcurementWorldAsync("PoCancelBody");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var first = await factory.AddProcurementOrderAsync(world.Tenant, supplier);
        var second = await factory.AddProcurementOrderAsync(world.Tenant, supplier);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var list = await http.PostAsJsonAsync($"{OrdersRoot}/{first}/cancel", new[] { 1, 2 });
        using var number = await http.PostAsJsonAsync($"{OrdersRoot}/{second}/cancel", new { reason = 5 });

        Assert.Equal(HttpStatusCode.OK, list.StatusCode);
        Assert.Equal(HttpStatusCode.OK, number.StatusCode);
    }

    [Fact]
    public async Task Cancel_WithAnIdempotencyKey_RunsOnlyOnce()
    {
        var world = await factory.SeedProcurementWorldAsync("PoCancelIdem");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "cancel-" + Guid.NewGuid().ToString("N");

        using var first = await http.PostIdempotentAsync($"{OrdersRoot}/{order}/cancel", new { }, key);
        using var replay = await http.PostIdempotentAsync($"{OrdersRoot}/{order}/cancel", new { }, key);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, replay.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
    }

    [Fact]
    public async Task Send_MovesAnApprovedOrderToSent()
    {
        var world = await factory.SeedProcurementWorldAsync("PoSend");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Approved);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync($"{OrdersRoot}/{order}/send", new { });
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("sent", data.GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("sent_at").ValueKind);
        Assert.Equal("sent", (await factory.OrderStateAsync(order)).Status);
    }

    [Theory]
    [InlineData("pending_approval")]
    [InlineData("rejected")]
    [InlineData("sent")]
    [InlineData("confirmed")]
    [InlineData("closed")]
    [InlineData("cancelled")]
    public async Task Send_IsRejectedWith422WhenTheStateMachineForbidsIt(string status)
    {
        var world = await factory.SeedProcurementWorldAsync("PoSendRefused");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, status);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync($"{OrdersRoot}/{order}/send", new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal(["status"], await response.ErrorKeysAsync());
        Assert.Equal(status, (await factory.OrderStateAsync(order)).Status);
    }

    [Fact]
    public async Task FullCycle_CreateSubmitApproveSendAndReadBack()
    {
        var world = await factory.SeedProcurementWorldAsync("PoCycle");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        _ = await factory.AddMatrixAsync(world.Tenant, "Purchase spend");
        var (Id, Email) = await factory.AddApproverAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var second = await factory.CreateBearerClientAsync(Email);

        var id = await owner.CreateProcurementOrderAsync(ValidOrderBody(supplier));
        using var submit = await owner.PostAsJsonAsync($"{OrdersRoot}/{id}/submit-approval", new { });
        using var approve = await second.PostAsJsonAsync($"{OrdersRoot}/{id}/approve", new { });
        using var send = await owner.PostAsJsonAsync($"{OrdersRoot}/{id}/send", new { });
        var shown = await owner.ReadDataAsync($"{OrdersRoot}/{id}");
        var sent = await owner.ReadDataAsync($"{OrdersRoot}?status=sent");

        Assert.Equal((HttpStatusCode.OK, HttpStatusCode.OK, HttpStatusCode.OK), (submit.StatusCode, approve.StatusCode, send.StatusCode));
        Assert.Equal("sent", shown.GetProperty("status").GetString());
        Assert.Equal(id.ToString(), Assert.Single(sent.EnumerateArray()).Id());
    }

    private static Task<HttpResponseMessage> PostEmptyAsync(HttpClient http, string path) =>
        http.PostAsync(new Uri(path, UriKind.Relative), new StringContent(string.Empty, Encoding.UTF8, "application/json"));
}
