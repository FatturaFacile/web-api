// <copyright file="BomDiffNodeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Plm.BomDiff;

/// <summary>A compared component.</summary>
public sealed record BomDiffNodeDto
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

    /// <summary>Gets the codes down to the component.</summary>
    public IReadOnlyList<string> Path { get; init; } = [];

    /// <summary>Gets added, removed, modified or unchanged.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the redline color.</summary>
    public string Color { get; init; } = string.Empty;

    /// <summary>Gets the quantity, of the newer side when present.</summary>
    public decimal Quantity { get; init; }

    /// <summary>Gets the unit cost, of the newer side when present.</summary>
    public decimal UnitCost { get; init; }

    /// <summary>Gets the cost, of the newer side when present.</summary>
    public decimal ExtendedCost { get; init; }

    /// <summary>Gets the older quantity.</summary>
    public decimal? BeforeQuantity { get; init; }

    /// <summary>Gets the newer quantity.</summary>
    public decimal? AfterQuantity { get; init; }

    /// <summary>Gets the older unit cost.</summary>
    public decimal? BeforeUnitCost { get; init; }

    /// <summary>Gets the newer unit cost.</summary>
    public decimal? AfterUnitCost { get; init; }

    /// <summary>Gets the older cost.</summary>
    public decimal BeforeExtendedCost { get; init; }

    /// <summary>Gets the newer cost.</summary>
    public decimal AfterExtendedCost { get; init; }

    /// <summary>Gets the change of cost.</summary>
    public decimal CostDelta { get; init; }
}
