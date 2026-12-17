// <copyright file="InspectionPlanDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.QualityMaintenance.Plans;

/// <summary>An inspection plan revision.</summary>
public sealed record InspectionPlanDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the revision.</summary>
    public int Revision { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the scope.</summary>
    public string Scope { get; init; } = string.Empty;

    /// <summary>Gets the product.</summary>
    public Guid? ItemId { get; init; }

    /// <summary>Gets the product category.</summary>
    public string? ItemCategory { get; init; }

    /// <summary>Gets the production order.</summary>
    public Guid? ProductionOrderId { get; init; }

    /// <summary>Gets the production order reference.</summary>
    public string? ProductionOrderReference { get; init; }

    /// <summary>Gets the covered standards.</summary>
    public IReadOnlyDictionary<string, bool>? Standards { get; init; }

    /// <summary>Gets the sampling method.</summary>
    public string SamplingMethod { get; init; } = string.Empty;

    /// <summary>Gets the acceptance quality limit level.</summary>
    public string? AqlLevel { get; init; }

    /// <summary>Gets the sample size.</summary>
    public int? SampleSize { get; init; }

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets a value indicating whether the plan is in use.</summary>
    public bool IsActive { get; init; }

    /// <summary>Gets the replaced revision.</summary>
    public Guid? PreviousRevisionId { get; init; }

    /// <summary>Gets when it was created.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the number of characteristics.</summary>
    public int ItemsCount { get; init; }

    /// <summary>Gets the characteristics; null in lists.</summary>
    public IReadOnlyList<InspectionPlanItemDto>? Items { get; init; }
}
