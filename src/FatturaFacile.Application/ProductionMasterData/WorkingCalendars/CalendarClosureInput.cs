// <copyright file="CalendarClosureInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.WorkingCalendars;

/// <summary>A shutdown of a calendar form.</summary>
public sealed record CalendarClosureInput
{
    /// <summary>Gets the first day.</summary>
    public Optional<DateOnly?> StartsOn { get; init; }

    /// <summary>Gets the last day.</summary>
    public Optional<DateOnly?> EndsOn { get; init; }

    /// <summary>Gets the reason.</summary>
    public Optional<string?> Reason { get; init; }
}
