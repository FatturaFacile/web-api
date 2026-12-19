// <copyright file="ExpensePerDiemResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>The per-diem allowance of a trip as a jurisdiction works it out.</summary>
/// <param name="RatePerDay">The rate per day.</param>
/// <param name="GrossAmount">The gross allowance.</param>
/// <param name="DailyTaxFreeLimit">The tax-free limit per day.</param>
/// <param name="TaxFreeAmount">The tax-free part.</param>
/// <param name="TaxableExcessAmount">The part above the tax-free limit.</param>
/// <param name="Reductions">The reduction for meals and lodging.</param>
/// <param name="Warnings">The warnings.</param>
public sealed record ExpensePerDiemResult(
    decimal RatePerDay,
    decimal GrossAmount,
    decimal DailyTaxFreeLimit,
    decimal TaxFreeAmount,
    decimal TaxableExcessAmount,
    decimal Reductions,
    IReadOnlyList<ExpensePerDiemWarning> Warnings);
