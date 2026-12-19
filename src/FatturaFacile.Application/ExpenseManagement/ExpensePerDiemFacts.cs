// <copyright file="ExpensePerDiemFacts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>The facts of a trip a jurisdiction needs to work out the per-diem allowance.</summary>
/// <param name="CountryCode">The destination country.</param>
/// <param name="DestinationType">The destination (municipality, domestic, international).</param>
/// <param name="Method">The allowance method.</param>
/// <param name="DaysCount">The number of allowance days.</param>
/// <param name="RatePerDay">The rate the employee asks for; null for the default rate.</param>
/// <param name="LodgingReimbursed">True when the lodging is reimbursed.</param>
/// <param name="MealsReimbursed">True when the meals are reimbursed.</param>
/// <param name="PolicyDailyLimit">The daily limit of the expense policy.</param>
public sealed record ExpensePerDiemFacts(
    string CountryCode,
    string DestinationType,
    string Method,
    decimal DaysCount,
    decimal? RatePerDay,
    bool LodgingReimbursed,
    bool MealsReimbursed,
    decimal? PolicyDailyLimit);
