// <copyright file="BiViewRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>What a viewer chose on top of a dashboard.</summary>
/// <param name="Filters">An object with "period" and "filters", as the dashboard stores them.</param>
/// <param name="Drill">The drill-down steps.</param>
public sealed record BiViewRequest(JsonElement? Filters, IReadOnlyList<BiDrillStep> Drill)
{
    /// <summary>Gets the view that changes nothing.</summary>
    public static BiViewRequest Empty { get; } = new(Filters: null, []);
}
