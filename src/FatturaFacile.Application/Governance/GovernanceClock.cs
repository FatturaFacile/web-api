// <copyright file="GovernanceClock.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;

namespace FatturaFacile.Application.Governance;

/// <summary>The current day of the governance calendar (UTC).</summary>
/// <param name="clock">The clock.</param>
public sealed class GovernanceClock(IDateTimeProvider clock)
{
    /// <summary>Gets the current instant.</summary>
    public DateTime UtcNow => clock.UtcNow;

    /// <summary>Gets the current day.</summary>
    public DateOnly Today => DateOnly.FromDateTime(clock.UtcNow);
}
