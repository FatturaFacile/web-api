// <copyright file="InventoryLandedCostReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.LandedCosts;

/// <summary>
/// Builds the <see cref="InventoryLandedCostDocumentDto"/> of landed cost documents (the legacy "LandedCostDocumentResource").
/// </summary>
/// <param name="links">The receipts of the documents.</param>
/// <param name="receipts">The purchase receipts.</param>
/// <param name="allocations">The stored shares.</param>
/// <param name="revaluations">The revaluations.</param>
public sealed class InventoryLandedCostReader(
    IRepository<InventoryLandedCostReceipt> links,
    IRepository<PurchaseReceipt> receipts,
    IRepository<InventoryLandedCostAllocation> allocations,
    IRepository<InventoryRevaluation> revaluations)
{
    /// <summary>
    /// Presents documents.
    /// </summary>
    /// <param name="documents">The documents.</param>
    /// <param name="preview">The live preview of the shares, shown instead of the stored ones (a single draft), or <see langword="null"/>.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The DTOs, in the order of the documents.</returns>
    public Task<IReadOnlyList<InventoryLandedCostDocumentDto>> PresentAsync(IReadOnlyList<InventoryLandedCostDocument> documents, IReadOnlyList<LandedCostLine>? preview, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(documents);
        return PresentCoreAsync(documents, preview, cancellationToken);
    }

    private static LandedCostAllocationDto ToDto(InventoryLandedCostAllocation a) =>
        new(a.PurchaseReceiptId, a.StockItemId, a.LotId, a.CostLayerId, a.ValuationMethod, a.BasisValue, a.AllocatedAmount, a.ToInventoryAmount, a.ToCogsAmount, a.ToVarianceAmount);

    private static LandedCostRevaluationDto? RevaluationOf(InventoryLandedCostDocument document, Dictionary<Guid, InventoryRevaluation> rows) =>
        document.RevaluationId is { } id && rows.TryGetValue(id, out var revaluation)
            ? new LandedCostRevaluationDto(revaluation.Id, revaluation.TotalInventoryDelta, revaluation.TotalCogsDelta, revaluation.TotalVarianceDelta, revaluation.JournalEntryId)
            : null;

    private async Task<IReadOnlyList<InventoryLandedCostDocumentDto>> PresentCoreAsync(IReadOnlyList<InventoryLandedCostDocument> documents, IReadOnlyList<LandedCostLine>? preview, CancellationToken cancellationToken)
    {
        var ids = documents.Select(d => d.Id).ToArray();
        var linkRows = ids.Length == 0 ? [] : await links.ListAsync(l => ids.Contains(l.DocumentId), cancellationToken).ConfigureAwait(false);
        var receiptIds = linkRows.Select(l => l.PurchaseReceiptId).Distinct().ToArray();
        var numbers = receiptIds.Length == 0
            ? []
            : (await receipts.ListAsync(r => receiptIds.Contains(r.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(r => r.Id, r => r.ReceiptNumber);
        var shareRows = ids.Length == 0 ? [] : await allocations.ListAsync(a => ids.Contains(a.DocumentId), cancellationToken).ConfigureAwait(false);
        var revaluationIds = documents.Where(d => d.RevaluationId != null).Select(d => d.RevaluationId!.Value).ToArray();
        var revaluationRows = revaluationIds.Length == 0 ? [] : (await revaluations.ListAsync(r => revaluationIds.Contains(r.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(r => r.Id);
        return
        [
            .. documents.Select(d => new InventoryLandedCostDocumentDto(
                d.Id,
                d.Number,
                d.Status,
                d.CostType,
                d.AllocationKey,
                d.Currency,
                d.ExchangeRate,
                d.TotalAmount,
                d.DocumentDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                d.SupplierInvoiceId,
                d.Notes,
                [.. linkRows.Where(l => l.DocumentId == d.Id).OrderBy(l => l.Id).Select(l => new LandedCostReceiptDto(l.PurchaseReceiptId, numbers.GetValueOrDefault(l.PurchaseReceiptId)))],
                preview is null ? [.. shareRows.Where(a => a.DocumentId == d.Id).OrderBy(a => a.Id).Select(ToDto)] : [.. preview.Select(p => p.ToDto())],
                d.JournalEntryId,
                d.AppliedAt,
                d.ReversalOfId,
                d.ReversedAt,
                d.ReversalReason,
                RevaluationOf(d, revaluationRows),
                d.CreatedBy,
                d.CreatedAt,
                d.UpdatedAt)),
        ];
    }
}
