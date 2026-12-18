// <copyright file="DailyTimeRecordDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.WorkingTime;

/// <summary>The record of a day.</summary>
public sealed record DailyTimeRecordDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the user.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the local day.</summary>
    public string WorkDate { get; init; } = string.Empty;

    /// <summary>Gets the worked minutes.</summary>
    public int WorkedMinutes { get; init; }

    /// <summary>Gets the start, in local time (Europe/Zurich).</summary>
    public string? StartTime { get; init; }

    /// <summary>Gets the end, in local time (Europe/Zurich).</summary>
    public string? EndTime { get; init; }

    /// <summary>Gets the note.</summary>
    public string? Note { get; init; }

    /// <summary>Gets the work location.</summary>
    public string? WorkLocation { get; init; }

    /// <summary>Gets the note on the work location.</summary>
    public string? WorkLocationNote { get; init; }

    /// <summary>Gets who recorded the day.</summary>
    public Guid? CreatedBy { get; init; }
}
