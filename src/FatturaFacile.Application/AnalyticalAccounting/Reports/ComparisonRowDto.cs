// <copyright file="ComparisonRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticalAccounting.Reports;

/// <summary>The direct cost of a center against what the step-down cycles moved in and out of it (Laravel "DirectVsApportionedReportService").</summary>
public sealed record ComparisonRowDto
{
    /// <summary>Gets the center.</summary>
    public Guid CenterId { get; init; }

    /// <summary>Gets the code of the center.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name of the center.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the type of the center.</summary>
    public string CenterType { get; init; } = string.Empty;

    /// <summary>Gets the depth of the center in the tree, 0 for a root.</summary>
    public int Depth { get; init; }

    /// <summary>Gets the direct cost posted on the center.</summary>
    public decimal DirectCost { get; init; }

    /// <summary>Gets the cost apportioned to the center.</summary>
    public decimal ApportionedIn { get; init; }

    /// <summary>Gets the cost apportioned away from the center.</summary>
    public decimal ApportionedOut { get; init; }

    /// <summary>Gets the net analytical cost (direct plus in minus out).</summary>
    public decimal NetCost { get; init; }

    /// <summary>Gets the variance of the net cost against the direct cost.</summary>
    public decimal Variance { get; init; }

    /// <summary>Gets the variance as a percentage of the direct cost.</summary>
    public decimal VariancePct { get; init; }

    /// <summary>Gets the share of the center in the total net cost, as a percentage.</summary>
    public decimal SharePct { get; init; }
}
