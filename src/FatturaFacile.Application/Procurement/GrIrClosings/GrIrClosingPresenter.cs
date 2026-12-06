// <copyright file="GrIrClosingPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.Application.Procurement.GrIrClosings;

/// <summary>
/// Builds the response models of the GR/IR closings (Laravel "GrIrClosingRunResource"): quantities with four decimals, rates and
/// prices with six, amounts with two.
/// </summary>
public static class GrIrClosingPresenter
{
    private const int QuantityScale = 4;
    private const int PriceScale = 6;

    /// <summary>
    /// Maps a closing.
    /// </summary>
    /// <param name="run">The closing.</param>
    /// <param name="lines">The lines, or <see langword="null"/> when they are not loaded.</param>
    /// <returns>The response model.</returns>
    public static GrIrClosingRunDto MapRun(GrIrClosingRun run, IReadOnlyList<GrIrClosingLine>? lines)
    {
        ArgumentNullException.ThrowIfNull(run);
        return new GrIrClosingRunDto(
            run.Id,
            run.PeriodKey,
            run.PeriodEnd,
            run.Status,
            run.ReversalStatus,
            run.ReversalDate,
            run.AccountingStandard,
            run.ClearingAccountCode,
            run.AccruedAccountCode,
            run.Currency,
            ProcurementDecimal.Text(run.TotalAmount),
            run.LineCount,
            run.JournalEntryId,
            run.ReversalJournalEntryId,
            run.PostedAt,
            run.ReversedAt,
            run.ReversalReason,
            lines is null ? null : [.. lines.Select(MapLine)]);
    }

    /// <summary>
    /// Maps an accrual line of a preview.
    /// </summary>
    /// <param name="line">The accrual line.</param>
    /// <returns>The response model.</returns>
    public static GrIrAccrualLineDto MapAccrual(GrIrAccrualLine line)
    {
        ArgumentNullException.ThrowIfNull(line);
        var item = line.Item;
        return new GrIrAccrualLineDto(
            item.PurchaseOrderId,
            item.PurchaseOrderLineId,
            item.SupplierId,
            item.Currency,
            ProcurementDecimal.Text(line.ExchangeRate, PriceScale),
            ProcurementDecimal.Text(item.OrderedQuantity, QuantityScale),
            ProcurementDecimal.Text(item.ReceivedQuantity, QuantityScale),
            ProcurementDecimal.Text(item.ReturnedQuantity, QuantityScale),
            ProcurementDecimal.Text(item.InvoicedQuantity, QuantityScale),
            ProcurementDecimal.Text(line.OpenQuantity, QuantityScale),
            ProcurementDecimal.Text(line.OverInvoicedQuantity, QuantityScale),
            ProcurementDecimal.Text(item.UnitPrice, PriceScale),
            ProcurementDecimal.Text(line.Amount),
            ProcurementDecimal.Text(line.AmountBase));
    }

    private static GrIrClosingLineDto MapLine(GrIrClosingLine line) =>
        new(
            line.Id,
            line.PurchaseOrderId,
            line.PurchaseOrderLineId,
            line.SupplierId,
            line.Currency,
            ProcurementDecimal.Text(line.ExchangeRate, PriceScale),
            ProcurementDecimal.Text(line.OrderedQuantity, QuantityScale),
            ProcurementDecimal.Text(line.ReceivedQuantity, QuantityScale),
            ProcurementDecimal.Text(line.ReturnedQuantity, QuantityScale),
            ProcurementDecimal.Text(line.InvoicedQuantity, QuantityScale),
            ProcurementDecimal.Text(line.OpenQuantity, QuantityScale),
            ProcurementDecimal.Text(line.OverInvoicedQuantity, QuantityScale),
            ProcurementDecimal.Text(line.UnitPrice, PriceScale),
            ProcurementDecimal.Text(line.Amount),
            ProcurementDecimal.Text(line.AmountBase));
}
