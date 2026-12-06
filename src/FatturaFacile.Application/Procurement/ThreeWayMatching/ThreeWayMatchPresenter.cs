// <copyright file="ThreeWayMatchPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.Application.Procurement.ThreeWayMatching;

/// <summary>
/// Maps the three-way match logs to their resources.
/// </summary>
public static class ThreeWayMatchPresenter
{
    /// <summary>
    /// Maps a log.
    /// </summary>
    /// <param name="log">The log.</param>
    /// <param name="poNumber">The number of the purchase order.</param>
    /// <returns>The resource.</returns>
    public static ThreeWayMatchLogDto Map(ThreeWayMatchLog log, string? poNumber)
    {
        ArgumentNullException.ThrowIfNull(log);
        return new ThreeWayMatchLogDto(
            log.Id,
            log.PurchaseOrderId,
            poNumber,
            log.PurchaseReceiptId,
            log.PassiveInvoiceId,
            log.MatchStatus,
            log.PoTotalAmount,
            log.GrnTotalAmount,
            log.InvoiceTotalAmount,
            log.VarianceAmount,
            log.VariancePercentage,
            log.DiscrepancyDetails,
            log.EvaluatedAt);
    }
}
