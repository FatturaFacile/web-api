// <copyright file="PerimeterDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>A consolidation perimeter.</summary>
public sealed record PerimeterDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the holding company.</summary>
    public Guid HoldingTenantId { get; init; }

    /// <summary>Gets the presentation currency.</summary>
    public string PresentationCurrency { get; init; } = string.Empty;

    /// <summary>Gets the accounting standard.</summary>
    public string AccountingStandard { get; init; } = string.Empty;

    /// <summary>Gets the fiscal year.</summary>
    public int FiscalYear { get; init; }

    /// <summary>Gets the first day of the period.</summary>
    public DateOnly PeriodStart { get; init; }

    /// <summary>Gets the last day of the period.</summary>
    public DateOnly PeriodEnd { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the exchange tolerance, four decimals.</summary>
    public string FxTolerance { get; init; } = string.Empty;

    /// <summary>Gets the in transit tolerance, four decimals.</summary>
    public string InTransitTolerance { get; init; } = string.Empty;

    /// <summary>Gets the number of entities.</summary>
    public int NodesCount { get; init; }

    /// <summary>Gets when the consolidation was executed.</summary>
    public DateTime? ExecutedAt { get; init; }

    /// <summary>Gets when the perimeter was finalized.</summary>
    public DateTime? FinalizedAt { get; init; }

    /// <summary>Gets when the perimeter was created.</summary>
    public DateTime? CreatedAt { get; init; }
}
