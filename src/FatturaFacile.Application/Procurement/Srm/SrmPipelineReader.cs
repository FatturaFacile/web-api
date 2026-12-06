// <copyright file="SrmPipelineReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.Srm;

/// <summary>
/// Reads the purchasing pipeline figures of the SRM dashboard: requisitions, requests for quotation and goods receipts (Laravel
/// "SrmDashboardService").
/// </summary>
/// <param name="requisitions">The purchase requisitions.</param>
/// <param name="rfqs">The requests for quotation.</param>
/// <param name="receipts">The goods receipts.</param>
/// <param name="orders">The purchase orders.</param>
/// <param name="lines">The purchase order lines.</param>
public sealed class SrmPipelineReader(
    IRepository<PurchaseRequisition> requisitions,
    IRepository<Rfq> rfqs,
    IRepository<PurchaseReceipt> receipts,
    IRepository<PurchaseOrder> orders,
    IRepository<PurchaseOrderLine> lines)
{
    private static readonly string[] OpenRfqStatuses =
    [
        RfqStatuses.Issued,
        RfqStatuses.Published,
        RfqStatuses.BiddingOpen,
        RfqStatuses.UnderEvaluation,
    ];

    /// <summary>
    /// Counts the requisitions that wait for approval or for sourcing.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The figures.</returns>
    public Task<SrmRequisitionsDto> RequisitionsAsync(CancellationToken cancellationToken) => RequisitionsCoreAsync(cancellationToken);

    /// <summary>
    /// Counts the open requests for quotation, those awaiting an award and those that expire in three days.
    /// </summary>
    /// <param name="today">Today, in the time zone of the tenant.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The figures.</returns>
    public Task<SrmRfqsDto> RfqsAsync(DateOnly today, CancellationToken cancellationToken) => RfqsCoreAsync(today, cancellationToken);

    /// <summary>
    /// Counts the receipts that wait for inspection and the orders that wait for their invoice.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The figures.</returns>
    public Task<SrmReceiptsDto> ReceiptsAsync(CancellationToken cancellationToken) => ReceiptsCoreAsync(cancellationToken);

    private async Task<SrmRequisitionsDto> RequisitionsCoreAsync(CancellationToken cancellationToken)
    {
        var pending = await requisitions.ListAsync(r => r.Status == RequisitionStatuses.PendingApproval, cancellationToken).ConfigureAwait(false);
        var approved = await requisitions.CountAsync(r => r.Status == RequisitionStatuses.Approved, cancellationToken).ConfigureAwait(false);
        return new SrmRequisitionsDto(pending.Count, ProcurementDecimal.Text(pending.Sum(r => r.TotalEstimatedAmount)), approved);
    }

    private async Task<SrmRfqsDto> RfqsCoreAsync(DateOnly today, CancellationToken cancellationToken)
    {
        var horizon = today.AddDays(3);
        var open = await rfqs.ListAsync(r => OpenRfqStatuses.Contains(r.Status), cancellationToken).ConfigureAwait(false);
        return new SrmRfqsDto(
            open.Count,
            open.Count(r => string.Equals(r.Status, RfqStatuses.UnderEvaluation, StringComparison.Ordinal)),
            open.Count(r => r.ResponseDeadline >= today && r.ResponseDeadline <= horizon));
    }

    private async Task<SrmReceiptsDto> ReceiptsCoreAsync(CancellationToken cancellationToken)
    {
        var pending = await receipts.CountAsync(r => r.InspectionStatus == PurchaseReceipt.PendingInspection, cancellationToken).ConfigureAwait(false);
        var live = await orders.ListAsync(o => o.Status != PurchaseOrderStatus.Cancelled && o.Status != PurchaseOrderStatus.Rejected, cancellationToken).ConfigureAwait(false);
        var ids = live.Select(o => o.Id).ToList();
        var waiting = ids.Count == 0
            ? []
            : await lines.ListAsync(l => ids.Contains(l.PurchaseOrderId) && l.QuantityReceived > l.QuantityInvoiced, cancellationToken).ConfigureAwait(false);
        return new SrmReceiptsDto(pending, waiting.Select(l => l.PurchaseOrderId).Distinct().Count());
    }
}
