// <copyright file="TimerStoppedDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>The result of stopping the timer.</summary>
public sealed record TimerStoppedDto
{
    /// <summary>Gets the logged entry.</summary>
    public TimeEntryDto? Entry { get; init; }

    /// <summary>Gets the running timer, always empty after a stop.</summary>
    public TimerDto? Timer { get; init; }
}
