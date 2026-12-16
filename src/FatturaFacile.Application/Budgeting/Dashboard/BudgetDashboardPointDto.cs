// <copyright file="BudgetDashboardPointDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Budgeting.Dashboard;

/// <summary>A month of the series.</summary>
/// <param name="Period">The fiscal period.</param>
/// <param name="Month">The calendar month.</param>
/// <param name="Budget">The budget.</param>
/// <param name="Actual">The actual; null for the months to come.</param>
/// <param name="CumulativeBudget">The budget to date.</param>
/// <param name="CumulativeActual">The actual to date; null for the months to come.</param>
public sealed record BudgetDashboardPointDto(int Period, string Month, string Budget, string? Actual, string CumulativeBudget, string? CumulativeActual);
