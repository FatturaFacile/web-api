// <copyright file="TravelPerDiemTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Travel;

/// <summary>The totals of the per-diem days of a trip.</summary>
/// <param name="Amount">The total allowance.</param>
/// <param name="TaxFreeAmount">The tax-free part.</param>
/// <param name="TaxableAmount">The taxable part, which payroll adds to the pay of the employee.</param>
/// <param name="Currency">The currency of the trip.</param>
public sealed record TravelPerDiemTotalsDto(decimal Amount, decimal TaxFreeAmount, decimal TaxableAmount, string Currency);
