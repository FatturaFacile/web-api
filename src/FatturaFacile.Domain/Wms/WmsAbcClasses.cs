// <copyright file="WmsAbcClasses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// The ABC velocity classes a slotting rule can target (Laravel "WmsSlottingRule::AbcClasses").
/// </summary>
public static class WmsAbcClasses
{
    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = ["A", "B", "C"];
}
