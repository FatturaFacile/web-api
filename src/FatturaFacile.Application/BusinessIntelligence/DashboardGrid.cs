// <copyright file="DashboardGrid.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>The rules of the 12-column grid: rectangles stay inside it and never overlap.</summary>
public static class DashboardGrid
{
    /// <summary>The number of columns.</summary>
    public const int Columns = 12;

    /// <summary>The most widgets of a dashboard.</summary>
    public const int MaxWidgets = 30;

    /// <summary>Whether a rectangle stays inside the grid.</summary>
    /// <param name="rectangle">The rectangle.</param>
    /// <returns><see langword="true"/> when it does.</returns>
    public static bool Fits(WidgetLayoutDto rectangle)
    {
        ArgumentNullException.ThrowIfNull(rectangle);
        return rectangle is { X: >= 0, Y: >= 0, W: >= 1, H: >= 1 } && rectangle.X + rectangle.W <= Columns;
    }

    /// <summary>Whether two rectangles share a cell.</summary>
    /// <param name="first">The first rectangle.</param>
    /// <param name="second">The second rectangle.</param>
    /// <returns><see langword="true"/> when they do.</returns>
    public static bool Overlap(WidgetLayoutDto first, WidgetLayoutDto second)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        return first.X < second.X + second.W && second.X < first.X + first.W && first.Y < second.Y + second.H && second.Y < first.Y + first.H;
    }
}
