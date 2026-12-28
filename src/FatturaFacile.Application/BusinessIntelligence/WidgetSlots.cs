// <copyright file="WidgetSlots.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Finds where a new widget goes.</summary>
public static class WidgetSlots
{
    /// <summary>The first free rectangle of the given size, scanning the rows from the top.</summary>
    /// <param name="taken">The rectangles in use.</param>
    /// <param name="width">The width.</param>
    /// <param name="height">The height.</param>
    /// <returns>The rectangle.</returns>
    public static WidgetLayoutDto FirstFree(IReadOnlyList<WidgetLayoutDto> taken, int width, int height)
    {
        ArgumentNullException.ThrowIfNull(taken);
        var w = Math.Clamp(width, 1, DashboardGrid.Columns);
        var bottom = taken.Count == 0 ? 0 : taken.Max(r => r.Y + r.H);
        for (var y = 0; y < bottom; y++)
        {
            for (var x = 0; x + w <= DashboardGrid.Columns; x++)
            {
                var candidate = new WidgetLayoutDto(x, y, w, height);
                if (!taken.Any(other => DashboardGrid.Overlap(candidate, other)))
                {
                    return candidate;
                }
            }
        }

        return new WidgetLayoutDto(0, bottom, w, height);
    }
}
