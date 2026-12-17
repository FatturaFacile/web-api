// <copyright file="QmcNcrDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Nonconformities;

namespace FatturaFacile.Application.QualityMaintenance.Ncrs;

/// <summary>A non-conformity of the quality module merged with its quality-maintenance details.</summary>
public sealed record QmcNcrDto
{
    /// <summary>Gets the id.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the number.</summary>
    public string Number { get; init; } = string.Empty;

    /// <summary>Gets the title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the source.</summary>
    public string Source { get; init; } = string.Empty;

    /// <summary>Gets the severity.</summary>
    public string Severity { get; init; } = string.Empty;

    /// <summary>Gets the status of the quality module.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the status refined by the quality-maintenance details.</summary>
    public string EffectiveStatus { get; init; } = string.Empty;

    /// <summary>Gets the extended status.</summary>
    public string? ExtendedStatus { get; init; }

    /// <summary>Gets the detection date.</summary>
    public DateOnly DetectedAt { get; init; }

    /// <summary>Gets who detected it.</summary>
    public Guid? DetectedBy { get; init; }

    /// <summary>Gets the owner.</summary>
    public Guid? OwnerId { get; init; }

    /// <summary>Gets the containment action.</summary>
    public string? ContainmentAction { get; init; }

    /// <summary>Gets the root cause.</summary>
    public string? RootCause { get; init; }

    /// <summary>Gets the closure time.</summary>
    public DateTime? ClosedAt { get; init; }

    /// <summary>Gets the closure notes.</summary>
    public string? ClosureNotes { get; init; }

    /// <summary>Gets the product.</summary>
    public Guid? ProductId { get; init; }

    /// <summary>Gets the lot.</summary>
    public string? LotNumber { get; init; }

    /// <summary>Gets the affected quantity.</summary>
    public decimal QuantityAffected { get; init; }

    /// <summary>Gets the defective quantity.</summary>
    public decimal QuantityDefective { get; init; }

    /// <summary>Gets the defect code.</summary>
    public string? DefectCode { get; init; }

    /// <summary>Gets what is done with the affected goods.</summary>
    public string? ContainmentDisposition { get; init; }

    /// <summary>Gets when the containment was applied.</summary>
    public DateTime? ContainmentAppliedAt { get; init; }

    /// <summary>Gets the estimated cost.</summary>
    public decimal EstimatedCost { get; init; }

    /// <summary>Gets the actual cost.</summary>
    public decimal ActualCost { get; init; }

    /// <summary>Gets the due date.</summary>
    public DateOnly? DueDate { get; init; }

    /// <summary>Gets a value indicating whether it is open past its due date.</summary>
    public bool IsOverdue { get; init; }

    /// <summary>Gets the inspection that raised it.</summary>
    public Guid? InspectionId { get; init; }

    /// <summary>Gets the number of that inspection.</summary>
    public string? InspectionNumber { get; init; }

    /// <summary>Gets the CAPA actions; absent in lists.</summary>
    public IReadOnlyList<CapaActionDto>? CapaActions { get; init; }

    /// <summary>Gets the 8D reports; absent in lists.</summary>
    public IReadOnlyList<QmcEightDRefDto>? EightDReports { get; init; }
}
