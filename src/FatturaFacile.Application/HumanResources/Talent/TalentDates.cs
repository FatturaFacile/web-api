// <copyright file="TalentDates.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Talent;

/// <summary>The days the talent and training rules work with.</summary>
public static class TalentDates
{
    /// <summary>Gets the current day, in UTC.</summary>
    /// <param name="clock">The clock.</param>
    /// <returns>The day.</returns>
    public static DateOnly Today(TimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(clock);
        return DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);
    }
}
