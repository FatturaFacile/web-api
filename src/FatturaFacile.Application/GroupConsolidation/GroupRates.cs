// <copyright file="GroupRates.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>The exchange rates applied to an entity.</summary>
public sealed record GroupRates
{
    /// <summary>Gets the rates of an entity that keeps the presentation currency.</summary>
    public static GroupRates Identity { get; } = new() { Closing = 1m, Average = 1m, Historical = 1m, Opening = 1m };

    /// <summary>Gets the closing rate.</summary>
    public required decimal Closing { get; init; }

    /// <summary>Gets the average rate.</summary>
    public required decimal Average { get; init; }

    /// <summary>Gets the historical rate.</summary>
    public required decimal Historical { get; init; }

    /// <summary>Gets the opening rate.</summary>
    public decimal? Opening { get; init; }

    /// <summary>Gets the opening rate, or the closing one when none is given.</summary>
    public decimal OpeningOrClosing => Opening ?? Closing;
}
