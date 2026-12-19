// <copyright file="LmCriticalDayDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>A day on which a request would bring the department below its minimum staffing.</summary>
public sealed record LmCriticalDayDto
{
    /// <summary>Gets the day (yyyy-MM-dd).</summary>
    public string Date { get; init; } = string.Empty;

    /// <summary>Gets the people present, the candidate request included among the absent.</summary>
    public int PresentCount { get; init; }

    /// <summary>Gets the people absent, the candidate request included.</summary>
    public int AbsentCount { get; init; }

    /// <summary>Gets the people who must be present.</summary>
    public int RequiredMin { get; init; }
}
