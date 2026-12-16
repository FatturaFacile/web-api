// <copyright file="BomExplosionRow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionMasterData.Boms;

/// <summary>One line of a multi level explosion.</summary>
public sealed record BomExplosionRow
{
    /// <summary>Gets the item.</summary>
    public Guid ComponentItemId { get; init; }

    /// <summary>Gets the item code.</summary>
    public string ComponentItemCode { get; init; } = string.Empty;

    /// <summary>Gets the item name.</summary>
    public string ComponentName { get; init; } = string.Empty;

    /// <summary>Gets the line.</summary>
    public Guid BomComponentId { get; init; }

    /// <summary>Gets the parent item.</summary>
    public Guid ParentItemId { get; init; }

    /// <summary>Gets the level.</summary>
    public int Level { get; init; }

    /// <summary>Gets the quantity per base.</summary>
    public decimal QuantityPer { get; init; }

    /// <summary>Gets the scrap.</summary>
    public decimal ScrapPercentage { get; init; }

    /// <summary>Gets the yield.</summary>
    public decimal YieldPercentage { get; init; }

    /// <summary>Gets the gross quantity.</summary>
    public decimal EffectiveQuantity { get; init; }

    /// <summary>Gets the unit of measure.</summary>
    public string Uom { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the line is phantom.</summary>
    public bool IsPhantom { get; init; }

    /// <summary>Gets a value indicating whether the item has a bill of its own.</summary>
    public bool HasBom { get; init; }

    /// <summary>Gets the issue method.</summary>
    public string IssueMethod { get; init; } = string.Empty;

    /// <summary>Gets the operation.</summary>
    public int? OperationSequence { get; init; }
}
