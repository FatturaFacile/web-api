// <copyright file="WorkCalendarMonthInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The hours planned for a month in the body that saves a work calendar.</summary>
public sealed record WorkCalendarMonthInput
{
    /// <summary>Gets the year.</summary>
    public Optional<int?> Year { get; init; }

    /// <summary>Gets the month.</summary>
    public Optional<int?> Month { get; init; }

    /// <summary>Gets the planned hours.</summary>
    public Optional<decimal?> PlannedHours { get; init; }
}
