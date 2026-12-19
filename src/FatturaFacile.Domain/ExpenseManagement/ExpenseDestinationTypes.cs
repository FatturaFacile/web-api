// <copyright file="ExpenseDestinationTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ExpenseManagement;

/// <summary>The destination of a trip for the per-diem allowance.</summary>
public static class ExpenseDestinationTypes
{
    /// <summary>Within the municipality of the workplace.</summary>
    public const string Municipality = "municipality";

    /// <summary>Elsewhere in the country.</summary>
    public const string Domestic = "domestic";

    /// <summary>Abroad.</summary>
    public const string International = "international";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Municipality, Domestic, International];
}
