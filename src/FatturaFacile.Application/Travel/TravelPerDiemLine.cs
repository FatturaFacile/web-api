// <copyright file="TravelPerDiemLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Travel;

/// <summary>The calculation of the allowance of one day.</summary>
/// <param name="HoursAway">The hours away.</param>
/// <param name="DayFactor">The share of the daily amount the day counts for.</param>
/// <param name="GrossAmount">The allowance before the deductions.</param>
/// <param name="DeductionAmount">The deduction for the meals and lodging provided.</param>
/// <param name="Amount">The allowance after the deductions.</param>
/// <param name="TaxFreeAmount">The tax-free part.</param>
/// <param name="TaxableAmount">The taxable part.</param>
public sealed record TravelPerDiemLine(decimal HoursAway, decimal DayFactor, decimal GrossAmount, decimal DeductionAmount, decimal Amount, decimal TaxFreeAmount, decimal TaxableAmount);
