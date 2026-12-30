// <copyright file="IntercompanyNettedAmounts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// The amounts that confirmed nettings settled on transaction links, in the currency of each document. The issued invoice is
/// not touched by a netting, so these are added to what was paid on it.
/// </summary>
/// <param name="items">The netting items.</param>
public sealed class IntercompanyNettedAmounts(IRepository<IntercompanyNettingItem> items)
{
    /// <summary>Gets the netted amount of links of the active tenant.</summary>
    /// <param name="linkIds">The links.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The amount of each link that has one.</returns>
    public Task<IReadOnlyDictionary<Guid, decimal>> ForLinksAsync(IReadOnlyCollection<Guid> linkIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(linkIds);
        return ForLinksCoreAsync([.. linkIds], cancellationToken);
    }

    private async Task<IReadOnlyDictionary<Guid, decimal>> ForLinksCoreAsync(Guid[] linkIds, CancellationToken cancellationToken)
    {
        var rows = linkIds.Length == 0
            ? []
            : await items.ListAsync(i => i.TransactionId != null && linkIds.Contains(i.TransactionId.Value), cancellationToken).ConfigureAwait(false);
        return rows
            .Where(i => i.AppliedAmount > 0m && i.FxRate > 0m)
            .GroupBy(i => i.TransactionId!.Value)
            .ToDictionary(g => g.Key, g => Math.Round(g.Sum(i => i.AppliedAmount / i.FxRate), 4, MidpointRounding.AwayFromZero));
    }
}
