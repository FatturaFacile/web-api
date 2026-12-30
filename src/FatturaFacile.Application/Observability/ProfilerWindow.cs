// <copyright file="ProfilerWindow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.Observability;

/// <summary>The "hours" and "limit" of a profiler list, as received.</summary>
/// <param name="Hours">The window in hours.</param>
/// <param name="Limit">The most rows.</param>
public sealed record ProfilerWindow(string? Hours, string? Limit)
{
    /// <summary>The window in hours.</summary>
    /// <param name="fallback">The default.</param>
    /// <returns>The hours.</returns>
    public int HoursOr(int fallback) => int.TryParse(Hours, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) ? value : fallback;

    /// <summary>The most rows.</summary>
    /// <returns>The limit, 20 by default.</returns>
    public int RowLimit() => int.TryParse(Limit, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) ? value : 20;
}
