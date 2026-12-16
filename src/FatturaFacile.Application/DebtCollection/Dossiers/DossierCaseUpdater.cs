// <copyright file="DossierCaseUpdater.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DebtCollection.Dossiers;

/// <summary>Takes the dunning case of every open item of an enforcement request to level 3 (enforcement).</summary>
/// <param name="cases">The cases.</param>
public sealed class DossierCaseUpdater(IRepository<DunningCase> cases)
{
    private const int EnforcementLevel = 3;

    /// <summary>Moves the cases; the caller saves.</summary>
    /// <param name="selection">The customer and the items of the claim.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the cases are added or changed.</returns>
    public Task EnforceAsync(OverdueSelection selection, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(selection);
        return EnforceCoreAsync(selection, cancellationToken);
    }

    private async Task EnforceCoreAsync(OverdueSelection selection, CancellationToken cancellationToken)
    {
        foreach (var item in selection.Items)
        {
            // An item can reach the dossier without ever having been dunned here: it then gets its case now.
            var existing = (await cases.ListAsync(c => c.ReceivableItemId == item.Id, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
            var tracked = existing ?? new DunningCase { ReceivableItemId = item.Id, CustomerId = selection.Customer.Id, Jurisdiction = DebtJurisdictions.Switzerland, Currency = selection.Currency };
            tracked.CurrentLevel = EnforcementLevel;
            tracked.Status = DunningCaseStatuses.Enforcement;
            if (existing is null)
            {
                await cases.AddAsync(tracked, cancellationToken).ConfigureAwait(false);
            }
            else
            {
                cases.Update(tracked);
            }
        }
    }
}
