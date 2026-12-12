// <copyright file="RebateCalculationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Rebates.Common;

/// <summary>
/// The outcome of a calculation (Laravel "RebateAccrualService::calculate").
/// </summary>
/// <param name="Accrual">The accrual created, or <see langword="null"/> when nothing was gained since the last one.</param>
/// <param name="BaseAmount">The qualifying volume up to the date.</param>
/// <param name="CumulativeRebate">The rebate earned up to the date.</param>
/// <param name="PreviouslyAccrued">The rebate accrued before.</param>
/// <param name="Delta">The rebate gained since.</param>
public sealed record RebateCalculationDto(
    RebateAccrualDto? Accrual,
    decimal BaseAmount,
    decimal CumulativeRebate,
    decimal PreviouslyAccrued,
    decimal Delta);
