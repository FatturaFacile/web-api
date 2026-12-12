// <copyright file="RebateEarning.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Rebates.Accruals;

/// <summary>
/// The rebate a volume earns on a scale.
/// </summary>
/// <param name="Rebate">The rebate, rounded to cents.</param>
/// <param name="RatePercent">The rate of the highest step reached, or <see langword="null"/> when none is.</param>
public sealed record RebateEarning(decimal Rebate, decimal? RatePercent);
