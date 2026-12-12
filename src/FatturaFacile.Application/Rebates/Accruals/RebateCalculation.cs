// <copyright file="RebateCalculation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Rebates;

namespace FatturaFacile.Application.Rebates.Accruals;

/// <summary>
/// The outcome of the calculation of an agreement: the accrual staged for insertion and the figures behind it.
/// </summary>
/// <param name="Accrual">The accrual staged, or <see langword="null"/> when nothing was gained since the last accrual.</param>
/// <param name="BaseAmount">The qualifying volume up to the date.</param>
/// <param name="CumulativeRebate">The rebate earned up to the date.</param>
/// <param name="PreviouslyAccrued">The rebate accrued before.</param>
/// <param name="Delta">The rebate gained since.</param>
public sealed record RebateCalculation(RebateAccrual? Accrual, decimal BaseAmount, decimal CumulativeRebate, decimal PreviouslyAccrued, decimal Delta);
