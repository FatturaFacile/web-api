// <copyright file="NoticeInterestLedger.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DebtCollection.Common;

/// <summary>
/// Reads the interest already charged to the customer ledger by the notices that posted it (the notices with a charge item that are
/// not cancelled), so that it is never charged twice. It is the real <see cref="IPostedInterestSource"/>.
/// </summary>
/// <param name="notices">The notices.</param>
/// <param name="lines">The notice lines.</param>
public sealed class NoticeInterestLedger(IRepository<DunningNotice> notices, IRepository<DunningNoticeLine> lines) : IPostedInterestSource
{
    /// <inheritdoc/>
    public async Task<decimal> PostedAsync(Guid receivableItemId, CancellationToken cancellationToken)
    {
        var posted = await PostedCoreAsync([receivableItemId], cancellationToken).ConfigureAwait(false);
        return posted.GetValueOrDefault(receivableItemId);
    }

    /// <summary>Gets the interest already posted on several open items.</summary>
    /// <param name="receivableItemIds">The open items.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The interest per open item; an item without posted interest is missing.</returns>
    public Task<IReadOnlyDictionary<Guid, decimal>> PostedAsync(IReadOnlyCollection<Guid> receivableItemIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(receivableItemIds);
        return PostedCoreAsync(receivableItemIds, cancellationToken);
    }

    private async Task<IReadOnlyDictionary<Guid, decimal>> PostedCoreAsync(IReadOnlyCollection<Guid> receivableItemIds, CancellationToken cancellationToken)
    {
        if (receivableItemIds.Count == 0)
        {
            return new Dictionary<Guid, decimal>();
        }

        var ids = receivableItemIds.ToList();
        var found = await lines.ListAsync(l => ids.Contains(l.ReceivableItemId), cancellationToken).ConfigureAwait(false);
        if (found.Count == 0)
        {
            return new Dictionary<Guid, decimal>();
        }

        var noticeIds = found.Select(l => l.NoticeId).Distinct().ToList();
        var charged = await notices
            .ListAsync(n => noticeIds.Contains(n.Id) && n.ChargeReceivableItemId != null && n.Status != DunningNoticeStatuses.Cancelled, cancellationToken)
            .ConfigureAwait(false);
        var chargedIds = charged.Select(n => n.Id).ToHashSet();
        return found
            .Where(l => chargedIds.Contains(l.NoticeId))
            .GroupBy(l => l.ReceivableItemId)
            .ToDictionary(g => g.Key, g => g.Sum(l => l.Interest));
    }
}
