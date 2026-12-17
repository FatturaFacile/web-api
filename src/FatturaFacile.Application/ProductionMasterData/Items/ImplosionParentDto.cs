// <copyright file="ImplosionParentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionMasterData.Items;

/// <summary>A parent reached walking up the bills.</summary>
public sealed record ImplosionParentDto
{
    /// <summary>Gets the level, 1 for a direct parent.</summary>
    public int Level { get; init; }

    /// <summary>Gets the parent item.</summary>
    public Guid ParentItemId { get; init; }

    /// <summary>Gets the parent code.</summary>
    public string ParentItemCode { get; init; } = string.Empty;

    /// <summary>Gets the parent name.</summary>
    public string ParentItemName { get; init; } = string.Empty;

    /// <summary>Gets the parent type.</summary>
    public string ParentItemType { get; init; } = string.Empty;

    /// <summary>Gets the bill.</summary>
    public Guid BomId { get; init; }

    /// <summary>Gets the bill number.</summary>
    public string BomNumber { get; init; } = string.Empty;

    /// <summary>Gets the revision.</summary>
    public string Revision { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the parent is a phantom.</summary>
    public bool IsPhantom { get; init; }

    /// <summary>Gets the quantity on the line.</summary>
    public decimal QuantityPer { get; init; }

    /// <summary>Gets the quantity of the item per unit of this parent.</summary>
    public decimal CumulativeCoefficient { get; init; }

    /// <summary>Gets a value indicating whether nothing uses this parent.</summary>
    public bool IsTopLevel { get; init; }

    /// <summary>Gets the item codes from the item up to the parent.</summary>
    public IReadOnlyList<string> Path { get; init; } = [];
}
