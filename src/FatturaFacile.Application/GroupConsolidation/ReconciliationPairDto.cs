// <copyright file="ReconciliationPairDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>The two sides of an intercompany balance, compared.</summary>
public sealed record ReconciliationPairDto
{
    /// <summary>Gets the kind: the tag of the first side.</summary>
    public string Kind { get; init; } = string.Empty;

    /// <summary>Gets the first entity.</summary>
    public Guid NodeAId { get; init; }

    /// <summary>Gets the second entity.</summary>
    public Guid NodeBId { get; init; }

    /// <summary>Gets the name of the first entity.</summary>
    public string NodeAName { get; init; } = string.Empty;

    /// <summary>Gets the name of the second entity.</summary>
    public string NodeBName { get; init; } = string.Empty;

    /// <summary>Gets the amount of the first side.</summary>
    public string AmountA { get; init; } = string.Empty;

    /// <summary>Gets the amount of the second side.</summary>
    public string AmountB { get; init; } = string.Empty;

    /// <summary>Gets the difference.</summary>
    public string Difference { get; init; } = string.Empty;

    /// <summary>Gets the part explained by goods in transit.</summary>
    public string InTransit { get; init; } = string.Empty;

    /// <summary>Gets the part explained by the exchange rates.</summary>
    public string FxDifference { get; init; } = string.Empty;

    /// <summary>Gets what is not explained.</summary>
    public string Residual { get; init; } = string.Empty;

    /// <summary>Gets the status: matched, within_tolerance, in_transit or variance.</summary>
    public string Status { get; init; } = string.Empty;
}
