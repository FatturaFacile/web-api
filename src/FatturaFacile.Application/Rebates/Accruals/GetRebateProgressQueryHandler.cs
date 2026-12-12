// <copyright file="GetRebateProgressQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Rebates.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Rebates;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Rebates.Accruals;

/// <summary>
/// Handles <see cref="GetRebateProgressQuery"/> (Laravel "SupplierRebateProgressService::progress").
/// </summary>
/// <param name="agreements">The agreements.</param>
/// <param name="accruals">The accruals.</param>
/// <param name="contributions">The contributions.</param>
/// <param name="reader">The agreement presenter, which reads the scale.</param>
/// <param name="volumes">The volume reader.</param>
/// <param name="earnings">The earnings calculator.</param>
/// <param name="calendar">The calendar of the company.</param>
public sealed class GetRebateProgressQueryHandler(
    IRepository<RebateAgreement> agreements,
    IRepository<RebateAccrual> accruals,
    IRepository<RebateContribution> contributions,
    RebateAgreementReader reader,
    RebateVolumeReader volumes,
    RebateEarnings earnings,
    ITenantCalendar calendar) : IRequestHandler<GetRebateProgressQuery, RebateProgressDto>
{
    /// <inheritdoc/>
    public Task<RebateProgressDto> Handle(GetRebateProgressQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static RebateBonusProgressDto BonusProgress(RebateAgreement agreement, decimal volume)
    {
        var target = agreement.FixedBonusTarget ?? 0m;
        var reached = volume > 0m && volume >= target;
        var percent = target > 0m ? RebateTierCalculator.Round(volume * 100m / target) : 100m;
        return new RebateBonusProgressDto(target, agreement.FixedBonusAmount ?? 0m, reached, reached ? 0m : RebateTierCalculator.Round(target - volume), Math.Clamp(percent, 0m, 100m));
    }

    private static IReadOnlyList<RebateScaleStepDto> Scale(IReadOnlyList<RebateTierStep> steps)
    {
        var sorted = steps.OrderBy(s => s.ThresholdAmount).ToList();
        return [.. sorted.Select((step, index) => new RebateScaleStepDto(step.ThresholdAmount, index + 1 < sorted.Count ? sorted[index + 1].ThresholdAmount : null, step.RatePercent, step.FlatAmount))];
    }

    private async Task<RebateProgressDto> HandleCoreAsync(GetRebateProgressQuery query, CancellationToken cancellationToken)
    {
        var agreement = await agreements.GetByIdAsync(query.AgreementId, cancellationToken).ConfigureAwait(false)
            ?? throw RebateErrors.AgreementNotFound();
        var asOf = string.IsNullOrEmpty(query.AsOf)
            ? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false)
            : DateOnly.ParseExact(query.AsOf, "yyyy-MM-dd", CultureInfo.InvariantCulture);
        var capped = asOf > agreement.EndsOn ? agreement.EndsOn : asOf;
        var volume = asOf < agreement.StartsOn ? 0m : await volumes.VolumeAsync(agreement, capped, cancellationToken).ConfigureAwait(false);
        var steps = (await reader.TiersOfAsync(agreement.Id, cancellationToken).ConfigureAwait(false)).Select(RebateTierStep.From).ToList();
        var tier = string.Equals(agreement.RebateType, RebateTypes.TieredVolume, StringComparison.Ordinal) ? RebateTierCalculator.Progress(steps, volume, agreement.TierMode) : null;
        var bonus = string.Equals(agreement.RebateType, RebateTypes.FixedBonus, StringComparison.Ordinal) ? BonusProgress(agreement, volume) : null;
        var earned = await earnings.EarnedAsync(agreement, steps, volume, capped, cancellationToken).ConfigureAwait(false);
        var id = agreement.Id;
        var booked = await accruals.ListAsync(a => a.AgreementId == id && a.Status != RebateAccrualStatuses.Reversed, cancellationToken).ConfigureAwait(false);
        var owed = await contributions.ListAsync(c => c.AgreementId == id, cancellationToken).ConfigureAwait(false);
        decimal Total(string status) => RebateTierCalculator.Round(owed.Where(c => string.Equals(c.Status, status, StringComparison.Ordinal)).Sum(c => c.Amount));
        return new RebateProgressDto(
            agreement.Id,
            agreement.RebateType,
            agreement.TierMode,
            agreement.Currency,
            capped,
            volume,
            earned.Rebate,
            RebateTierCalculator.Round(booked.Sum(a => a.RebateAmount)),
            RebateTierCalculator.Round(booked.Where(a => string.Equals(a.Status, RebateAccrualStatuses.Settled, StringComparison.Ordinal)).Sum(a => a.RebateAmount)),
            tier,
            bonus,
            new RebateContributionTotalsDto(Total(RebateContributionStatuses.Planned), Total(RebateContributionStatuses.Accrued), Total(RebateContributionStatuses.Settled)),
            Scale(steps));
    }
}
