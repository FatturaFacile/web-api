// <copyright file="RebateProgressDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Rebates.Accruals;

namespace FatturaFacile.Application.Rebates.Common;

/// <summary>
/// The live position of an agreement (Laravel "SupplierRebateProgressService::progress").
/// </summary>
/// <param name="AgreementId">The agreement.</param>
/// <param name="RebateType">The rebate type.</param>
/// <param name="TierMode">The tier mode.</param>
/// <param name="Currency">The currency.</param>
/// <param name="AsOf">The date of the position, capped at the end of the agreement.</param>
/// <param name="QualifyingVolume">The qualifying volume up to the date.</param>
/// <param name="EarnedRebate">The rebate earned up to the date.</param>
/// <param name="AccruedRebate">The rebate accrued so far.</param>
/// <param name="SettledRebate">The rebate settled so far.</param>
/// <param name="Tier">The position on the scale of a tiered agreement.</param>
/// <param name="Bonus">The position against the target of a fixed bonus agreement.</param>
/// <param name="Contributions">The contributions by status.</param>
/// <param name="Tiers">The scale with the upper bound of every step.</param>
public sealed record RebateProgressDto(
    Guid AgreementId,
    string RebateType,
    string TierMode,
    string Currency,
    DateOnly AsOf,
    decimal QualifyingVolume,
    decimal EarnedRebate,
    decimal AccruedRebate,
    decimal SettledRebate,
    RebateTierProgress? Tier,
    RebateBonusProgressDto? Bonus,
    RebateContributionTotalsDto Contributions,
    IReadOnlyList<RebateScaleStepDto> Tiers);
