// <copyright file="AttDayTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Attendance;

/// <summary>The minutes of one day.</summary>
public sealed record AttDayTotalsDto
{
    /// <summary>Gets the local day.</summary>
    public string WorkDate { get; init; } = string.Empty;

    /// <summary>Gets the closed working minutes.</summary>
    public int WorkedMinutes { get; init; }

    /// <summary>Gets the closed break minutes.</summary>
    public int BreakMinutes { get; init; }

    /// <summary>Gets the state at the end of the day.</summary>
    public string State { get; init; } = string.Empty;

    /// <summary>Gets or initializes a value indicating whether the shift is still open.</summary>
    public bool Open { get; init; }
}
