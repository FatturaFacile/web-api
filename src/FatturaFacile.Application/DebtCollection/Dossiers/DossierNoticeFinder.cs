// <copyright file="DossierNoticeFinder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DebtCollection.Dossiers;

/// <summary>Finds the dunning notices that were issued for the open items of a claim and were not cancelled.</summary>
/// <param name="notices">The notices.</param>
/// <param name="lines">The notice lines.</param>
public sealed class DossierNoticeFinder(IRepository<DunningNotice> notices, IRepository<DunningNoticeLine> lines)
{
    /// <summary>Finds the notices.</summary>
    /// <param name="customerId">The customer.</param>
    /// <param name="itemIds">The open items of the claim.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The notices, oldest first.</returns>
    public Task<IReadOnlyList<DunningNotice>> FindAsync(Guid customerId, IReadOnlyList<Guid> itemIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(itemIds);
        return FindCoreAsync(customerId, itemIds, cancellationToken);
    }

    private async Task<IReadOnlyList<DunningNotice>> FindCoreAsync(Guid customerId, IReadOnlyList<Guid> itemIds, CancellationToken cancellationToken)
    {
        var wanted = itemIds.ToList();
        var noticeIds = (await lines.ListAsync(l => wanted.Contains(l.ReceivableItemId), cancellationToken).ConfigureAwait(false)).Select(l => l.NoticeId).Distinct().ToList();
        var found = await notices.ListAsync(n => noticeIds.Contains(n.Id) && n.CustomerId == customerId && n.Status != DunningNoticeStatuses.Cancelled, cancellationToken).ConfigureAwait(false);
        return [.. found.OrderBy(n => n.IssuedOn).ThenBy(n => n.Number, StringComparer.Ordinal)];
    }
}
