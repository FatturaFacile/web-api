// <copyright file="ReportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LiquidityPlanning.Forecast;

/// <summary>The board and bank report.</summary>
public sealed record ReportDto
{
    /// <summary>Gets when the report was generated (ISO 8601).</summary>
    public string GeneratedAt { get; init; } = string.Empty;

    /// <summary>Gets the company.</summary>
    public required ReportCompanyDto Company { get; init; }

    /// <summary>Gets the first day of the forecast.</summary>
    public string AsOf { get; init; } = string.Empty;

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets CH or IT.</summary>
    public string Jurisdiction { get; init; } = string.Empty;

    /// <summary>Gets the overview.</summary>
    public required OverviewDto Overview { get; init; }

    /// <summary>Gets the EBA sections.</summary>
    public required EbaDto Eba { get; init; }
}
