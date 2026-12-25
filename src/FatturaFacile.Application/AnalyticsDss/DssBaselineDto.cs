// <copyright file="DssBaselineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>The baseline of a bridge.</summary>
/// <param name="Type">The baseline.</param>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
/// <param name="BudgetFound">Whether a budget exists; null for other baselines.</param>
public sealed record DssBaselineDto(string Type, DateOnly From, DateOnly To, bool? BudgetFound);
