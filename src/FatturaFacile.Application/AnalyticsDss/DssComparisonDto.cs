// <copyright file="DssComparisonDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>The baseline of the filter.</summary>
/// <param name="Baseline">The baseline.</param>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
/// <param name="BudgetFound">Whether a budget exists; null for other baselines.</param>
public sealed record DssComparisonDto(string Baseline, DateOnly From, DateOnly To, bool? BudgetFound);
