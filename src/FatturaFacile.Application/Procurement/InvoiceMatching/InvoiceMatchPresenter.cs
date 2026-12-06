// <copyright file="InvoiceMatchPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// Maps the entities of the invoice matching to their resources.
/// </summary>
public static class InvoiceMatchPresenter
{
    /// <summary>
    /// Maps a run.
    /// </summary>
    /// <param name="run">The run.</param>
    /// <param name="invoice">The invoice, or <see langword="null"/>.</param>
    /// <param name="documents">The name of the supplier and the number of the order.</param>
    /// <param name="detail">The lines and the resolutions, or <see langword="null"/> in a list.</param>
    /// <returns>The resource.</returns>
    public static InvoiceMatchRunDto MapRun(InvoiceMatchingRun run, PassiveInvoice? invoice, (string? SupplierName, string? PoNumber) documents, (IReadOnlyList<InvoiceMatchLineDto> Lines, IReadOnlyList<InvoiceMatchResolutionDto> Resolutions)? detail)
    {
        ArgumentNullException.ThrowIfNull(run);
        return new InvoiceMatchRunDto(
            run.Id,
            run.PassiveInvoiceId,
            invoice?.InvoiceNumber,
            invoice?.Date,
            invoice?.DueDate,
            invoice?.TotalAmount,
            run.SupplierId,
            documents.SupplierName,
            run.PurchaseOrderId,
            documents.PoNumber,
            run.MatchType,
            run.Status,
            run.IsBlocking,
            run.Trigger,
            run.ReferenceSource,
            run.ReferenceValue,
            run.Currency,
            run.OrderedTotal,
            run.ReceivedTotal,
            run.InvoicedTotal,
            run.VarianceAmount,
            run.VariancePercent,
            run.GrIrAmount,
            run.PriceVarianceAmount,
            run.LineCount,
            run.DiscrepancyCount,
            run.IsCurrent,
            run.Reasons ?? "[]",
            run.ToleranceSnapshot ?? "[]",
            run.EvaluatedAt,
            run.BlockedAt,
            run.ReleasedAt,
            detail?.Lines,
            detail?.Resolutions);
    }

    /// <summary>
    /// Maps a line.
    /// </summary>
    /// <param name="line">The line.</param>
    /// <returns>The resource.</returns>
    public static InvoiceMatchLineDto MapLine(InvoiceMatchLine line)
    {
        ArgumentNullException.ThrowIfNull(line);
        return new InvoiceMatchLineDto(
            line.Id,
            line.LineNumber,
            line.Description,
            line.PurchaseOrderLineId,
            line.PassiveInvoiceLineId,
            line.Status,
            line.IsBlocking,
            line.ReceiptRequired,
            line.OrderedQuantity,
            line.ReceivedQuantity,
            line.PreviouslyInvoicedQuantity,
            line.InvoicedQuantity,
            line.OrderedUnitPrice,
            line.InvoicedUnitPrice,
            line.QuantityVariance,
            line.PriceVariance,
            line.PriceVariancePercent,
            line.AmountVariance,
            line.AllowedQuantityVariance,
            line.AllowedAmountVariance,
            line.GrIrAmount,
            line.ToleranceRuleId,
            line.Reasons ?? "[]");
    }

    /// <summary>
    /// Maps a resolution.
    /// </summary>
    /// <param name="resolution">The resolution.</param>
    /// <param name="actorName">The name of the user who took the action.</param>
    /// <returns>The resource.</returns>
    public static InvoiceMatchResolutionDto MapResolution(InvoiceMatchResolution resolution, string? actorName)
    {
        ArgumentNullException.ThrowIfNull(resolution);
        return new InvoiceMatchResolutionDto(
            resolution.Id,
            resolution.RunId,
            resolution.Action,
            resolution.FromStatus,
            resolution.ToStatus,
            resolution.Reason,
            resolution.ActorId,
            actorName,
            resolution.Context ?? "[]",
            resolution.ResolvedAt);
    }

    /// <summary>
    /// Maps a tolerance rule.
    /// </summary>
    /// <param name="rule">The rule.</param>
    /// <returns>The resource.</returns>
    public static InvoiceMatchToleranceRuleDto MapRule(InvoiceMatchToleranceRule rule)
    {
        ArgumentNullException.ThrowIfNull(rule);
        return new InvoiceMatchToleranceRuleDto(
            rule.Id,
            rule.Name,
            rule.Scope,
            rule.SupplierId,
            rule.ItemCategory,
            rule.MatchType,
            rule.Priority,
            rule.PriceTolerancePercent,
            rule.PriceToleranceAmount,
            rule.QuantityTolerancePercent,
            rule.QuantityToleranceAmount,
            rule.Currency,
            rule.IsActive,
            rule.Notes,
            rule.CreatedAt);
    }

    /// <summary>
    /// Builds the dashboard figures from the current runs.
    /// </summary>
    /// <param name="runs">The current runs.</param>
    /// <returns>The figures.</returns>
    public static InvoiceMatchSummaryDto Summarize(IReadOnlyList<InvoiceMatchingRun> runs)
    {
        ArgumentNullException.ThrowIfNull(runs);
        var byStatus = InvoiceMatchStatuses.All.ToDictionary(status => status, status => runs.Count(r => string.Equals(r.Status, status, StringComparison.Ordinal)), StringComparer.Ordinal);
        var blockedAmount = runs.Where(r => r.IsBlocking).Sum(r => r.InvoicedTotal);
        var cleared = runs.Where(r => !r.IsBlocking).Sum(r => r.GrIrAmount);
        var automatic = byStatus[InvoiceMatchStatuses.Matched] + byStatus[InvoiceMatchStatuses.WithinTolerance];
        var rate = runs.Count == 0 ? 0m : decimal.Round(automatic * 100m / runs.Count, 1, MidpointRounding.AwayFromZero);
        return new InvoiceMatchSummaryDto(
            runs.Count,
            byStatus,
            byStatus[InvoiceMatchStatuses.BlockedDiscrepancy] + byStatus[InvoiceMatchStatuses.PendingCreditNote],
            ProcurementDecimal.Text(blockedAmount),
            rate,
            ProcurementDecimal.Text(cleared));
    }
}
