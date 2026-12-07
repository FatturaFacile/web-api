// <copyright file="UsSalesTaxPreloadService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.UsTax;

/// <summary>
/// Copies the state level rates of the reference catalog into the tenant (Laravel "UsSalesTaxService" preload): a state that has no
/// state jurisdiction yet gets the jurisdiction "US-XX" and its catalog rate; a state that has one is left as it is.
/// </summary>
/// <param name="jurisdictions">The jurisdiction repository.</param>
/// <param name="rates">The rate repository.</param>
public sealed class UsSalesTaxPreloadService(IRepository<UsTaxJurisdiction> jurisdictions, IRepository<UsTaxRate> rates)
{
    /// <summary>
    /// Preloads the rates of some states, or of every state of the catalog.
    /// </summary>
    /// <param name="states">The state codes, or <see langword="null"/> for the whole catalog.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The states that were created and the states that were skipped, by code.</returns>
    public async Task<UsTaxPreloadDto> PreloadAsync(IReadOnlyList<string>? states, CancellationToken cancellationToken)
    {
        var wanted = (states ?? [.. UsSalesTaxRateCatalog.States.Keys]).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToList();
        var existing = (await jurisdictions.ListAsync(j => j.Level == UsTaxVocabulary.LevelState, cancellationToken).ConfigureAwait(false))
            .Select(j => j.State)
            .ToHashSet(StringComparer.Ordinal);
        var created = new List<string>();
        var skipped = new List<string>();
        foreach (var state in wanted)
        {
            if (existing.Contains(state))
            {
                skipped.Add(state);
                continue;
            }

            var info = UsSalesTaxRateCatalog.States[state];
            var jurisdiction = new UsTaxJurisdiction("US-" + state, info.Name + " state sales tax", state, UsTaxVocabulary.LevelState);
            await jurisdictions.AddAsync(jurisdiction, cancellationToken).ConfigureAwait(false);
            await rates.AddAsync(new UsTaxRate(jurisdiction.Id, info.RatePercent, UsSalesTaxRateCatalog.EffectiveFrom, effectiveTo: null, info.TaxesShipping), cancellationToken).ConfigureAwait(false);
            created.Add(state);
        }

        return new UsTaxPreloadDto(created, skipped);
    }
}
