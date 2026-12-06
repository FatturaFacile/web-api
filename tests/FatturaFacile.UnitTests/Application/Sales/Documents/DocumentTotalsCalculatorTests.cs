// <copyright file="DocumentTotalsCalculatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;

namespace FatturaFacile.UnitTests.Application.Sales.Documents;

public sealed class DocumentTotalsCalculatorTests
{
    [Theory]
    [InlineData("1.005", "1.01")]
    [InlineData("-1.005", "-1.01")]
    [InlineData("1.004", "1.00")]
    [InlineData("2.5", "2.50")]
    public void Round_RoundsToTheCentHalfAwayFromZero(string amount, string expected) =>
        Assert.Equal(decimal.Parse(expected, System.Globalization.CultureInfo.InvariantCulture), DocumentTotalsCalculator.Round(decimal.Parse(amount, System.Globalization.CultureInfo.InvariantCulture)));

    [Fact]
    public void LineNet_AppliesTheDiscountAndRoundsToTheCent()
    {
        Assert.Equal(90m, DocumentTotalsCalculator.LineNet(new PricedLine(2m, 50m, 22m, 10m)));
        Assert.Equal(33.33m, DocumentTotalsCalculator.LineNet(new PricedLine(1m, 33.33m, 22m, 0m)));
        Assert.Equal(3.33m, DocumentTotalsCalculator.LineNet(new PricedLine(3m, 1.111m, 0m, 0m)));
        Assert.Equal(0m, DocumentTotalsCalculator.LineNet(new PricedLine(5m, 10m, 22m, 100m)));
    }

    [Fact]
    public void LineNets_KeepTheOrderOfTheLines()
    {
        var nets = DocumentTotalsCalculator.LineNets([new PricedLine(1m, 10m, 0m, 0m), new PricedLine(2m, 10m, 0m, 50m)]);

        Assert.Equal([10m, 10m], nets);
        Assert.Throws<ArgumentNullException>(() => DocumentTotalsCalculator.LineNets(null!));
    }

    [Fact]
    public void Calculate_ComputesTheTaxPerRateOnTheSummedNet()
    {
        PricedLine[] lines =
        [
            new(2m, 50m, 22m, 10m),
            new(1m, 33.33m, 22m, 0m),
            new(4m, 12.5m, 10m, 0m),
        ];

        var totals = DocumentTotalsCalculator.Calculate(lines);

        Assert.Equal(183.33m, totals.Subtotal);
        Assert.Equal(10m, totals.DiscountTotal);
        Assert.Equal(173.33m, totals.TotalNet);
        Assert.Equal(32.13m, totals.TotalTax);
        Assert.Equal(205.46m, totals.TotalGross);
    }

    [Fact]
    public void Calculate_RoundsEachRateGroupNotEachLine()
    {
        PricedLine[] lines = [new(1m, 0.05m, 10m, 0m), new(1m, 0.05m, 10m, 0m), new(1m, 0.05m, 10m, 0m), new(1m, 0.05m, 10m, 0m)];

        var totals = DocumentTotalsCalculator.Calculate(lines);

        Assert.Equal(0.20m, totals.TotalNet);
        Assert.Equal(0.02m, totals.TotalTax);
        Assert.Equal(0.22m, totals.TotalGross);
    }

    [Fact]
    public void Calculate_NoLines_IsZero()
    {
        var totals = DocumentTotalsCalculator.Calculate([]);

        Assert.Equal(new DocumentTotals(0m, 0m, 0m, 0m, 0m), totals);
        Assert.Throws<ArgumentNullException>(() => DocumentTotalsCalculator.Calculate(null!));
    }
}
