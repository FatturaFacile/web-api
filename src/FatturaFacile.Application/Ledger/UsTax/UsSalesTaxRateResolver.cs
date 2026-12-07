// <copyright file="UsSalesTaxRateResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.UsTax;

/// <summary>
/// Finds the rates that apply to a sale (Laravel "UsSalesTaxService" lookup): the active jurisdictions of the state that cover the
/// place of the sale, each with its rate in force on the day, state first, then county, city and special districts.
/// </summary>
/// <param name="jurisdictions">The jurisdiction repository.</param>
/// <param name="rates">The rate repository.</param>
public sealed class UsSalesTaxRateResolver(IRepository<UsTaxJurisdiction> jurisdictions, IRepository<UsTaxRate> rates)
{
    /// <summary>
    /// Resolves the rates of a sale.
    /// </summary>
    /// <param name="state">The two letter state code, upper case.</param>
    /// <param name="day">The day of the sale.</param>
    /// <param name="county">The county of the sale.</param>
    /// <param name="city">The city of the sale.</param>
    /// <param name="zip">The ZIP code of the sale.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The applicable rates; a jurisdiction without a rate in force on the day is left out.</returns>
    public async Task<IReadOnlyList<UsTaxApplicableRate>> ResolveAsync(string state, DateOnly day, string? county, string? city, string? zip, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(state);
        var covering = (await jurisdictions.ListAsync(j => j.State == state && j.IsActive, cancellationToken).ConfigureAwait(false))
            .Where(j => j.Covers(county, city, zip))
            .OrderBy(j => UsTaxVocabulary.Levels.ToList().IndexOf(j.Level))
            .ThenBy(j => j.Code, StringComparer.Ordinal)
            .ToList();
        if (covering.Count == 0)
        {
            return [];
        }

        var ids = covering.ConvertAll(j => j.Id);
        var candidates = await rates.ListAsync(r => ids.Contains(r.JurisdictionId), cancellationToken).ConfigureAwait(false);
        var result = new List<UsTaxApplicableRate>();
        foreach (var jurisdiction in covering)
        {
            var rate = candidates
                .Where(r => r.JurisdictionId == jurisdiction.Id && r.IsEffectiveOn(day))
                .MaxBy(r => r.EffectiveFrom);
            if (rate is not null)
            {
                result.Add(new UsTaxApplicableRate(jurisdiction, rate));
            }
        }

        return result;
    }
}
