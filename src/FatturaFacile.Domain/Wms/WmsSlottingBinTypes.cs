// <copyright file="WmsSlottingBinTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// The bin types a slotting rule can send stock to (Laravel "WmsSlottingRule::TargetBinTypes").
/// </summary>
public static class WmsSlottingBinTypes
{
    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = ["storage", "picking", "bulk", "receiving", "staging", "shipping", "quarantine", "transit"];
}
