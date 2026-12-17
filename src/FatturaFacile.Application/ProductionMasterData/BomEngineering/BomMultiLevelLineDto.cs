// <copyright file="BomMultiLevelLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionMasterData.BomEngineering;

/// <summary>A line of a multi-level explosion.</summary>
public sealed record BomMultiLevelLineDto
{
    /// <summary>Gets the level.</summary>
    public int Level { get; init; }

    /// <summary>Gets the component.</summary>
    public Guid ComponentItemId { get; init; }

    /// <summary>Gets the component code.</summary>
    public string ComponentItemCode { get; init; } = string.Empty;

    /// <summary>Gets the component name.</summary>
    public string ComponentName { get; init; } = string.Empty;

    /// <summary>Gets the parent item.</summary>
    public Guid ParentItemId { get; init; }

    /// <summary>Gets the BOM line.</summary>
    public Guid BomComponentId { get; init; }

    /// <summary>Gets the quantity without waste.</summary>
    public decimal NetQuantity { get; init; }

    /// <summary>Gets the proportional waste.</summary>
    public decimal VariableWasteQuantity { get; init; }

    /// <summary>Gets the setup waste.</summary>
    public decimal FixedWasteQuantity { get; init; }

    /// <summary>Gets the total waste.</summary>
    public decimal ScrapQuantity { get; init; }

    /// <summary>Gets the quantity needed, waste included.</summary>
    public decimal EffectiveQuantity { get; init; }

    /// <summary>Gets the unit of measure.</summary>
    public string Uom { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the component is a phantom.</summary>
    public bool IsPhantom { get; init; }

    /// <summary>Gets a value indicating whether the line comes from a flattened phantom.</summary>
    public bool ViaPhantom { get; init; }

    /// <summary>Gets a value indicating whether the component has its own BOM.</summary>
    public bool HasBom { get; init; }

    /// <summary>Gets the issue method.</summary>
    public string IssueMethod { get; init; } = string.Empty;

    /// <summary>Gets the routing operation.</summary>
    public int? OperationSequence { get; init; }

    /// <summary>Gets the substitute items.</summary>
    public IReadOnlyList<Guid> SubstituteItemIds { get; init; } = [];

    /// <summary>Gets the lead time of the component.</summary>
    public int ItemLeadTimeDays { get; init; }

    /// <summary>Gets how many days before the end item the component is needed.</summary>
    public int LeadTimeOffsetDays { get; init; }

    /// <summary>Gets the BOM number followed by the codes down to the component.</summary>
    public IReadOnlyList<string> Path { get; init; } = [];
}
