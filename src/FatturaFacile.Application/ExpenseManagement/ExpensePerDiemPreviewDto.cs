// <copyright file="ExpensePerDiemPreviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>The per-diem allowance of a trip before it is claimed.</summary>
/// <param name="CountryCode">The destination country.</param>
/// <param name="DestinationType">The destination.</param>
/// <param name="AllowanceMethod">The method.</param>
/// <param name="TripStartAt">The start of the trip.</param>
/// <param name="TripEndAt">The end of the trip.</param>
/// <param name="DurationHours">The duration in hours.</param>
/// <param name="DaysCount">The number of allowance days.</param>
/// <param name="AllowanceRatePerDay">The rate per day.</param>
/// <param name="GrossAllowanceAmount">The gross allowance.</param>
/// <param name="DailyTaxFreeLimit">The tax-free limit per day.</param>
/// <param name="TaxFreeAmount">The tax-free part.</param>
/// <param name="TaxableExcessAmount">The part above the tax-free limit.</param>
/// <param name="MealsLodgingReductions">The reduction for meals and lodging.</param>
/// <param name="LodgingReimbursed">True when the lodging is reimbursed.</param>
/// <param name="MealsReimbursed">True when the meals are reimbursed.</param>
/// <param name="Warnings">The warnings.</param>
public sealed record ExpensePerDiemPreviewDto(
    string CountryCode,
    string DestinationType,
    string AllowanceMethod,
    DateTime TripStartAt,
    DateTime TripEndAt,
    decimal DurationHours,
    decimal DaysCount,
    decimal AllowanceRatePerDay,
    decimal GrossAllowanceAmount,
    decimal DailyTaxFreeLimit,
    decimal TaxFreeAmount,
    decimal TaxableExcessAmount,
    decimal MealsLodgingReductions,
    bool LodgingReimbursed,
    bool MealsReimbursed,
    IReadOnlyList<ExpensePerDiemWarning> Warnings);
