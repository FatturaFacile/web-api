// <copyright file="RollupVersionFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ManufacturingCosting.Versions;

/// <summary>The fields a version is calculated from.</summary>
public abstract record RollupVersionFields
{
    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the fiscal year.</summary>
    public Optional<int?> FiscalYear { get; init; }

    /// <summary>Gets the first day of validity.</summary>
    public Optional<DateOnly?> EffectiveFrom { get; init; }

    /// <summary>Gets the last day of validity.</summary>
    public Optional<DateOnly?> EffectiveTo { get; init; }

    /// <summary>Gets the valuation standard.</summary>
    public Optional<string?> ValuationStandard { get; init; }

    /// <summary>Gets the items to roll up, every manufactured item when empty.</summary>
    public Optional<IReadOnlyList<string>?> ItemIds { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }
}
