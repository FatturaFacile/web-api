// <copyright file="RosterLaborStrategies.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ShiftPlanning;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>Selects the labour rules of a jurisdiction.</summary>
public static class RosterLaborStrategies
{
    private static readonly ChRosterLaborStrategy Switzerland = new();

    private static readonly ItRosterLaborStrategy Italy = new();

    /// <summary>Gets the strategy of a jurisdiction.</summary>
    /// <param name="jurisdiction">The jurisdiction; anything but Italy is treated as Switzerland.</param>
    /// <returns>The strategy.</returns>
    public static RosterLaborStrategy For(string jurisdiction) =>
        string.Equals(jurisdiction, RosterJurisdictions.Italy, StringComparison.Ordinal) ? Italy : Switzerland;
}
