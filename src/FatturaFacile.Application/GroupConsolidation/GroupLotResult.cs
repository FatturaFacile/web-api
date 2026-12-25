// <copyright file="GroupLotResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>The unrealized profit of a lot.</summary>
public sealed record GroupLotResult
{
    /// <summary>Gets the lot.</summary>
    public required Guid Id { get; init; }

    /// <summary>Gets the unrealized profit.</summary>
    public required decimal Upi { get; init; }

    /// <summary>Gets the deferred tax asset.</summary>
    public required decimal Dta { get; init; }

    /// <summary>Gets the depreciation adjustment.</summary>
    public required decimal Depreciation { get; init; }
}
