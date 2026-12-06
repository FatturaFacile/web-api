// <copyright file="RequisitionAssemblerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Buying.Requisitions;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Buying;

public sealed class RequisitionAssemblerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public void Header_MapsTheStoredFieldsWithoutRelations()
    {
        var requisition = _harness.AddRequisition(costCenter: Guid.NewGuid(), configure: r => r.SetTotal(75m));

        var dto = RequisitionAssembler.Header(requisition);

        Assert.Equal((requisition.Id, "PR-0001", "Office", "EUR", 75m, "draft"), (dto.Id, dto.RequisitionNumber, dto.Title, dto.Currency, dto.TotalEstimatedAmount, dto.Status));
        Assert.Equal((requisition.RequesterUserId, requisition.RequestedDeliveryDate, requisition.CostCenterId), (dto.RequestorUserId, dto.RequiredByDate, dto.CostCenterId));
        Assert.Null(dto.Lines);
        Assert.Null(dto.ApprovalSteps);
    }

    [Fact]
    public void Header_NullRequisition_Throws() =>
        Assert.Throws<ArgumentNullException>(() => RequisitionAssembler.Header(null!));

    [Fact]
    public async Task Assemble_LoadsTheLinesTheHistoryAndTheDocumentLinks()
    {
        var requisition = _harness.AddRequisition();
        _ = _harness.AddRequisitionLine(requisition, "B", 1m, 1m);
        var first = _harness.AddRequisitionLine(requisition, "A", 2m, 3m);
        _harness.Repository<RequisitionApprovalLog>().Items.Add(Log(requisition, 0, RequisitionApprovalLog.Submitted, _harness.Now.AddMinutes(5)));
        _harness.Repository<RequisitionApprovalLog>().Items.Add(Log(requisition, 0, RequisitionApprovalLog.BudgetChecked, _harness.Now));
        _harness.Repository<RequisitionDocumentLink>().Items.Add(new RequisitionDocumentLink(requisition.Id, first.Id, RequisitionDocumentLink.OrderTarget, Guid.NewGuid(), "PO-1", 1m));

        var dto = await Assembler().AssembleAsync(requisition, withSteps: false, CancellationToken.None);

        Assert.Equal(["B", "A"], dto.Lines!.Select(l => l.Description));
        Assert.Equal([RequisitionApprovalLog.BudgetChecked, RequisitionApprovalLog.Submitted], dto.ApprovalLogs!.Select(l => l.Action));
        Assert.Equal("PO-1", Assert.Single(dto.DocumentLinks!).TargetDocumentNumber);
        Assert.Null(dto.ApprovalSteps);
    }

    [Fact]
    public async Task Assemble_WithStepsReportsEachTierAsDecidedPendingOrUpcoming()
    {
        var requisition = _harness.AddRequisition();
        _ = _harness.AddRequisitionLine(requisition, "Big", 1m, 20000m);
        _harness.StartApproval(requisition);
        requisition.AdvanceTo(2);
        var approver = Guid.NewGuid();
        var log = Log(requisition, 1, RequisitionApprovalLog.Approved, _harness.Now);
        log.SetDetails(approver, "ok", null, null, null);
        _harness.Repository<RequisitionApprovalLog>().Items.Add(log);

        var dto = await Assembler().AssembleAsync(requisition, withSteps: true, CancellationToken.None);

        var steps = dto.ApprovalSteps!;
        Assert.Equal([1, 2, 3], steps.Select(s => s.Level));
        Assert.Equal(["approved", "pending", "upcoming"], steps.Select(s => s.Status));
        Assert.Equal((approver, "ok"), (steps[0].DecidedByUserId, steps[0].Comment));
        Assert.Null(steps[1].DecidedByUserId);
    }

    [Fact]
    public async Task Assemble_AnApprovedRequisitionHasNoPendingStep()
    {
        var requisition = _harness.AddRequisition();
        _ = _harness.AddRequisitionLine(requisition, "Small", 1m, 10m);
        _harness.StartApproval(requisition);
        requisition.Approve(_harness.Now);

        var dto = await Assembler().AssembleAsync(requisition, withSteps: true, CancellationToken.None);

        Assert.Equal("upcoming", Assert.Single(dto.ApprovalSteps!).Status);
    }

    [Fact]
    public async Task Assemble_NullRequisition_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Assembler().AssembleAsync(null!, withSteps: true, CancellationToken.None));

    private static RequisitionApprovalLog Log(PurchaseRequisition requisition, int level, string action, DateTime at) =>
        new(requisition.Id, level, action, "web", at);

    private RequisitionAssembler Assembler() => _harness.Service<RequisitionAssembler>();
}
