// <copyright file="PivotDefinition.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics.Pivot;

/// <summary>A checked pivot: layout, formatting and chart.</summary>
/// <param name="Layout">The layout.</param>
/// <param name="Formatting">The formatting rules.</param>
/// <param name="Chart">The chart.</param>
public sealed record PivotDefinition(PivotLayout Layout, IReadOnlyList<FormattingRule> Formatting, ChartConfig Chart);
