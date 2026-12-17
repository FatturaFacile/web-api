// <copyright file="BomDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionMasterData.Boms;

/// <summary>A bill of materials revision.</summary>
public sealed record BomDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the number.</summary>
    public string BomNumber { get; init; } = string.Empty;

    /// <summary>Gets the produced item.</summary>
    public Guid MfgItemId { get; init; }

    /// <summary>Gets the item code.</summary>
    public string? ItemCode { get; init; }

    /// <summary>Gets the item name.</summary>
    public string? ItemName { get; init; }

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the revision.</summary>
    public string Revision { get; init; } = string.Empty;

    /// <summary>Gets the version.</summary>
    public int Version { get; init; }

    /// <summary>Gets the type.</summary>
    public string BomType { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the base quantity.</summary>
    public decimal BaseQuantity { get; init; }

    /// <summary>Gets the unit of measure.</summary>
    public string Uom { get; init; } = string.Empty;

    /// <summary>Gets the start of validity.</summary>
    public DateOnly? EffectiveFrom { get; init; }

    /// <summary>Gets the end of validity.</summary>
    public DateOnly? EffectiveTo { get; init; }

    /// <summary>Gets the approver.</summary>
    public Guid? ApprovedBy { get; init; }

    /// <summary>Gets the approval time.</summary>
    public DateTime? ApprovedAt { get; init; }

    /// <summary>Gets the source revision.</summary>
    public Guid? SupersedesBomId { get; init; }

    /// <summary>Gets the engineering change.</summary>
    public Guid? EngineeringChangeOrderId { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets the number of lines.</summary>
    public int ComponentsCount { get; init; }

    /// <summary>Gets the lines, when read in full.</summary>
    public IReadOnlyList<BomComponentDto>? Components { get; init; }

    /// <summary>Gets the co-products, when the lines are loaded.</summary>
    public IReadOnlyList<BomCoProductDto>? CoProducts { get; init; }

    /// <summary>Gets the creation time.</summary>
    public DateTime? CreatedAt { get; init; }
}
