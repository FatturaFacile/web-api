// <copyright file="HrAnalyticsPeriod.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Analytics;

/// <summary>A month, quarter or year of an analysis, cut to the range asked for.</summary>
/// <param name="Label">The label: "2027-03", "2027-Q1" or "2027".</param>
/// <param name="Start">The first day.</param>
/// <param name="End">The last day.</param>
public sealed record HrAnalyticsPeriod(string Label, DateOnly Start, DateOnly End);
