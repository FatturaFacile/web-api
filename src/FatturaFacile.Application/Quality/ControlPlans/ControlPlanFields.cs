// <copyright file="ControlPlanFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.ControlPlans;

/// <summary>The sent fields of a control plan.</summary>
public record ControlPlanFields
{
    /// <summary>Gets the code, accepted only on creation.</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the product.</summary>
    public Optional<Guid?> ProductId { get; init; }

    /// <summary>Gets the product category.</summary>
    public Optional<Guid?> ProductCategoryId { get; init; }

    /// <summary>Gets the trigger stage.</summary>
    public Optional<string?> TriggerStage { get; init; }

    /// <summary>Gets the sampling method.</summary>
    public Optional<string?> SamplingMethod { get; init; }

    /// <summary>Gets N of the periodic sampling.</summary>
    public Optional<int?> SamplingEveryN { get; init; }

    /// <summary>Gets the AQL.</summary>
    public Optional<decimal?> Aql { get; init; }

    /// <summary>Gets the inspection level.</summary>
    public Optional<string?> InspectionLevel { get; init; }

    /// <summary>Gets a value indicating whether the plan is active.</summary>
    public Optional<bool?> IsActive { get; init; }

    /// <summary>Gets a value indicating whether the plan is mandatory.</summary>
    public Optional<bool?> IsMandatory { get; init; }

    /// <summary>Gets the instructions.</summary>
    public Optional<string?> Instructions { get; init; }

    /// <summary>Gets the parameters, replacing the current ones.</summary>
    public Optional<IReadOnlyList<ControlPlanParameterLine>?> Parameters { get; init; }
}
