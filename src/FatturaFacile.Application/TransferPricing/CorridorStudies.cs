// <copyright file="CorridorStudies.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TransferPricing;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>The benchmark studies that agreements are measured against.</summary>
/// <param name="corridors">The studies.</param>
public sealed class CorridorStudies(IRepository<BenchmarkCorridor> corridors)
{
    /// <summary>Gets the indicator the method of an agreement tests.</summary>
    /// <param name="agreement">The agreement.</param>
    /// <returns>The indicator.</returns>
    public static string PrimaryIndicator(TransferPricingAgreement agreement)
    {
        ArgumentNullException.ThrowIfNull(agreement);
        return TransferPricingVocabulary.IndicatorByMethod.GetValueOrDefault(agreement.TpMethod, CorridorEvaluator.NetCostPlus);
    }

    /// <summary>
    /// Picks the matching study: same category, indicator and axis, the study year closest to (not after) the fiscal year,
    /// the own studies before the shared ones.
    /// </summary>
    /// <param name="studies">The active studies.</param>
    /// <param name="agreement">The agreement.</param>
    /// <param name="indicator">The indicator.</param>
    /// <param name="fiscalYear">The fiscal year.</param>
    /// <returns>The study, or <see langword="null"/>.</returns>
    public static BenchmarkCorridor? Match(IEnumerable<BenchmarkCorridor> studies, TransferPricingAgreement agreement, string indicator, int fiscalYear)
    {
        ArgumentNullException.ThrowIfNull(studies);
        ArgumentNullException.ThrowIfNull(agreement);
        return studies
            .Where(c => string.Equals(c.ServiceCategory, agreement.ServiceCategory, StringComparison.Ordinal)
                && string.Equals(c.ProfitLevelIndicator, indicator, StringComparison.Ordinal)
                && string.Equals(c.JurisdictionAxis, agreement.JurisdictionAxis, StringComparison.Ordinal)
                && c.FiscalYear <= fiscalYear)
            .OrderByDescending(c => c.FiscalYear)
            .ThenBy(c => c.TenantId is null)
            .ThenByDescending(c => string.Equals(c.TpMethod, agreement.TpMethod, StringComparison.Ordinal))
            .ThenBy(c => c.Id)
            .FirstOrDefault();
    }

    /// <summary>Reads the active studies the tenant sees.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The studies.</returns>
    public Task<IReadOnlyList<BenchmarkCorridor>> ActiveAsync(CancellationToken cancellationToken) =>
        corridors.ListAsync(c => c.IsActive, cancellationToken);
}
