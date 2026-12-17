// <copyright file="BomDiffLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Plm.BomDiff;

/// <summary>A component of one side of a comparison, at one level.</summary>
public sealed record BomDiffLineDto
{
    /// <summary>Gets the level and code.</summary>
    public string Key { get; init; } = string.Empty;

    /// <summary>Gets the level.</summary>
    public int Level { get; init; }

    /// <summary>Gets the item.</summary>
    public Guid? ComponentItemId { get; init; }

    /// <summary>Gets the code.</summary>
    public string ItemCode { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string ItemName { get; init; } = string.Empty;

    /// <summary>Gets the unit of measure.</summary>
    public string Uom { get; init; } = string.Empty;

    /// <summary>Gets the quantity.</summary>
    public decimal Quantity { get; init; }

    /// <summary>Gets the unit cost.</summary>
    public decimal UnitCost { get; init; }

    /// <summary>Gets the cost of the quantity.</summary>
    public decimal ExtendedCost { get; init; }

    /// <summary>Gets the codes down to the component.</summary>
    public IReadOnlyList<string> Path { get; init; } = [];
}
