// <copyright file="InterestRateResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DebtCollection.Common;

/// <summary>
/// The late-payment interest rate periods of a jurisdiction: the Swiss statutory 5% (Art. 104 CO) or the Italian ECB reference rate
/// plus 8 points (D.Lgs. 231/2002). The rows of the company replace the seeded global ones of the same kind; without any row of its
/// own the company reads the global defaults (Laravel "InterestRateResolver").
/// </summary>
/// <param name="rates">The interest rates.</param>
public sealed class InterestRateResolver(IRepository<DunningInterestRate> rates)
{
    /// <summary>Gets the ordered rate periods of a jurisdiction.</summary>
    /// <param name="jurisdiction">The jurisdiction.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The periods.</returns>
    public async Task<IReadOnlyList<InterestRatePeriod>> PeriodsAsync(string jurisdiction, CancellationToken cancellationToken)
    {
        var kind = InterestKinds.For(jurisdiction);
        var rows = await rates.ListAsync(r => r.Jurisdiction == jurisdiction && r.Kind == kind, cancellationToken).ConfigureAwait(false);
        var hasOwn = rows.Any(r => r.TenantId is not null);
        var chosen = rows.Where(r => hasOwn ? r.TenantId is not null : r.TenantId is null);
        return [.. chosen.OrderBy(r => r.EffectiveFrom).Select(r => new InterestRatePeriod(r.EffectiveFrom, r.EffectiveTo, r.BaseRatePercent + r.MarkupPercent))];
    }
}
