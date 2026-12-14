// <copyright file="TransferOrderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.UnitTests.Domain.Inventory;

public sealed class TransferOrderTests
{
    private static readonly DateTime Moment = new(2026, 6, 15, 10, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void NewOrder_IsADraftBetweenTwoWarehouses()
    {
        var source = Guid.NewGuid();
        var destination = Guid.NewGuid();

        var order = new TransferOrder("TO-2026-0007", source, destination, TransferOrder.InterWarehouse);
        order.AssignTenant(Guid.Empty);
        order.AssignCompany(Guid.Empty);

        Assert.Equal(("TO-2026-0007", source, destination, TransferOrder.Draft, TransferOrder.InterWarehouse), (order.TransferNumber, order.SourceWarehouseId, order.DestinationWarehouseId, order.Status, order.Purpose));
        Assert.Equal((Guid.Empty, Guid.Empty), (order.TenantId, order.CompanyId));
        Assert.Contains(TransferOrder.Draft, TransferOrder.Statuses);
        Assert.Equal(8, TransferOrder.Statuses.Count);
    }

    [Fact]
    public void Request_StoresTheWishesOfTheRequester()
    {
        var order = NewOrder();

        order.Request(new DateOnly(2026, 7, 1), "urgent", isInterCompany: true);

        Assert.Equal((new DateOnly(2026, 7, 1), "urgent", true), (order.RequestedDate, order.Notes, order.IsInterCompany));
    }

    [Fact]
    public void IsIn_ComparesTheStatusWithTheList()
    {
        var order = NewOrder();

        Assert.True(order.IsIn(TransferOrder.Approved, TransferOrder.Draft));
        Assert.False(order.IsIn(TransferOrder.Approved));
        _ = Assert.Throws<ArgumentNullException>(() => order.IsIn(null!));
    }

    [Fact]
    public void Lifecycle_GoesFromApprovalToShipmentAndReceipt()
    {
        var order = NewOrder();
        var user = Guid.NewGuid();
        var transit = Guid.NewGuid();

        order.Approve(user, Moment);
        order.Ship(transit, user, Moment.AddHours(1));
        order.ReceivePartially(user);
        var partial = order.Status;
        order.CompleteReceipt(hasDiscrepancies: false, user, Moment.AddDays(1));
        var received = order.Status;
        order.Close(Moment.AddDays(2));

        Assert.Equal(TransferOrder.PartiallyReceived, partial);
        Assert.Equal(TransferOrder.Received, received);
        Assert.Equal((TransferOrder.Closed, user, (DateTime?)Moment, user, (DateTime?)Moment.AddHours(1), transit), (order.Status, order.ApprovedBy, order.ApprovedAt, order.ShippedBy, order.ShippedAt, order.TransitBinId));
        Assert.Equal((user, (DateTime?)Moment.AddDays(1), (DateTime?)Moment.AddDays(2)), (order.ReceivedBy, order.ReceivedAt, order.ClosedAt));
    }

    [Fact]
    public void CompleteReceipt_WithDiscrepancies_WaitsForAManager()
    {
        var order = NewOrder();

        order.CompleteReceipt(hasDiscrepancies: true, userId: null, Moment);

        Assert.Equal(TransferOrder.DiscrepancyPending, order.Status);
    }

    [Fact]
    public void CancelAndLinkDocuments_ChangeTheOrder()
    {
        var order = NewOrder();
        var note = Guid.NewGuid();
        var invoice = Guid.NewGuid();

        order.LinkDocuments(note, invoice);
        order.Cancel();

        Assert.Equal((note, invoice, TransferOrder.Cancelled), (order.DeliveryNoteId, order.InterCompanyInvoiceId, order.Status));
    }

    [Fact]
    public void Line_TracksWhatIsShippedReceivedAndDamaged()
    {
        var line = new TransferOrderLine(Guid.NewGuid(), Guid.NewGuid(), lotId: null, 10m);
        line.AssignTenant(Guid.Empty);

        line.Ship();
        line.Receive(6m, 1m, "box crushed");
        line.Receive(1m, 0m, reason: null);

        Assert.Equal((10m, 10m, 7m, 1m, 2m, "box crushed"), (line.Quantity, line.QuantityShipped, line.QuantityReceived, line.QuantityDamaged, line.Outstanding, line.DiscrepancyReason));
        Assert.Equal(Guid.Empty, line.TenantId);
    }

    [Fact]
    public void Settle_KeepsTheReasonOnlyWhileSomethingIsWrong()
    {
        var line = new TransferOrderLine(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), 4m);
        line.Receive(0m, 0m, "short");

        line.Settle(3m);
        var kept = line.DiscrepancyReason;
        line.Settle(0m);

        Assert.Equal("short", kept);
        Assert.Equal((0m, null), (line.DiscrepancyQty, line.DiscrepancyReason));
    }

    [Fact]
    public void LineLot_CountsWhatIsStillOnTheTransitBin()
    {
        var lot = new TransferOrderLineLot(Guid.NewGuid(), Guid.NewGuid(), 5m);
        lot.AssignTenant(Guid.Empty);

        lot.AddShipped(5m);
        lot.MarkReceived(4m);
        lot.MarkResolved(2m);

        Assert.Equal((10m, 4m, 2m, 4m, Guid.Empty), (lot.QuantityShipped, lot.QuantityReceived, lot.QuantityResolved, lot.Open, lot.TenantId));
    }

    [Fact]
    public void Discrepancy_WaitsForAManagerUntilResolved()
    {
        var manager = Guid.NewGuid();
        var discrepancy = new TransferDiscrepancy(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), 3m, 2m, 1m, "lost");
        discrepancy.AssignTenant(Guid.Empty);

        Assert.Equal((TransferDiscrepancy.PendingApproval, 3m, 2m, 1m, "lost"), (discrepancy.Status, discrepancy.DiscrepancyQty, discrepancy.ShortageQty, discrepancy.DamageQty, discrepancy.DiscrepancyReason));
        discrepancy.Resolve(TransferDiscrepancy.CarrierClaim, manager, Moment);

        Assert.Equal((TransferDiscrepancy.CarrierClaim, manager, (DateTime?)Moment), (discrepancy.Status, discrepancy.ResolvedBy, discrepancy.ResolvedAt));
    }

    [Fact]
    public void TerminalScan_KeepsTheAnswerForAResend()
    {
        var user = Guid.NewGuid();
        var scan = new StockTerminalScan("TERM-1", "scan-1", StockTerminalScan.Receipt, user, "{}");
        scan.AssignTenant(Guid.Empty);

        Assert.Null(scan.ResultJson);
        scan.Complete(/*lang=json,strict*/ "{\"movement_id\":1}");

        Assert.Equal(("TERM-1", "scan-1", "receipt", user, "{}", /*lang=json,strict*/ "{\"movement_id\":1}", Guid.Empty), (scan.DeviceId, scan.ClientScanId, scan.Operation, scan.UserId, scan.PayloadJson, scan.ResultJson, scan.TenantId));
        Assert.Equal(("pick", "transfer", "count"), (StockTerminalScan.Pick, StockTerminalScan.Transfer, StockTerminalScan.Count));
    }

    private static TransferOrder NewOrder() => new("TO-2026-0001", Guid.NewGuid(), Guid.NewGuid(), TransferOrder.InterWarehouse);
}
