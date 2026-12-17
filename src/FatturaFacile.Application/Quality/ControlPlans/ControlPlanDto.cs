// <copyright file="ControlPlanDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quality.ControlPlans;

/// <summary>A control plan with its ordered parameters.</summary>
public sealed record ControlPlanDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the version.</summary>
    public int Version { get; init; }

    /// <summary>Gets the product.</summary>
    public Guid? ProductId { get; init; }

    /// <summary>Gets the product category.</summary>
    public Guid? ProductCategoryId { get; init; }

    /// <summary>Gets the trigger stage.</summary>
    public string TriggerStage { get; init; } = string.Empty;

    /// <summary>Gets the sampling method.</summary>
    public string SamplingMethod { get; init; } = string.Empty;

    /// <summary>Gets N of the periodic sampling.</summary>
    public int? SamplingEveryN { get; init; }

    /// <summary>Gets the AQL.</summary>
    public decimal? Aql { get; init; }

    /// <summary>Gets the inspection level.</summary>
    public string InspectionLevel { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the plan is active.</summary>
    public bool IsActive { get; init; }

    /// <summary>Gets a value indicating whether the plan is mandatory.</summary>
    public bool IsMandatory { get; init; }

    /// <summary>Gets the instructions.</summary>
    public string? Instructions { get; init; }

    /// <summary>Gets the parameters.</summary>
    public IReadOnlyList<ControlPlanParameterDto> Parameters { get; init; } = [];

    /// <summary>Gets the creation time.</summary>
    public DateTime? CreatedAt { get; init; }
}
