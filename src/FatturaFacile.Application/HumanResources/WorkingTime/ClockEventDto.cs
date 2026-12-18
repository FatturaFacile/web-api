// <copyright file="ClockEventDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.WorkingTime;

/// <summary>A clock event.</summary>
public sealed record ClockEventDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the user the event belongs to.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the instant of the event, in local time (Europe/Zurich).</summary>
    public string OccurredAt { get; init; } = string.Empty;

    /// <summary>Gets the kind.</summary>
    public string EventType { get; init; } = string.Empty;

    /// <summary>Gets the source.</summary>
    public string Source { get; init; } = string.Empty;

    /// <summary>Gets the note.</summary>
    public string? Note { get; init; }

    /// <summary>Gets the work location.</summary>
    public string? WorkLocation { get; init; }

    /// <summary>Gets the note on the work location.</summary>
    public string? WorkLocationNote { get; init; }

    /// <summary>Gets who recorded the event.</summary>
    public Guid? CreatedBy { get; init; }

    /// <summary>Gets the instant the event was deleted or replaced, in UTC.</summary>
    public string? DeletedAt { get; init; }

    /// <summary>Gets who deleted the event.</summary>
    public Guid? DeletedBy { get; init; }

    /// <summary>Gets why the event was deleted ("amended" when it was replaced).</summary>
    public string? DeletionReason { get; init; }

    /// <summary>Gets the pseudonymous identifier of the device.</summary>
    public string? SourceDevice { get; init; }

    /// <summary>Gets the event this one replaces.</summary>
    public Guid? AmendedFromId { get; init; }

    /// <summary>Gets a value indicating whether a position was stored with the event.</summary>
    public bool HasGps { get; init; }
}
