// <copyright file="BudgetCompareRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Budgeting.Variance;

/// <summary>Two versions side by side for one group.</summary>
/// <param name="Key">The group.</param>
/// <param name="Code">The code.</param>
/// <param name="Label">The name.</param>
/// <param name="Base">The amount of the base version.</param>
/// <param name="Scenario">The amount of the other version.</param>
/// <param name="Delta">Scenario minus base.</param>
/// <param name="DeltaPercent">The delta on the base; null when the base is zero.</param>
public sealed record BudgetCompareRowDto(string Key, string? Code, string Label, string Base, string Scenario, string Delta, string? DeltaPercent);
