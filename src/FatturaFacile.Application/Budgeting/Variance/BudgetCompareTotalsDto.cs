// <copyright file="BudgetCompareTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Budgeting.Variance;

/// <summary>The totals of a comparison.</summary>
/// <param name="Base">The base.</param>
/// <param name="Scenario">The scenario.</param>
/// <param name="Delta">Scenario minus base.</param>
/// <param name="DeltaPercent">The delta on the base.</param>
public sealed record BudgetCompareTotalsDto(string Base, string Scenario, string Delta, string? DeltaPercent);
