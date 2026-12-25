// <copyright file="BranchPnlFiguresDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Revenues, costs and margins.</summary>
public record BranchPnlFiguresDto
{
    /// <summary>Gets the revenues net of the credit notes, in the accounting currency.</summary>
    public decimal Revenue { get; init; }

    /// <summary>Gets the part of the revenues charged for the transport zone.</summary>
    public decimal TransportSurcharges { get; init; }

    /// <summary>Gets the cost of goods sold.</summary>
    public decimal Cogs { get; init; }

    /// <summary>Gets the direct expenses.</summary>
    public decimal DirectExpenses { get; init; }

    /// <summary>Gets the revenues less the cost of goods sold.</summary>
    public decimal GrossMargin { get; init; }

    /// <summary>Gets the gross margin in percent of the revenues.</summary>
    public decimal GrossMarginPct { get; init; }

    /// <summary>Gets the gross margin less the direct expenses.</summary>
    public decimal NetMargin { get; init; }

    /// <summary>Gets the net margin in percent of the revenues.</summary>
    public decimal NetMarginPct { get; init; }
}
