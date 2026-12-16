// <copyright file="IndustrialCostCenterDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.IndustrialCosting.CostCenters;

/// <summary>A cost center of the BAB.</summary>
public sealed record IndustrialCostCenterDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the parent.</summary>
    public Guid? ParentId { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the class.</summary>
    public string Category { get; init; } = string.Empty;

    /// <summary>Gets the sub category.</summary>
    public string? SubCategory { get; init; }

    /// <summary>Gets the position in the waterfall.</summary>
    public int AllocationOrder { get; init; }

    /// <summary>Gets the normal capacity.</summary>
    public decimal CapacityNormalHours { get; init; }

    /// <summary>Gets the practical capacity.</summary>
    public decimal CapacityPracticalHours { get; init; }

    /// <summary>Gets the fixed costs.</summary>
    public decimal FixedCostPool { get; init; }

    /// <summary>Gets the variable costs.</summary>
    public decimal VariableCostPool { get; init; }

    /// <summary>Gets the depreciation delta.</summary>
    public decimal KalkulatorischeDepreciationDelta { get; init; }

    /// <summary>Gets the imputed interest rate.</summary>
    public decimal KalkulatorischeInterestRate { get; init; }

    /// <summary>Gets the invested capital.</summary>
    public decimal InvestedCapitalBase { get; init; }

    /// <summary>Gets the standard hourly rate.</summary>
    public decimal StandardHourlyRate { get; init; }

    /// <summary>Gets the MES machine center.</summary>
    public Guid? MesMachineCenterId { get; init; }

    /// <summary>Gets the ledger account prefix.</summary>
    public string? GlAccountPrefix { get; init; }

    /// <summary>Gets a value indicating whether the center is active.</summary>
    public bool IsActive { get; init; }

    /// <summary>Gets when the center was created.</summary>
    public DateTime? CreatedAt { get; init; }
}
