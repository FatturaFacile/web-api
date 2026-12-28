// <copyright file="RetailPromotionEngineTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FiscalRetail;
using FatturaFacile.Domain.FiscalRetail;

namespace FatturaFacile.UnitTests.Application.FiscalRetail;

/// <summary>The rules of the promotion engine and of the promotion fields.</summary>
public sealed class RetailPromotionEngineTests
{
    private static readonly Guid Coffee = Guid.NewGuid();

    /// <summary>A percentage is spread over the lines by VAT rate and locks them.</summary>
    [Fact]
    public void Percentage_IsSpread_AndLocksTheLines()
    {
        var first = new RetailPromotion { Code = "A", Name = "A", Value = 10m, Priority = 2 };
        var second = new RetailPromotion { Code = "B", Name = "B", Value = 50m, Priority = 1 };

        var applied = RetailPromotionEngine.Evaluate([new(null, 1m, 10m, 22m), new(null, 2m, 5m, 10m)], [second, first]);

        var only = Assert.Single(applied);
        Assert.Equal(2m, only.DiscountNet);
        Assert.Equal([new RetailRateDiscountDto(10m, 1m), new RetailRateDiscountDto(22m, 1m)], only.ByRate);
    }

    /// <summary>Stackable promotions work on what is left, and a fixed amount never exceeds it.</summary>
    [Fact]
    public void Stackable_WorksOnWhatIsLeft()
    {
        var half = new RetailPromotion { Code = "H", Name = "H", Value = 50m, Priority = 2, IsStackable = true };
        var amount = new RetailPromotion { Code = "F", Name = "F", Type = RetailPromotionTypes.Fixed, Value = 100m, IsStackable = true };

        var applied = RetailPromotionEngine.Evaluate([new(null, 1m, 10m, 22m)], [half, amount]);

        Assert.Equal([5m, 5m], applied.Select(a => a.DiscountNet));
    }

    /// <summary>A minimum subtotal not reached leaves the ticket alone.</summary>
    [Fact]
    public void Minimum_NotReached_AppliesNothing() =>
        Assert.Empty(RetailPromotionEngine.Evaluate([new(null, 1m, 10m, 22m)], [new RetailPromotion { Value = 10m, MinSubtotal = 11m }]));

    /// <summary>Buy two get one gives away the cheapest whole units of the product.</summary>
    [Fact]
    public void BuyXGetY_GivesTheCheapestUnits()
    {
        var promotion = new RetailPromotion { Type = RetailPromotionTypes.BuyXGetY, ProductId = Coffee, BuyQuantity = 2, GetQuantity = 1 };

        var applied = RetailPromotionEngine.Evaluate([new(Coffee, 2m, 3m, 10m), new(Coffee, 4m, 2m, 10m), new(null, 9m, 1m, 10m)], [promotion]);

        Assert.Equal(4m, Assert.Single(applied).DiscountNet);
    }

    /// <summary>Period, weekdays and time windows, midnight included.</summary>
    /// <param name="days">The weekdays.</param>
    /// <param name="from">The start.</param>
    /// <param name="to">The end.</param>
    /// <param name="expected">Whether it runs on Monday at 23:00.</param>
    [Theory]
    [InlineData("", null, null, true)]
    [InlineData("1,7", null, null, true)]
    [InlineData("2", null, null, false)]
    [InlineData("", "22:00", "02:00", true)]
    [InlineData("", "09:00", "18:00", false)]
    public void IsActiveAt_ChecksDaysAndWindow(string days, string? from, string? to, bool expected)
    {
        var monday = new DateTime(2026, 12, 28, 23, 0, 0, DateTimeKind.Utc);
        var promotion = new RetailPromotion { Weekdays = days, TimeFrom = from, TimeTo = to };

        Assert.Equal(expected, RetailPromotionEngine.IsActiveAt(promotion, monday, monday));
        Assert.False(RetailPromotionEngine.IsActiveAt(new RetailPromotion { EndsAt = monday.AddDays(-1) }, monday, monday));
        Assert.False(RetailPromotionEngine.IsActiveAt(new RetailPromotion { IsActive = false }, monday, monday));
    }

    /// <summary>The fields depend on the kind.</summary>
    [Fact]
    public void Fields_DependOnTheKind()
    {
        var validator = new RetailPromotionInputValidator();

        Assert.True(validator.Validate(new RetailPromotionInput { Code = "P", Name = "P", Type = "percentage", Value = 10m }).IsValid);
        Assert.False(validator.Validate(new RetailPromotionInput { Code = "P", Name = "P", Type = "percentage", Value = 101m }).IsValid);
        Assert.False(validator.Validate(new RetailPromotionInput { Code = "P", Name = "P", Type = "buy_x_get_y" }).IsValid);
        Assert.False(validator.Validate(new RetailPromotionInput { Code = "P", Name = "P", Type = "fixed", Value = 1m, TimeFrom = "25:00" }).IsValid);
        Assert.Equal([1, 3], RetailPromotionWeekdays.Parse(RetailPromotionWeekdays.Format([3, 1])));
    }
}
