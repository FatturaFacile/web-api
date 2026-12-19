// <copyright file="ExpenseMileageQuoteDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>The reimbursement of a journey before it is claimed.</summary>
/// <param name="RatePerKm">The cost per kilometre.</param>
/// <param name="TotalKm">The kilometres, doubled for a round trip.</param>
/// <param name="CalculatedAmount">The reimbursement.</param>
/// <param name="CalculationSource">The table the rate comes from.</param>
/// <param name="RateEffectiveDate">The first day the rate applies.</param>
/// <param name="RatePeriod">The label of the period of the table.</param>
/// <param name="Currency">The currency.</param>
public sealed record ExpenseMileageQuoteDto(
    decimal RatePerKm,
    decimal TotalKm,
    decimal CalculatedAmount,
    string CalculationSource,
    DateOnly? RateEffectiveDate,
    string? RatePeriod,
    string Currency);
