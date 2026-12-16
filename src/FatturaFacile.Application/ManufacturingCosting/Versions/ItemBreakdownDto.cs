// <copyright file="ItemBreakdownDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingCosting.Versions;

/// <summary>The standard cost of one item of a version.</summary>
public sealed record ItemBreakdownDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the version.</summary>
    public Guid RollupVersionId { get; init; }

    /// <summary>Gets the item.</summary>
    public Guid MfgItemId { get; init; }

    /// <summary>Gets the item code.</summary>
    public string ItemCode { get; init; } = string.Empty;

    /// <summary>Gets the item name.</summary>
    public string ItemName { get; init; } = string.Empty;

    /// <summary>Gets the bill of materials.</summary>
    public Guid? BomId { get; init; }

    /// <summary>Gets the routing.</summary>
    public Guid? RoutingId { get; init; }

    /// <summary>Gets the low level code.</summary>
    public int LowLevel { get; init; }

    /// <summary>Gets or initializes a value indicating whether the item is made.</summary>
    public bool IsManufactured { get; init; }

    /// <summary>Gets the base quantity.</summary>
    public decimal BaseQuantity { get; init; }

    /// <summary>Gets the material cost.</summary>
    public decimal ComponentMaterialCost { get; init; }

    /// <summary>Gets the direct labor cost.</summary>
    public decimal DirectLaborCost { get; init; }

    /// <summary>Gets the machine cost.</summary>
    public decimal MachineRunAndSetupCost { get; init; }

    /// <summary>Gets the subcontracting cost.</summary>
    public decimal SubcontractingCost { get; init; }

    /// <summary>Gets the overhead.</summary>
    public decimal ManufacturingOverheadSurcharge { get; init; }

    /// <summary>Gets the secondary output credit.</summary>
    public decimal CoProductByProductCredit { get; init; }

    /// <summary>Gets the standard unit cost.</summary>
    public decimal TotalStandardUnitCost { get; init; }

    /// <summary>Gets the cost kept out of inventory.</summary>
    public decimal ExcludedNonProductionCost { get; init; }
}
