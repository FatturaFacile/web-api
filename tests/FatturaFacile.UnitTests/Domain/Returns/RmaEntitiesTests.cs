// <copyright file="RmaEntitiesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Returns;

namespace FatturaFacile.UnitTests.Domain.Returns;

public sealed class RmaEntitiesTests
{
    private static readonly DateOnly Day = new(2026, 3, 1);

    private static readonly DateTime At = new(2026, 3, 2, 10, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Statuses_FollowTheLaravelTransitions()
    {
        Assert.Equal(["approved", "rejected"], RmaStatuses.From(RmaStatuses.Requested));
        Assert.Equal(["received", "rejected"], RmaStatuses.From(RmaStatuses.Approved));
        Assert.Equal(["inspected"], RmaStatuses.From(RmaStatuses.Received));
        Assert.Equal(["resolved", "rejected"], RmaStatuses.From(RmaStatuses.Inspected));
        Assert.Equal(["closed"], RmaStatuses.From(RmaStatuses.Resolved));
        Assert.Equal(["closed"], RmaStatuses.From(RmaStatuses.Rejected));
        Assert.Empty(RmaStatuses.From(RmaStatuses.Closed));
        Assert.Empty(RmaStatuses.From("lost"));
        Assert.True(RmaStatuses.CanMove(RmaStatuses.Requested, RmaStatuses.Approved));
        Assert.False(RmaStatuses.CanMove(RmaStatuses.Requested, RmaStatuses.Received));
        Assert.True(RmaStatuses.IsValid("received"));
        Assert.False(RmaStatuses.IsValid("lost"));
        Assert.False(RmaStatuses.IsValid(null));
        Assert.Equal(7, RmaStatuses.All.Count);
        Assert.Equal(4, RmaStatuses.Open.Count);
        Assert.DoesNotContain(RmaStatuses.Rejected, RmaStatuses.Counting);
    }

    [Fact]
    public void Rma_StartsRequestedAndFollowsItsWorkflow()
    {
        var rma = new Rma(Guid.NewGuid(), "RMA-2026-0001", "defective", Day);
        var invoice = Guid.NewGuid();
        var order = Guid.NewGuid();
        var warehouse = Guid.NewGuid();
        var approver = Guid.NewGuid();
        rma.AssignTenant(Guid.NewGuid());
        rma.SetSources(invoice, order);
        rma.Revise("wrong_item", Day.AddDays(1), windowOverridden: true, "Box open");

        Assert.Equal((RmaStatuses.Requested, invoice, order, "wrong_item", Day.AddDays(1), true, "Box open"), (rma.Status, rma.InvoiceId, rma.SalesOrderId, rma.ReasonCode, rma.RequestedOn, rma.WindowOverridden, rma.Notes));

        rma.Approve(At, approver, null);
        Assert.Equal((RmaStatuses.Approved, At, approver, null), (rma.Status, rma.ApprovedAt, rma.ApprovedBy, rma.WarehouseId));
        rma.Receive(At, warehouse);
        Assert.Equal((RmaStatuses.Received, warehouse, At), (rma.Status, rma.WarehouseId, rma.ReceivedAt));
        rma.Inspect(At);
        Assert.Equal((RmaStatuses.Inspected, At), (rma.Status, rma.InspectedAt));
        rma.Resolve(At, RmaResolutionTypes.CreditNote, 42.5m, "NC-1", "Done");
        Assert.Equal((RmaStatuses.Resolved, RmaResolutionTypes.CreditNote, 42.5m, "NC-1", "Done"), (rma.Status, rma.ResolutionType, rma.RefundAmount, rma.CreditNoteReference, rma.ResolutionNotes));
        rma.Close(At);
        Assert.Equal((RmaStatuses.Closed, At), (rma.Status, rma.ClosedAt));
        rma.SetNotes(null);
        Assert.Null(rma.Notes);
    }

    [Fact]
    public void Rma_KeepsTheWarehouseOnAnApprovalWithoutOne_AndRecordsARefusal()
    {
        var rma = new Rma(Guid.NewGuid(), "RMA-2026-0002", "other", Day);
        var warehouse = Guid.NewGuid();

        rma.Approve(At, null, warehouse);
        rma.Approve(At, null, null);
        rma.Reject(At, "Not ours");

        Assert.Equal((warehouse, RmaStatuses.Rejected, "Not ours", At), (rma.WarehouseId, rma.Status, rma.RejectionReason, rma.RejectedAt));
    }

    [Fact]
    public void Rma_RefusesWhatIsOutOfRange()
    {
        var rma = new Rma(Guid.NewGuid(), "RMA-2026-0003", "other", Day);

        _ = Assert.Throws<ArgumentOutOfRangeException>(() => rma.Resolve(At, "gift", 1m, null, null));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => rma.Resolve(At, RmaResolutionTypes.Refund, -1m, null, null));
        rma.Resolve(At, RmaResolutionTypes.Repair, null, null, null);
        Assert.Equal((RmaStatuses.Resolved, null, null), (rma.Status, rma.RefundAmount, rma.CreditNoteReference));
        Assert.Equal(4, RmaResolutionTypes.All.Count);
    }

    [Fact]
    public void Line_KeepsItsQuantitiesAndItsInspection()
    {
        var line = new RmaLine(Guid.NewGuid(), Guid.NewGuid(), "Router", 3m, 90m);
        var item = Guid.NewGuid();
        var order = Guid.NewGuid();
        var supplier = Guid.NewGuid();
        var warehouse = Guid.NewGuid();
        var movement = Guid.NewGuid();
        line.AssignTenant(Guid.NewGuid());
        line.SetSources(item, order);
        line.SetDetails("SN", "LOT", "defective");
        line.RecordReceipt(2m);
        line.RecordInspection(1.5m, RmaDispositions.ReturnToSupplier, supplier, "Cracked", warehouse, movement);

        Assert.Equal((item, order, "SN", "LOT", "defective", 2m), (line.InvoiceItemId, line.SalesOrderItemId, line.SerialNumber, line.LotNumber, line.ReasonCode, line.QuantityReceived));
        Assert.Equal((1.5m, RmaDispositions.ReturnToSupplier, supplier, "Cracked", warehouse, movement), (line.QuantityInspected, line.Disposition, line.SupplierId, line.InspectionNotes, line.DispositionWarehouseId, line.StockMovementId));

        line.RecordInspection(1m, RmaDispositions.Scrap, supplier, null, null, null);
        Assert.Equal((RmaDispositions.Scrap, null), (line.Disposition, line.SupplierId));
    }

    [Fact]
    public void Line_RefusesWhatIsOutOfRange()
    {
        var line = new RmaLine(Guid.NewGuid(), Guid.NewGuid(), "Router", 2m, 10m);
        line.RecordReceipt(1m);

        _ = Assert.Throws<ArgumentOutOfRangeException>(() => line.RecordReceipt(-1m));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => line.RecordReceipt(2.5m));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => line.RecordInspection(0m, RmaDispositions.Restock, null, null, null, null));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => line.RecordInspection(1.5m, RmaDispositions.Restock, null, null, null, null));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => line.RecordInspection(1m, "bin", null, null, null, null));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => new RmaLine(Guid.NewGuid(), Guid.NewGuid(), "X", 0m, 1m));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => new RmaLine(Guid.NewGuid(), Guid.NewGuid(), "X", 1m, -1m));
        Assert.Equal(["restock", "return_to_supplier"], RmaDispositions.Stocking);
        Assert.Equal(4, RmaDispositions.All.Count);
    }
}
