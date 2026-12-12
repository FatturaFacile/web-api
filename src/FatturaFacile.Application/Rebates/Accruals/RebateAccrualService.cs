// <copyright file="RebateAccrualService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Rebates.Common;
using FatturaFacile.Domain.Rebates;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Rebates.Accruals;

/// <summary>
/// Accrues the rebate of an agreement (Laravel "RebateAccrualService::calculate"). The volume is read from the start of the agreement up
/// to the calculation date; every calculation accrues only what the cumulative rebate has gained since the previous accruals, so repeating
/// one is harmless. The accrual is staged on the unit of work; the caller saves it. Accruing takes the optimistic lock of the agreement, so
/// two simultaneous calculations cannot both be saved.
/// </summary>
/// <param name="accruals">The accruals.</param>
/// <param name="contributions">The contributions.</param>
/// <param name="reader">The agreement presenter, which reads the scale.</param>
/// <param name="volumes">The volume reader.</param>
/// <param name="earnings">The earnings calculator.</param>
public sealed class RebateAccrualService(
    IRepository<RebateAccrual> accruals,
    IRepository<RebateContribution> contributions,
    RebateAgreementReader reader,
    RebateVolumeReader volumes,
    RebateEarnings earnings)
{
    /// <summary>Calculates the rebate of an active agreement and stages the accrual of what was gained since the last one.</summary>
    /// <param name="agreement">The agreement.</param>
    /// <param name="asOf">The calculation date.</param>
    /// <param name="accrualRunId">The accrual run the accrual belongs to, or <see langword="null"/>.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The accrual staged, if any, and the figures behind it.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The agreement is not active or the date is outside its period.</exception>
    public Task<RebateCalculation> CalculateAsync(RebateAgreement agreement, DateOnly asOf, Guid? accrualRunId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(agreement);
        return CalculateCoreAsync(agreement, asOf, accrualRunId, cancellationToken);
    }

    /// <summary>Gets the rebate accrued so far: every accrual that was not reversed.</summary>
    /// <param name="agreementId">The agreement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The total, rounded to cents.</returns>
    public async Task<decimal> AccruedTotalAsync(Guid agreementId, CancellationToken cancellationToken)
    {
        var found = await accruals.ListAsync(a => a.AgreementId == agreementId && a.Status != RebateAccrualStatuses.Reversed, cancellationToken).ConfigureAwait(false);
        return RebateTierCalculator.Round(found.Sum(a => a.RebateAmount));
    }

    private async Task<RebateCalculation> CalculateCoreAsync(RebateAgreement agreement, DateOnly asOf, Guid? accrualRunId, CancellationToken cancellationToken)
    {
        if (!string.Equals(agreement.Status, RebateAgreementStatuses.Active, StringComparison.Ordinal))
        {
            throw RebateErrors.AgreementNotActive();
        }

        if (asOf < agreement.StartsOn || asOf > agreement.EndsOn)
        {
            throw RebateErrors.AccrualDateOutside(agreement.StartsOn, agreement.EndsOn);
        }

        var volume = await volumes.VolumeAsync(agreement, asOf, cancellationToken).ConfigureAwait(false);
        var scale = (await reader.TiersOfAsync(agreement.Id, cancellationToken).ConfigureAwait(false)).Select(RebateTierStep.From).ToList();
        var earned = await earnings.EarnedAsync(agreement, scale, volume, asOf, cancellationToken).ConfigureAwait(false);
        var previous = await AccruedTotalAsync(agreement.Id, cancellationToken).ConfigureAwait(false);
        var delta = RebateTierCalculator.Round(earned.Rebate - previous);
        if (delta == 0m)
        {
            return new RebateCalculation(Accrual: null, volume, earned.Rebate, previous, delta);
        }

        agreement.TakeLock();
        var accrual = new RebateAccrual(agreement.Id, asOf, volume, earned.Rebate, delta, earned.RatePercent, accrualRunId);
        accrual.AssignTenant(agreement.TenantId);
        await accruals.AddAsync(accrual, cancellationToken).ConfigureAwait(false);
        var id = agreement.Id;
        var due = await contributions.ListAsync(c => c.AgreementId == id && c.Status == RebateContributionStatuses.Planned && c.DueOn <= asOf, cancellationToken).ConfigureAwait(false);
        foreach (var contribution in due)
        {
            contribution.Accrue(accrual.Id);
            contributions.Update(contribution);
        }

        return new RebateCalculation(accrual, volume, earned.Rebate, previous, delta);
    }
}
