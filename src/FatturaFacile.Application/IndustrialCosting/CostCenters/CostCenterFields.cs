// <copyright file="CostCenterFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.IndustrialCosting.CostCenters;

/// <summary>The fields of a cost center.</summary>
public abstract record CostCenterFields
{
    /// <summary>Gets the parent.</summary>
    public Optional<Guid?> ParentId { get; init; }

    /// <summary>Gets the code.</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the description.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the class.</summary>
    public Optional<string?> Category { get; init; }

    /// <summary>Gets the sub category.</summary>
    public Optional<string?> SubCategory { get; init; }

    /// <summary>Gets the position in the waterfall.</summary>
    public Optional<int?> AllocationOrder { get; init; }

    /// <summary>Gets the normal capacity.</summary>
    public Optional<decimal?> CapacityNormalHours { get; init; }

    /// <summary>Gets the practical capacity.</summary>
    public Optional<decimal?> CapacityPracticalHours { get; init; }

    /// <summary>Gets the fixed costs.</summary>
    public Optional<decimal?> FixedCostPool { get; init; }

    /// <summary>Gets the variable costs.</summary>
    public Optional<decimal?> VariableCostPool { get; init; }

    /// <summary>Gets the depreciation delta.</summary>
    public Optional<decimal?> KalkulatorischeDepreciationDelta { get; init; }

    /// <summary>Gets the imputed interest rate.</summary>
    public Optional<decimal?> KalkulatorischeInterestRate { get; init; }

    /// <summary>Gets the invested capital.</summary>
    public Optional<decimal?> InvestedCapitalBase { get; init; }

    /// <summary>Gets the standard hourly rate.</summary>
    public Optional<decimal?> StandardHourlyRate { get; init; }

    /// <summary>Gets the MES machine center.</summary>
    public Optional<Guid?> MesMachineCenterId { get; init; }

    /// <summary>Gets the ledger account prefix.</summary>
    public Optional<string?> GlAccountPrefix { get; init; }

    /// <summary>Gets a value indicating whether the center is active.</summary>
    public Optional<bool?> IsActive { get; init; }
}
