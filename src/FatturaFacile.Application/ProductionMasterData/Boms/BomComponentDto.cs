// <copyright file="BomComponentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionMasterData.Boms;

/// <summary>A line of a bill of materials.</summary>
public sealed record BomComponentDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the item.</summary>
    public Guid ComponentItemId { get; init; }

    /// <summary>Gets the item code.</summary>
    public string? ComponentItemCode { get; init; }

    /// <summary>Gets the order.</summary>
    public int Sequence { get; init; }

    /// <summary>Gets the quantity.</summary>
    public decimal QuantityPer { get; init; }

    /// <summary>Gets the unit of measure.</summary>
    public string Uom { get; init; } = string.Empty;

    /// <summary>Gets the scrap.</summary>
    public decimal ScrapPercentage { get; init; }

    /// <summary>Gets the yield.</summary>
    public decimal YieldPercentage { get; init; }

    /// <summary>Gets a value indicating whether the line is phantom.</summary>
    public bool IsPhantom { get; init; }

    /// <summary>Gets the issue method.</summary>
    public string IssueMethod { get; init; } = string.Empty;

    /// <summary>Gets the operation.</summary>
    public int? OperationSequence { get; init; }

    /// <summary>Gets the fixed scrap.</summary>
    public decimal FixedScrapQuantity { get; init; }

    /// <summary>Gets the substitutes.</summary>
    public IReadOnlyList<Guid> SubstituteItemIds { get; init; } = [];

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }
}
