// <copyright file="InspectionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.QualityMaintenance.Inspections;

/// <summary>An inspection.</summary>
public sealed record InspectionDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the number.</summary>
    public string Number { get; init; } = string.Empty;

    /// <summary>Gets the plan.</summary>
    public Guid PlanId { get; init; }

    /// <summary>Gets the plan code.</summary>
    public string? PlanCode { get; init; }

    /// <summary>Gets the plan name.</summary>
    public string? PlanName { get; init; }

    /// <summary>Gets the plan revision.</summary>
    public int PlanRevision { get; init; }

    /// <summary>Gets the type.</summary>
    public string Type { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the computed disposition.</summary>
    public string? ComputedStatus { get; init; }

    /// <summary>Gets the lot number.</summary>
    public string? LotNumber { get; init; }

    /// <summary>Gets the serial number.</summary>
    public string? SerialNumber { get; init; }

    /// <summary>Gets the kind of referenced record.</summary>
    public string? ReferenceType { get; init; }

    /// <summary>Gets the referenced record.</summary>
    public string? ReferenceId { get; init; }

    /// <summary>Gets the label of the referenced record.</summary>
    public string? ReferenceLabel { get; init; }

    /// <summary>Gets the inspector.</summary>
    public Guid? InspectorId { get; init; }

    /// <summary>Gets the instrument.</summary>
    public Guid? InstrumentId { get; init; }

    /// <summary>Gets when it was inspected.</summary>
    public DateTime? InspectedAt { get; init; }

    /// <summary>Gets the inspected quantity.</summary>
    public decimal? QuantityInspected { get; init; }

    /// <summary>Gets the rejected quantity.</summary>
    public decimal QuantityRejected { get; init; }

    /// <summary>Gets the disposition notes.</summary>
    public string? DispositionNotes { get; init; }

    /// <summary>Gets who overrode the disposition.</summary>
    public Guid? OverriddenBy { get; init; }

    /// <summary>Gets a value indicating whether a rejection raises a non-conformity.</summary>
    public bool AutoNcr { get; init; }

    /// <summary>Gets the non-conformity.</summary>
    public Guid? NcrId { get; init; }

    /// <summary>Gets when it was completed.</summary>
    public DateTime? CompletedAt { get; init; }

    /// <summary>Gets who completed it.</summary>
    public Guid? CompletedBy { get; init; }

    /// <summary>Gets when it was created.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the counts; null in lists.</summary>
    public InspectionSummaryDto? Summary { get; init; }

    /// <summary>Gets the results; null in lists.</summary>
    public IReadOnlyList<InspectionResultDto>? Results { get; init; }
}
