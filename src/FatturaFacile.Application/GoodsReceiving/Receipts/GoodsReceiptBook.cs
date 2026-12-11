// <copyright file="GoodsReceiptBook.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.GoodsReceiving.Common;
using FatturaFacile.Domain.GoodsReceiving;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.GoodsReceiving.Receipts;

/// <summary>
/// Finds the goods receipts, their lines and tracking for the receipt actions, and removes the lines of a draft.
/// </summary>
/// <param name="receipts">The receipts.</param>
/// <param name="lines">The receipt lines.</param>
/// <param name="tracking">The tracking entries.</param>
public sealed class GoodsReceiptBook(
    IRepository<GoodsReceivingReceipt> receipts,
    IRepository<GoodsReceivingLine> lines,
    IRepository<GoodsReceivingTracking> tracking)
{
    /// <summary>
    /// Finds a receipt.
    /// </summary>
    /// <param name="id">The receipt.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked receipt.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The receipt does not exist (404).</exception>
    public async Task<GoodsReceivingReceipt> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await receipts.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw GoodsReceivingErrors.Receipt();

    /// <summary>
    /// Finds a line of a receipt.
    /// </summary>
    /// <param name="receiptId">The receipt.</param>
    /// <param name="lineId">The line.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked line.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The line is not a line of the receipt (404).</exception>
    public async Task<GoodsReceivingLine> RequireLineAsync(Guid receiptId, Guid lineId, CancellationToken cancellationToken)
    {
        var line = await lines.GetByIdAsync(lineId, cancellationToken).ConfigureAwait(false);
        return line is not null && line.GoodsReceiptId == receiptId ? line : throw GoodsReceivingErrors.Receipt();
    }

    /// <summary>
    /// Lists the lines of a receipt in line order.
    /// </summary>
    /// <param name="receiptId">The receipt.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked lines.</returns>
    public async Task<IReadOnlyList<GoodsReceivingLine>> LinesAsync(Guid receiptId, CancellationToken cancellationToken) =>
        [.. (await lines.ListAsync(l => l.GoodsReceiptId == receiptId, cancellationToken).ConfigureAwait(false)).OrderBy(l => l.LineNumber).ThenBy(l => l.Id)];

    /// <summary>
    /// Marks a line read with <see cref="LinesAsync"/> as changed.
    /// </summary>
    /// <param name="line">The line.</param>
    public void Update(GoodsReceivingLine line) => lines.Update(line);

    /// <summary>
    /// Lists the tracking entries of lines.
    /// </summary>
    /// <param name="lineIds">The lines.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked entries.</returns>
    public Task<IReadOnlyList<GoodsReceivingTracking>> TrackingAsync(IReadOnlyCollection<Guid> lineIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(lineIds);
        return tracking.ListAsync(t => lineIds.Contains(t.GoodsReceiptLineId), cancellationToken);
    }

    /// <summary>
    /// Removes the lines of a draft with their tracking.
    /// </summary>
    /// <param name="receiptId">The receipt.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the rows are marked removed (not saved).</returns>
    public async Task PurgeAsync(Guid receiptId, CancellationToken cancellationToken)
    {
        var own = await LinesAsync(receiptId, cancellationToken).ConfigureAwait(false);
        var ids = own.Select(l => l.Id).ToList();
        foreach (var entry in await TrackingAsync(ids, cancellationToken).ConfigureAwait(false))
        {
            tracking.Remove(entry);
        }

        foreach (var line in own)
        {
            lines.Remove(line);
        }
    }
}
