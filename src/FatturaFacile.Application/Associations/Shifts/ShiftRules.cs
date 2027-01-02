// <copyright file="ShiftRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Shifts;

/// <summary>The vocabulary of volunteer shifts.</summary>
public static class ShiftRules
{
    /// <summary>The shift will take place.</summary>
    public const string Planned = "planned";

    /// <summary>The volunteer covers a place.</summary>
    public const string Assigned = "assigned";

    /// <summary>The volunteer cannot come and a substitute is needed.</summary>
    public const string SubstitutionRequested = "substitution_requested";

    /// <summary>Somebody else took the place.</summary>
    public const string Replaced = "replaced";
}
