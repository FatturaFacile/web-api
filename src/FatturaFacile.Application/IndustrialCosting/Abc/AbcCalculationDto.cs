// <copyright file="AbcCalculationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.IndustrialCosting.Abc;

/// <summary>An activity based calculation.</summary>
public sealed record AbcCalculationDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the allocation run.</summary>
    public Guid? RunId { get; init; }

    /// <summary>Gets the product.</summary>
    public Guid? ProductId { get; init; }

    /// <summary>Gets the production order.</summary>
    public Guid? ProductionOrderId { get; init; }

    /// <summary>Gets the lot.</summary>
    public string? LotNumber { get; init; }

    /// <summary>Gets the product family.</summary>
    public string? ProductFamily { get; init; }

    /// <summary>Gets the customer.</summary>
    public Guid? CustomerId { get; init; }

    /// <summary>Gets the accounting standard.</summary>
    public string ValuationStrategy { get; init; } = string.Empty;

    /// <summary>Gets the quantity of the batch.</summary>
    public decimal BatchQuantity { get; init; }

    /// <summary>Gets the direct material.</summary>
    public decimal DirectMaterialCost { get; init; }

    /// <summary>Gets the direct labor.</summary>
    public decimal DirectLaborCost { get; init; }

    /// <summary>Gets the direct machine cost.</summary>
    public decimal DirectMachineCost { get; init; }

    /// <summary>Gets the activity costs.</summary>
    public IReadOnlyList<AbcActivityCostDto> AbcIndirectActivities { get; init; } = [];

    /// <summary>Gets the inventory (industrial) cost.</summary>
    public decimal TotalIndustrialCost { get; init; }

    /// <summary>Gets the commercial and administrative overhead.</summary>
    public decimal CommercialAdminOverheadCost { get; init; }

    /// <summary>Gets the full cost.</summary>
    public decimal FullCommercialCost { get; init; }

    /// <summary>Gets the industrial cost per unit.</summary>
    public decimal UnitIndustrialCost { get; init; }

    /// <summary>Gets the full cost per unit.</summary>
    public decimal UnitFullCost { get; init; }

    /// <summary>Gets the cost per unit with a volume based overhead.</summary>
    public decimal TraditionalUnitCost { get; init; }

    /// <summary>Gets the selling price per unit.</summary>
    public decimal SellingPrice { get; init; }

    /// <summary>Gets the margin after material and labor.</summary>
    public decimal ContributionMargin1 { get; init; }

    /// <summary>Gets the margin after the machine cost.</summary>
    public decimal ContributionMargin2 { get; init; }

    /// <summary>Gets the margin after the activity costs.</summary>
    public decimal ContributionMargin3 { get; init; }

    /// <summary>Gets a value indicating whether the batch erodes the margin.</summary>
    public bool IsLowVolumeMarginErosion { get; init; }

    /// <summary>Gets when the calculation was stored.</summary>
    public DateTime? CreatedAt { get; init; }
}
