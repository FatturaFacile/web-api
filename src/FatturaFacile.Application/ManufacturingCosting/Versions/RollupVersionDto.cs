// <copyright file="RollupVersionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingCosting.Versions;

/// <summary>A standard cost rollup version.</summary>
public sealed record RollupVersionDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the fiscal year.</summary>
    public int FiscalYear { get; init; }

    /// <summary>Gets the first day of validity.</summary>
    public DateOnly EffectiveFrom { get; init; }

    /// <summary>Gets the last day of validity.</summary>
    public DateOnly? EffectiveTo { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the valuation standard.</summary>
    public string ValuationStandard { get; init; } = string.Empty;

    /// <summary>Gets the currency.</summary>
    public string CurrencyCode { get; init; } = string.Empty;

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets the root items.</summary>
    public IReadOnlyList<Guid> RootItemIds { get; init; } = [];

    /// <summary>Gets the number of items.</summary>
    public int ItemsCount { get; init; }

    /// <summary>Gets the number of nodes.</summary>
    public int NodesCount { get; init; }

    /// <summary>Gets the total of the root unit costs.</summary>
    public decimal TotalStandardValue { get; init; }

    /// <summary>Gets the moment of the calculation.</summary>
    public DateTime? CalculatedAt { get; init; }

    /// <summary>Gets the moment of the freeze.</summary>
    public DateTime? FrozenAt { get; init; }

    /// <summary>Gets the user who froze.</summary>
    public Guid? FrozenBy { get; init; }

    /// <summary>Gets the creation moment.</summary>
    public DateTime? CreatedAt { get; init; }
}
