// <copyright file="ProductionInspectionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.ShopControl.Quality;

/// <summary>An inspection of production.</summary>
public sealed record ProductionInspectionDto
{
    /// <summary>Gets the inspection.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the number.</summary>
    public string InspectionNumber { get; init; } = string.Empty;

    /// <summary>Gets the plan.</summary>
    public Guid QualityPlanId { get; init; }

    /// <summary>Gets the point.</summary>
    public string InspectionPoint { get; init; } = string.Empty;

    /// <summary>Gets the production order.</summary>
    public Guid? ProductionOrderId { get; init; }

    /// <summary>Gets the operation.</summary>
    public Guid? ProductionOrderOperationId { get; init; }

    /// <summary>Gets the receipt.</summary>
    public Guid? MaterialMovementId { get; init; }

    /// <summary>Gets the item.</summary>
    public Guid? MfgItemId { get; init; }

    /// <summary>Gets the inspector.</summary>
    public Guid? InspectorId { get; init; }

    /// <summary>Gets the sample size.</summary>
    public int SampleSize { get; init; }

    /// <summary>Gets the defects.</summary>
    public int DefectCount { get; init; }

    /// <summary>Gets the quantity inspected.</summary>
    public decimal QuantityInspected { get; init; }

    /// <summary>Gets the quantity accepted.</summary>
    public decimal QuantityAccepted { get; init; }

    /// <summary>Gets the quantity rejected.</summary>
    public decimal QuantityRejected { get; init; }

    /// <summary>Gets passed or failed.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets when it was made.</summary>
    public DateTime InspectedAt { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets the measured values.</summary>
    public IReadOnlyList<InspectionResultDto> CharacteristicResults { get; init; } = [];

    /// <summary>Gets the non-conformances raised, when recorded.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<ProductionNonConformanceDto>? NonConformances { get; init; }
}
