// <copyright file="RosterTeamShiftDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>A published shift of a colleague: name, template and time only, no cost.</summary>
public sealed record RosterTeamShiftDto
{
    /// <summary>Gets the identifier of the shift.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the colleague.</summary>
    public Guid? EmployeeId { get; init; }

    /// <summary>Gets the name of the colleague.</summary>
    public string? EmployeeName { get; init; }

    /// <summary>Gets the local day.</summary>
    public DateOnly ShiftDate { get; init; }

    /// <summary>Gets the template.</summary>
    public RosterTeamTemplateDto? Template { get; init; }

    /// <summary>Gets the start (UTC).</summary>
    public DateTime StartAt { get; init; }

    /// <summary>Gets the end (UTC).</summary>
    public DateTime EndAt { get; init; }

    /// <summary>Gets the tags of the supplements.</summary>
    public IReadOnlyList<string> Tags { get; init; } = [];
}
