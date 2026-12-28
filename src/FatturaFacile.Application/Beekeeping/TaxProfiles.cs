// <copyright file="TaxProfiles.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Beekeeping;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Reads the agricultural tax profile of the tenant, with the defaults of the country when none is saved.
/// </summary>
/// <param name="profiles">The tax profiles.</param>
public sealed class TaxProfiles(IRepository<TaxProfile> profiles)
{
    /// <summary>Returns the profile of a country.</summary>
    /// <param name="country">The country.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The profile.</returns>
    public async Task<TaxProfileDto> GetAsync(string country, CancellationToken cancellationToken)
    {
        var rows = await profiles.ListAsync(p => p.Country == country, cancellationToken).ConfigureAwait(false);
        var profile = rows.Count > 0 ? rows[0] : null;
        var overrides = profile?.CompensationOverridesJson is { } json
            ? JsonSerializer.Deserialize<Dictionary<string, decimal>>(json)
            : null;

        return new TaxProfileDto(
            country,
            profile?.Regime ?? AgriculturalVat.DefaultRegime(country),
            overrides ?? [with(StringComparer.Ordinal)],
            profile?.AnnualTurnover ?? 0m,
            BeekeepingParameters.ItalianCompensationRates);
    }
}
