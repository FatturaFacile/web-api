// <copyright file="SrmPipelineReaderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Srm;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class SrmPipelineReaderTests : IDisposable
{
    private static readonly DateOnly Today = new(2026, 12, 1);
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Requisitions_CountsThePendingOnesWithTheirValueAndTheApprovedOnes()
    {
        _harness.AddRequisition(status: RequisitionStatuses.PendingApproval, configure: r => r.SetTotal(100.5m));
        _harness.AddRequisition(status: RequisitionStatuses.PendingApproval, configure: r => r.SetTotal(50m));
        _harness.AddRequisition(status: RequisitionStatuses.Approved);
        _harness.AddRequisition(status: RequisitionStatuses.Draft);

        var result = await Reader().RequisitionsAsync(CancellationToken.None);

        Assert.Equal(new SrmRequisitionsDto(2, "150.50", 1), result);
    }

    [Fact]
    public async Task Requisitions_AreZeroWhenThereAreNone() =>
        Assert.Equal(new SrmRequisitionsDto(0, "0.00", 0), await Reader().RequisitionsAsync(CancellationToken.None));

    [Fact]
    public async Task Rfqs_CountsTheOpenOnesTheOnesAwaitingAwardAndTheOnesClosingWithinThreeDays()
    {
        _ = _harness.AddRfqDocument("R1", RfqStatuses.Published, "2026-12-03");
        _ = _harness.AddRfqDocument("R2", RfqStatuses.UnderEvaluation, "2026-12-04");
        _ = _harness.AddRfqDocument("R3", RfqStatuses.BiddingOpen, "2026-12-20");
        _ = _harness.AddRfqDocument("R4", RfqStatuses.Awarded, "2026-12-02");
        _ = _harness.AddRfqDocument("R5", RfqStatuses.Issued, "2026-11-30");

        var result = await Reader().RfqsAsync(Today, CancellationToken.None);

        Assert.Equal(new SrmRfqsDto(4, 1, 2), result);
    }

    [Fact]
    public async Task Receipts_CountsThePendingInspectionsAndTheOrdersWaitingForAnInvoice()
    {
        var supplier = _harness.AddSupplier();
        var live = _harness.AddCommittedOrder(supplier.Id, "PO-1", "2026-11-01", 50m);
        var liveLine = _harness.AddPricedLine(live, 5m, 10m);
        ProcurementHarness.SetProperty(liveLine, nameof(PurchaseOrderLine.QuantityReceived), 5m);
        var cancelled = _harness.AddCommittedOrder(supplier.Id, "PO-2", "2026-11-01", 50m, PurchaseOrderStatus.Cancelled);
        var cancelledLine = _harness.AddPricedLine(cancelled, 5m, 10m);
        ProcurementHarness.SetProperty(cancelledLine, nameof(PurchaseOrderLine.QuantityReceived), 5m);
        var untouched = _harness.AddCommittedOrder(supplier.Id, "PO-3", "2026-11-01", 50m);
        _ = _harness.AddPricedLine(untouched, 5m, 10m);
        var receipt = _harness.AddPurchaseReceipt(live);
        receipt.Describe(null, null, true, null, null);
        _ = _harness.AddPurchaseReceipt(live, "RCV-2");

        var result = await Reader().ReceiptsAsync(CancellationToken.None);

        Assert.Equal(new SrmReceiptsDto(1, 1), result);
    }

    [Fact]
    public async Task Receipts_WithoutLiveOrdersNothingAwaitsAnInvoice() =>
        Assert.Equal(new SrmReceiptsDto(0, 0), await Reader().ReceiptsAsync(CancellationToken.None));

    private SrmPipelineReader Reader() => _harness.Service<SrmPipelineReader>();
}
