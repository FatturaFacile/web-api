// <copyright file="PurchaseReceiptReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Finds the goods receipts of the tenant and presents them with their lines.
/// </summary>
/// <param name="receipts">The goods receipts.</param>
/// <param name="lines">The lines of the goods receipts.</param>
public sealed class PurchaseReceiptReader(IRepository<PurchaseReceipt> receipts, IRepository<PurchaseReceiptLine> lines)
{
    /// <summary>
    /// Orders the lines of a receipt the way they were written.
    /// </summary>
    /// <param name="rows">The lines.</param>
    /// <returns>The ordered lines.</returns>
    public static IReadOnlyList<PurchaseReceiptLine> Ordered(IEnumerable<PurchaseReceiptLine> rows)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return [.. rows.OrderBy(l => l.CreatedAt).ThenBy(l => l.Id)];
    }

    /// <summary>
    /// Gets a receipt of the tenant.
    /// </summary>
    /// <param name="id">The receipt.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked receipt.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The receipt does not exist (404).</exception>
    public Task<PurchaseReceipt> RequireAsync(Guid id, CancellationToken cancellationToken) => RequireCoreAsync(id, cancellationToken);

    /// <summary>
    /// Presents a receipt with its lines.
    /// </summary>
    /// <param name="receipt">The receipt.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resource.</returns>
    public Task<PurchaseReceiptDto> PresentAsync(PurchaseReceipt receipt, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(receipt);
        return PresentCoreAsync(receipt, cancellationToken);
    }

    /// <summary>
    /// Loads the lines of several receipts at once.
    /// </summary>
    /// <param name="receiptIds">The receipts.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ordered lines of each receipt that has some.</returns>
    public Task<IReadOnlyDictionary<Guid, IReadOnlyList<PurchaseReceiptLine>>> LinesOfAsync(IReadOnlyCollection<Guid> receiptIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(receiptIds);
        return LinesOfCoreAsync([.. receiptIds], cancellationToken);
    }

    private async Task<PurchaseReceipt> RequireCoreAsync(Guid id, CancellationToken cancellationToken) =>
        await receipts.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw ProcurementErrors.PurchaseReceiptMissing();

    private async Task<PurchaseReceiptDto> PresentCoreAsync(PurchaseReceipt receipt, CancellationToken cancellationToken)
    {
        var rows = await lines.ListAsync(l => l.PurchaseReceiptId == receipt.Id, cancellationToken).ConfigureAwait(false);
        return FulfilmentPresenter.MapReceipt(receipt, Ordered(rows));
    }

    private async Task<IReadOnlyDictionary<Guid, IReadOnlyList<PurchaseReceiptLine>>> LinesOfCoreAsync(Guid[] receiptIds, CancellationToken cancellationToken)
    {
        var rows = await lines.ListAsync(l => receiptIds.Contains(l.PurchaseReceiptId), cancellationToken).ConfigureAwait(false);
        return rows.GroupBy(l => l.PurchaseReceiptId).ToDictionary(g => g.Key, Ordered);
    }
}
