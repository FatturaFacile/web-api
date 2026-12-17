// <copyright file="InspectionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.ControlPlans;

namespace FatturaFacile.Application.Quality.Inspections;

/// <summary>An inspection; plan, parameters and measurements are filled on the detail.</summary>
public sealed record InspectionDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the number.</summary>
    public string Number { get; init; } = string.Empty;

    /// <summary>Gets the control plan.</summary>
    public Guid ControlPlanId { get; init; }

    /// <summary>Gets the plan version.</summary>
    public int PlanVersion { get; init; }

    /// <summary>Gets the plan summary.</summary>
    public InspectionPlanDto? Plan { get; init; }

    /// <summary>Gets the trigger stage.</summary>
    public string TriggerStage { get; init; } = string.Empty;

    /// <summary>Gets the source kind.</summary>
    public string? SourceType { get; init; }

    /// <summary>Gets the source.</summary>
    public Guid? SourceId { get; init; }

    /// <summary>Gets the source number.</summary>
    public string? SourceReference { get; init; }

    /// <summary>Gets the product.</summary>
    public Guid? ProductId { get; init; }

    /// <summary>Gets the lot.</summary>
    public Guid? LotId { get; init; }

    /// <summary>Gets the lot code.</summary>
    public string? LotCode { get; init; }

    /// <summary>Gets the serial number.</summary>
    public string? SerialNumber { get; init; }

    /// <summary>Gets the supplier.</summary>
    public Guid? SupplierId { get; init; }

    /// <summary>Gets the customer.</summary>
    public Guid? CustomerId { get; init; }

    /// <summary>Gets the inspector.</summary>
    public Guid? InspectorId { get; init; }

    /// <summary>Gets the lot quantity.</summary>
    public decimal LotQuantity { get; init; }

    /// <summary>Gets the units to check.</summary>
    public int SampleSize { get; init; }

    /// <summary>Gets the acceptance number.</summary>
    public int? AcceptNumber { get; init; }

    /// <summary>Gets the rejection number.</summary>
    public int? RejectNumber { get; init; }

    /// <summary>Gets when the first measurement was entered.</summary>
    public DateTime? InspectedAt { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the result.</summary>
    public string Result { get; init; } = string.Empty;

    /// <summary>Gets the concession reason.</summary>
    public string? ConcessionNotes { get; init; }

    /// <summary>Gets who conceded.</summary>
    public Guid? ConcededBy { get; init; }

    /// <summary>Gets a value indicating whether the source is blocked.</summary>
    public bool BlocksRelease { get; init; }

    /// <summary>Gets the non-conformity raised.</summary>
    public Guid? NcrId { get; init; }

    /// <summary>Gets when the inspection was evaluated.</summary>
    public DateTime? CompletedAt { get; init; }

    /// <summary>Gets the parameters of the plan.</summary>
    public IReadOnlyList<ControlPlanParameterDto>? Parameters { get; init; }

    /// <summary>Gets the measurements.</summary>
    public IReadOnlyList<InspectionMeasurementDto>? Measurements { get; init; }

    /// <summary>Gets the creation time.</summary>
    public DateTime? CreatedAt { get; init; }
}
