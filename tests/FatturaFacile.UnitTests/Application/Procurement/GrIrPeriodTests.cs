// <copyright file="GrIrPeriodTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.GrIrClosings;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class GrIrPeriodTests
{
    [Theory]
    [InlineData("2026-11", 2026, 11, 30)]
    [InlineData("2028-02", 2028, 2, 29)]
    [InlineData("2027-02", 2027, 2, 28)]
    [InlineData("2026-12", 2026, 12, 31)]
    public void TryEnd_ReturnsTheLastDayOfTheMonth(string period, int year, int month, int day)
    {
        Assert.True(GrIrPeriod.TryEnd(period, out var end));
        Assert.Equal(new DateOnly(year, month, day), end);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("2026-1")]
    [InlineData("2026-13")]
    [InlineData("2026-00")]
    [InlineData("2026/11")]
    [InlineData("abcd-ef")]
    [InlineData("2026-11-01")]
    public void TryEnd_RejectsAnythingButYearAndMonth(string? period)
    {
        Assert.False(GrIrPeriod.TryEnd(period, out var end));
        Assert.Equal(default, end);
    }

    [Fact]
    public void Key_WritesYearAndMonth() => Assert.Equal("2026-03", GrIrPeriod.Key(new DateOnly(2026, 3, 31)));
}
