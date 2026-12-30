// <copyright file="DashboardGridTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.BusinessIntelligence;

namespace FatturaFacile.UnitTests.BusinessIntelligence;

/// <summary>The rules of the dashboard grid.</summary>
public sealed class DashboardGridTests
{
    /// <summary>Rectangles stay inside the 12 columns.</summary>
    /// <param name="x">The column.</param>
    /// <param name="y">The row.</param>
    /// <param name="width">The width.</param>
    /// <param name="height">The height.</param>
    /// <param name="expected">Whether it fits.</param>
    [Theory]
    [InlineData(0, 0, 12, 1, true)]
    [InlineData(6, 5, 6, 4, true)]
    [InlineData(7, 0, 6, 1, false)]
    [InlineData(-1, 0, 2, 1, false)]
    [InlineData(0, -1, 2, 1, false)]
    [InlineData(0, 0, 0, 1, false)]
    [InlineData(0, 0, 1, 0, false)]
    public void Fits_ChecksTheBounds(int x, int y, int width, int height, bool expected) =>
        Assert.Equal(expected, DashboardGrid.Fits(new WidgetLayoutDto(x, y, width, height)));

    /// <summary>Touching edges are not an overlap; a shared cell is.</summary>
    [Fact]
    public void Overlap_NeedsASharedCell()
    {
        var first = new WidgetLayoutDto(0, 0, 6, 4);

        Assert.False(DashboardGrid.Overlap(first, new WidgetLayoutDto(6, 0, 6, 4)));
        Assert.False(DashboardGrid.Overlap(first, new WidgetLayoutDto(0, 4, 6, 4)));
        Assert.True(DashboardGrid.Overlap(first, new WidgetLayoutDto(5, 3, 2, 2)));
    }
}
