// <copyright file="DirectVsApportionedReportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticalAccounting.Reports;

/// <summary>The per-center comparison of the direct cost with the apportioned cost.</summary>
public sealed record DirectVsApportionedReportDto
{
    /// <summary>Gets the centers with their figures, in tree order.</summary>
    public IReadOnlyList<ComparisonRowDto> Rows { get; init; } = [];

    /// <summary>Gets the totals.</summary>
    public ComparisonTotalsDto Totals { get; init; } = new();
}
