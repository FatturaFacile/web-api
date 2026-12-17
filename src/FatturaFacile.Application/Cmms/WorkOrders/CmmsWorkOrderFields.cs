// <copyright file="CmmsWorkOrderFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Cmms.WorkOrders;

/// <summary>The fields of a work order as sent.</summary>
public abstract record CmmsWorkOrderFields
{
    /// <summary>Gets the asset.</summary>
    public Optional<Guid?> AssetId { get; init; }

    /// <summary>Gets the type.</summary>
    public Optional<string?> Type { get; init; }

    /// <summary>Gets the initial status.</summary>
    public Optional<string?> Status { get; init; }

    /// <summary>Gets the title.</summary>
    public Optional<string?> Title { get; init; }

    /// <summary>Gets the description.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the priority.</summary>
    public Optional<string?> Priority { get; init; }

    /// <summary>Gets the failure mode.</summary>
    public Optional<string?> FailureMode { get; init; }

    /// <summary>Gets the symptom.</summary>
    public Optional<string?> Symptom { get; init; }

    /// <summary>Gets the root cause.</summary>
    public Optional<string?> RootCause { get; init; }

    /// <summary>Gets the resolution.</summary>
    public Optional<string?> ResolutionNotes { get; init; }

    /// <summary>Gets when the asset failed.</summary>
    public Optional<DateTime?> FailedAt { get; init; }

    /// <summary>Gets when the work is planned.</summary>
    public Optional<DateTime?> ScheduledFor { get; init; }

    /// <summary>Gets the due date.</summary>
    public Optional<DateOnly?> DueDate { get; init; }

    /// <summary>Gets the assigned user.</summary>
    public Optional<Guid?> AssignedToUserId { get; init; }

    /// <summary>Gets the technician.</summary>
    public Optional<Guid?> TechnicianId { get; init; }
}
