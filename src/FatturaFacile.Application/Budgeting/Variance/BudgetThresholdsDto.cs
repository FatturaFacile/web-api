// <copyright file="BudgetThresholdsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Budgeting.Variance;

/// <summary>The traffic light thresholds, percent of the budget.</summary>
/// <param name="Amber">Above this the light is amber.</param>
/// <param name="Red">Above this the light is red.</param>
public sealed record BudgetThresholdsDto(string Amber, string Red);
