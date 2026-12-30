// <copyright file="WidgetSlotsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.BusinessIntelligence;

namespace FatturaFacile.UnitTests.BusinessIntelligence;

/// <summary>Where a widget added without a position goes.</summary>
public sealed class WidgetSlotsTests
{
    /// <summary>An empty grid starts at the top left.</summary>
    [Fact]
    public void EmptyGrid_StartsAtTheOrigin() => Assert.Equal(new WidgetLayoutDto(0, 0, 6, 4), WidgetSlots.FirstFree([], 6, 4));

    /// <summary>The first hole is used, else the row below everything.</summary>
    [Fact]
    public void TakesTheFirstHole_ElseTheBottom()
    {
        List<WidgetLayoutDto> taken = [new(0, 0, 6, 4)];

        Assert.Equal(new WidgetLayoutDto(6, 0, 6, 4), WidgetSlots.FirstFree(taken, 6, 4));
        Assert.Equal(new WidgetLayoutDto(0, 4, 12, 2), WidgetSlots.FirstFree(taken, 20, 2));
    }
}
