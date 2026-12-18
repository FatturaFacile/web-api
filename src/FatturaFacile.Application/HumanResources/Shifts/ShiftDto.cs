// <copyright file="ShiftDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>A planned shift.</summary>
public sealed record ShiftDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the employee (the personnel record).</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the department.</summary>
    public Guid? DepartmentId { get; init; }

    /// <summary>Gets the shift type.</summary>
    public Guid ShiftTypeId { get; init; }

    /// <summary>Gets the local day.</summary>
    public DateOnly WorkDate { get; init; }

    /// <summary>Gets the start, in local time with its offset.</summary>
    public string? StartsAt { get; init; }

    /// <summary>Gets the end, in local time with its offset.</summary>
    public string? EndsAt { get; init; }

    /// <summary>Gets the unpaid break, in minutes.</summary>
    public int BreakMinutes { get; init; }

    /// <summary>Gets the planned working minutes.</summary>
    public int PlannedMinutes { get; init; }

    /// <summary>Gets the status (draft or published).</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the source (manual, sequence, exception or roster).</summary>
    public string Source { get; init; } = string.Empty;

    /// <summary>Gets the publication that made the shift visible.</summary>
    public Guid? ShiftPublicationId { get; init; }

    /// <summary>Gets the note.</summary>
    public string? Note { get; init; }
}
