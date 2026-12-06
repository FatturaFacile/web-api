// <copyright file="RfqAwardSnapshotLoader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Loads the <see cref="RfqAwardSnapshot"/> of an RFQ.
/// </summary>
/// <param name="lines">The RFQ line repository.</param>
/// <param name="bids">The bid repository.</param>
/// <param name="bidLines">The bid line repository.</param>
public sealed class RfqAwardSnapshotLoader(IRepository<RfqLine> lines, IRepository<RfqBid> bids, IRepository<RfqBidLine> bidLines)
{
    /// <summary>
    /// Loads the snapshot.
    /// </summary>
    /// <param name="rfqId">The RFQ.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The snapshot.</returns>
    public Task<RfqAwardSnapshot> LoadAsync(Guid rfqId, CancellationToken cancellationToken) => LoadCoreAsync(rfqId, cancellationToken);

    /// <summary>
    /// Marks every line and bid of the snapshot changed (the award changes their awarded flags, statuses and winners).
    /// </summary>
    /// <param name="snapshot">The snapshot.</param>
    public void Persist(RfqAwardSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        foreach (var line in snapshot.Lines)
        {
            lines.Update(line);
        }

        foreach (var bid in snapshot.Bids)
        {
            bids.Update(bid);
        }

        foreach (var line in snapshot.BidLines.Values.SelectMany(l => l))
        {
            bidLines.Update(line);
        }
    }

    private async Task<RfqAwardSnapshot> LoadCoreAsync(Guid rfqId, CancellationToken cancellationToken)
    {
        var rfqLines = (await lines.ListAsync(l => l.RfqId == rfqId, cancellationToken).ConfigureAwait(false)).OrderBy(l => l.LineNumber).ToList();
        var evaluatable = (await bids.ListAsync(b => b.RfqId == rfqId, cancellationToken).ConfigureAwait(false))
            .Where(b => InvitationStatuses.IsEvaluatableBid(b.Status))
            .OrderBy(b => b.CreatedAt)
            .ThenBy(b => b.Id)
            .ToList();
        List<Guid> bidIds = [.. evaluatable.Select(b => b.Id)];
        var rows = (await bidLines.ListAsync(l => bidIds.Contains(l.SupplierQuoteId), cancellationToken).ConfigureAwait(false))
            .GroupBy(l => l.SupplierQuoteId)
            .ToDictionary(g => g.Key, g => (IReadOnlyList<RfqBidLine>)[.. g.OrderBy(l => l.CreatedAt).ThenBy(l => l.Id)]);
        return new RfqAwardSnapshot(rfqLines, evaluatable, rows);
    }
}
