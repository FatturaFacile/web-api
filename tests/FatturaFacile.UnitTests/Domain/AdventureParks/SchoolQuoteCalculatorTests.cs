// <copyright file="SchoolQuoteCalculatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AdventureParks;

namespace FatturaFacile.UnitTests.Domain.AdventureParks;

public sealed class SchoolQuoteCalculatorTests
{
    [Theory]
    [InlineData(31, 1, 6, 3, 3)]
    [InlineData(14, 0, 3, 0, 3)]
    [InlineData(15, 0, 3, 1, 2)]
    [InlineData(30, 0, 1, 1, 0)]
    [InlineData(10, 3, 2, 2, 0)]
    [InlineData(10, 0, 0, 0, 0)]
    public void Quote_FreesOneTeacherPerGroupOfStudentsAndOnePerDisabledStudent(int paying, int disabled, int teachers, int free, int charged)
    {
        var quote = new SchoolQuoteCalculator().Quote(paying, disabled, teachers, [7m]);

        Assert.Equal((free, charged, paying + disabled + teachers), (quote.FreeTeachers, quote.ChargedTeachers, quote.PicnicSeats));
    }

    [Fact]
    public void Quote_ChargesEveryWorkshopForTheStudentsAndTheChargedTeachers()
    {
        var quote = new SchoolQuoteCalculator().Quote(31, 1, 6, [7m, 6m]);

        Assert.Equal((31 + 3) * 13m, quote.TotalAmount);
    }

    [Fact]
    public void Quote_RoundsEachPriceToTheCent()
    {
        var quote = new SchoolQuoteCalculator().Quote(10, 0, 0, [5.555m, 0.004m]);

        Assert.Equal(10 * (5.56m + 0m), quote.TotalAmount);
    }

    [Fact]
    public void Quote_WithoutWorkshopsCostsNothing() =>
        Assert.Equal(0m, new SchoolQuoteCalculator().Quote(10, 0, 1, []).TotalAmount);

    [Fact]
    public void TheRatioAndTheSupportPerDisabledStudentAreConfigurable()
    {
        var quote = new SchoolQuoteCalculator(freeRatio: 10, freePerDisabled: 2).Quote(20, 1, 9, [1m]);

        Assert.Equal((4, 5), (quote.FreeTeachers, quote.ChargedTeachers));
    }

    [Fact]
    public void TheCalculator_RefusesARatioBelowOne_AndMissingPrices()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new SchoolQuoteCalculator(freeRatio: 0));
        Assert.Throws<ArgumentNullException>(() => new SchoolQuoteCalculator().Quote(1, 0, 0, null!));
    }
}
