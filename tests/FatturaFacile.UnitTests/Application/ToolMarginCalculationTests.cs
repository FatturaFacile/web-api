// <copyright file="ToolMarginCalculationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Tools.PriceMargin;

namespace FatturaFacile.UnitTests.Application;

/// <summary>Margin and markup.</summary>
public sealed class ToolMarginCalculationTests
{
    /// <summary>Price, markup and margin describe the same sale.</summary>
    /// <param name="mode">The known value.</param>
    /// <param name="value">Its amount.</param>
    /// <param name="price">The expected price.</param>
    [Theory]
    [InlineData(MarginModes.Price, 100, 100)]
    [InlineData(MarginModes.Margin, 40, 100)]
    [InlineData(MarginModes.Markup, 50, 90)]
    public void EveryMode_GivesThePrice(string mode, decimal value, decimal price)
    {
        var result = MarginCalculation.Calculate(Input(60m, mode, value));

        Assert.Equal(price, result.List.Price);
        Assert.Equal(price - 60m, result.List.Profit);
        Assert.Equal(Math.Round(price * 0.081m, 2, MidpointRounding.AwayFromZero), result.List.Vat);
        Assert.Equal(result.List.Price + result.List.Vat, result.List.Gross);
        Assert.Null(result.Discounted);
    }

    /// <summary>The discounted price comes from the unrounded price, and the largest discount never sells below cost.</summary>
    [Fact]
    public void Discount_UsesTheUnroundedPrice()
    {
        var discounted = MarginCalculation.Calculate(Input(10m, MarginModes.Margin, 70m, discount: 10m));
        var maximum = MarginCalculation.Calculate(Input(2m, MarginModes.Price, 3m));

        Assert.Equal(33.33m, discounted.List.Price);
        Assert.Equal(30.00m, discounted.Discounted!.Price);
        Assert.Equal(33.33m, maximum.MaximumDiscountPercent);
    }

    /// <summary>Without a cost there is no markup, without a price no margin, and below cost there is no discount left.</summary>
    [Fact]
    public void Edges_AreEmpty()
    {
        var noCost = MarginCalculation.Calculate(Input(0m, MarginModes.Price, 10m));
        var noPrice = MarginCalculation.Calculate(Input(10m, MarginModes.Price, 0m));

        Assert.Null(noCost.List.MarkupPercent);
        Assert.Equal(100m, noCost.List.MarginPercent);
        Assert.Null(noPrice.List.MarginPercent);
        Assert.Equal(-10m, noPrice.List.Profit);
        Assert.Null(noPrice.MaximumDiscountPercent);
    }

    /// <summary>A margin of 100 %, a negative price and a discount above 100 % are refused.</summary>
    /// <param name="mode">The known value.</param>
    /// <param name="value">Its amount.</param>
    /// <param name="discount">The discount.</param>
    /// <param name="valid">Whether it is accepted.</param>
    [Theory]
    [InlineData(MarginModes.Margin, "100", 0, false)]
    [InlineData(MarginModes.Margin, "99.99", 0, true)]
    [InlineData(MarginModes.Margin, "-20", 0, true)]
    [InlineData(MarginModes.Price, "-1", 0, false)]
    [InlineData(MarginModes.Markup, "-101", 0, false)]
    [InlineData(MarginModes.Markup, "500", 101, false)]
    [InlineData("other", "1", 0, false)]
    public void Validator_ChecksTheRanges(string mode, string value, decimal discount, bool valid)
    {
        var validator = new CalculateMarginQueryValidator();

        Assert.Equal(valid, validator.Validate(new CalculateMarginQuery(Input(10m, mode, decimal.Parse(value, CultureInfo.InvariantCulture), discount))).IsValid);
    }

    private static MarginInput Input(decimal cost, string mode, decimal value, decimal discount = 0m) =>
        new() { Country = "CH", VatRate = 8.1m, Cost = cost, Mode = mode, Value = value, DiscountPercent = discount };
}
