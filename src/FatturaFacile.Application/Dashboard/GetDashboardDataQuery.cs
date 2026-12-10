// <copyright file="GetDashboardDataQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Dashboard;

/// <summary>
/// Calculates the data of the widgets of the current layout, or of the widgets named in a comma separated list.
/// </summary>
/// <param name="Widgets">The comma separated widget identifiers; empty for the widgets of the layout.</param>
public sealed record GetDashboardDataQuery(string? Widgets) : IQuery<DashboardDataDto>
{
    /// <summary>Gets the requested widget identifiers: trimmed, without blanks, in the order they were named.</summary>
    /// <returns>The identifiers.</returns>
    public IReadOnlyList<string> RequestedIds() =>
        [.. (Widgets ?? string.Empty).Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)];
}
