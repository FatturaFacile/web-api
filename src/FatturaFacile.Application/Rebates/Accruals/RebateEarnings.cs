// <copyright file="RebateEarnings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Rebates;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Rebates.Accruals;

/// <summary>
/// Computes the rebate an agreement has earned (Laravel "RebateAccrualService::earned"): the scale (or the fixed bonus) applied to the
/// volume, plus the contributions due up to the date.
/// </summary>
/// <param name="contributions">The contributions.</param>
public sealed class RebateEarnings(IRepository<RebateContribution> contributions)
{
    /// <summary>Gets the rebate earned by a volume.</summary>
    /// <param name="agreement">The agreement.</param>
    /// <param name="tiers">The scale of the agreement.</param>
    /// <param name="volume">The qualifying volume.</param>
    /// <param name="asOf">The date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rebate and the rate applied.</returns>
    public Task<RebateEarning> EarnedAsync(RebateAgreement agreement, IReadOnlyList<RebateTierStep> tiers, decimal volume, DateOnly asOf, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(agreement);
        ArgumentNullException.ThrowIfNull(tiers);
        return EarnedCoreAsync(agreement, tiers, volume, asOf, cancellationToken);
    }

    private async Task<RebateEarning> EarnedCoreAsync(RebateAgreement agreement, IReadOnlyList<RebateTierStep> tiers, decimal volume, DateOnly asOf, CancellationToken cancellationToken)
    {
        var baseEarning = agreement.RebateType switch
        {
            RebateTypes.FixedBonus => new RebateEarning(RebateTierCalculator.FixedBonusOn(agreement.FixedBonusTarget ?? 0m, agreement.FixedBonusAmount ?? 0m, volume), RatePercent: null),
            RebateTypes.MarketingContribution => new RebateEarning(0m, RatePercent: null),
            _ => RebateTierCalculator.RebateOn(tiers, volume, agreement.TierMode),
        };
        var id = agreement.Id;
        var due = await contributions.ListAsync(c => c.AgreementId == id && c.Status != RebateContributionStatuses.Cancelled && c.DueOn <= asOf, cancellationToken).ConfigureAwait(false);
        return new RebateEarning(RebateTierCalculator.Round(baseEarning.Rebate + due.Sum(c => c.Amount)), baseEarning.RatePercent);
    }
}
