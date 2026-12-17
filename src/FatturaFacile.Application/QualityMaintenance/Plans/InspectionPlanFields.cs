// <copyright file="InspectionPlanFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.QualityMaintenance.Plans;

/// <summary>The fields of an inspection plan.</summary>
public abstract record InspectionPlanFields
{
    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the scope.</summary>
    public Optional<string?> Scope { get; init; }

    /// <summary>Gets the product.</summary>
    public Optional<Guid?> ItemId { get; init; }

    /// <summary>Gets the product category.</summary>
    public Optional<string?> ItemCategory { get; init; }

    /// <summary>Gets the production order.</summary>
    public Optional<Guid?> ProductionOrderId { get; init; }

    /// <summary>Gets the production order reference.</summary>
    public Optional<string?> ProductionOrderReference { get; init; }

    /// <summary>Gets the covered standards.</summary>
    public Optional<IReadOnlyDictionary<string, bool>?> Standards { get; init; }

    /// <summary>Gets the sampling method.</summary>
    public Optional<string?> SamplingMethod { get; init; }

    /// <summary>Gets the acceptance quality limit level.</summary>
    public Optional<string?> AqlLevel { get; init; }

    /// <summary>Gets the fixed sample size.</summary>
    public Optional<int?> SampleSize { get; init; }

    /// <summary>Gets the description.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets whether the plan is in use.</summary>
    public Optional<bool?> IsActive { get; init; }

    /// <summary>Gets the characteristics, replacing the current ones.</summary>
    public Optional<IReadOnlyList<InspectionPlanItemInput>?> Items { get; init; }
}
