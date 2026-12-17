// <copyright file="CalendarDayInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.WorkCenters;

/// <summary>A weekday of a weekly calendar form.</summary>
public sealed record CalendarDayInput
{
    /// <summary>Gets the ISO weekday.</summary>
    public Optional<int?> Weekday { get; init; }

    /// <summary>Gets the gross hours.</summary>
    public Optional<decimal?> AvailableHours { get; init; }
}
