// <copyright file="MarginBreakdownDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticalAccounting.Reports;

/// <summary>The statement of one value of the dimension a report is grouped by.</summary>
public sealed record MarginBreakdownDto : MarginStatementDto
{
    /// <summary>Gets the dimension: cost_center, profit_center, project or product_line.</summary>
    public string Dimension { get; init; } = string.Empty;

    /// <summary>Gets the value of the dimension.</summary>
    public Guid Id { get; init; }
}
