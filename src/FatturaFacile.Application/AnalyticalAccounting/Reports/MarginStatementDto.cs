// <copyright file="MarginStatementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.AnalyticalAccounting.Reports;

/// <summary>
/// The multi-level contribution margin income statement: operating revenues, direct variable costs, contribution margin I, direct fixed
/// costs, contribution margin II, indirect and apportioned costs and the operating result (Laravel "ContributionMarginReportService").
/// </summary>
public record MarginStatementDto
{
    /// <summary>Gets the operating revenues.</summary>
    public decimal OperatingRevenues { get; init; }

    /// <summary>Gets the direct variable costs.</summary>
    public decimal DirectVariableCosts { get; init; }

    /// <summary>Gets the contribution margin I (revenues minus direct variable costs).</summary>
    [JsonPropertyName("contribution_margin_1")]
    public decimal ContributionMargin1 { get; init; }

    /// <summary>Gets the contribution margin I as a percentage of the revenues.</summary>
    [JsonPropertyName("contribution_margin_1_pct")]
    public decimal ContributionMargin1Pct { get; init; }

    /// <summary>Gets the direct fixed costs.</summary>
    public decimal DirectFixedCosts { get; init; }

    /// <summary>Gets the contribution margin II (margin I minus direct fixed costs).</summary>
    [JsonPropertyName("contribution_margin_2")]
    public decimal ContributionMargin2 { get; init; }

    /// <summary>Gets the contribution margin II as a percentage of the revenues.</summary>
    [JsonPropertyName("contribution_margin_2_pct")]
    public decimal ContributionMargin2Pct { get; init; }

    /// <summary>Gets the indirect costs that were posted directly.</summary>
    public decimal IndirectCosts { get; init; }

    /// <summary>Gets the costs that the step-down cycles apportioned.</summary>
    public decimal ApportionedCosts { get; init; }

    /// <summary>Gets the operating result (margin II minus indirect and apportioned costs).</summary>
    public decimal OperatingResult { get; init; }

    /// <summary>Gets the operating result as a percentage of the revenues.</summary>
    public decimal OperatingResultPct { get; init; }

    /// <summary>Gets the non operating amounts, which are outside the statement.</summary>
    public decimal NonOperating { get; init; }
}
