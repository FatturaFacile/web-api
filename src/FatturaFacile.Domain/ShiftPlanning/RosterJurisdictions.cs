// <copyright file="RosterJurisdictions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ShiftPlanning;

/// <summary>The labour-law regime of an establishment: it selects the compliance rules, the public holidays and the time zone.</summary>
public static class RosterJurisdictions
{
    /// <summary>Switzerland (Labour Act).</summary>
    public const string Switzerland = "CH";

    /// <summary>Italy (D.Lgs. 66/2003 and the collective agreements).</summary>
    public const string Italy = "IT";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Switzerland, Italy];
}
