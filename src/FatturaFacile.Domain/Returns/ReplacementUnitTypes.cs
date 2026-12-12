// <copyright file="ReplacementUnitTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Returns;

/// <summary>
/// The kinds of unit an advance replacement ships (Laravel "AdvanceReplacement::UnitTypes").
/// </summary>
public static class ReplacementUnitTypes
{
    /// <summary>A new unit.</summary>
    public const string New = "new";

    /// <summary>A refurbished unit of the B-stock.</summary>
    public const string Refurbished = "refurbished";

    /// <summary>Gets every unit type.</summary>
    public static IReadOnlyList<string> All { get; } = [New, Refurbished];
}
