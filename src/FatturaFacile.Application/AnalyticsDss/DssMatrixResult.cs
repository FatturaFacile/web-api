// <copyright file="DssMatrixResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>The computed matrix before it is limited.</summary>
/// <param name="Rows">The ranked rows.</param>
/// <param name="Curve">The whale curve.</param>
/// <param name="Totals">The totals.</param>
/// <param name="ParetoCutoffRank">The rank that reaches 80 percent of the positive profit.</param>
public sealed record DssMatrixResult(
    IReadOnlyList<DssMatrixRowDto> Rows,
    IReadOnlyList<DssWhalePointDto> Curve,
    IReadOnlyDictionary<string, decimal> Totals,
    int ParetoCutoffRank);
