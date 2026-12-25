// <copyright file="GroupGoodwillRow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>A fiscal year of a goodwill schedule.</summary>
public sealed record GroupGoodwillRow
{
    /// <summary>Gets the year.</summary>
    public required int FiscalYear { get; init; }

    /// <summary>Gets the opening value.</summary>
    public required decimal Opening { get; init; }

    /// <summary>Gets the amortization.</summary>
    public required decimal Amortization { get; init; }

    /// <summary>Gets the write-down.</summary>
    public required decimal Impairment { get; init; }

    /// <summary>Gets the accumulated reduction.</summary>
    public required decimal Accumulated { get; init; }

    /// <summary>Gets the net book value.</summary>
    public required decimal NetBookValue { get; init; }
}
