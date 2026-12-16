// <copyright file="FxEntryEvents.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.FxHedging;

/// <summary>The events that generate an accounting entry of a contract (Laravel "EntryEvent").</summary>
public static class FxEntryEvents
{
    /// <summary>A mark-to-market valuation.</summary>
    public const string Valuation = "valuation";

    /// <summary>A settlement.</summary>
    public const string Settlement = "settlement";

    /// <summary>The recycling of the hedge reserve.</summary>
    public const string Recycling = "recycling";

    /// <summary>Gets every event.</summary>
    public static IReadOnlyList<string> All { get; } = [Valuation, Settlement, Recycling];
}
