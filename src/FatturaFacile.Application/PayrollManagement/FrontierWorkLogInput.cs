// <copyright file="FrontierWorkLogInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>A day of the body of <see cref="SaveTeleworkLogsCommand"/>.</summary>
public sealed record FrontierWorkLogInput
{
    /// <summary>Gets the day.</summary>
    public Optional<DateOnly?> WorkDate { get; init; }

    /// <summary>Gets the location.</summary>
    public Optional<string?> Location { get; init; }

    /// <summary>Gets the part of the day worked there, a whole day when it is missing.</summary>
    public Optional<decimal?> DayFraction { get; init; }

    /// <summary>Gets the note.</summary>
    public Optional<string?> Note { get; init; }
}
