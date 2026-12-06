// <copyright file="GrIrAccrualCalculatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.GrIrClosings;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class GrIrAccrualCalculatorTests
{
    [Fact]
    public void Calculate_ValuesTheOpenQuantityAtTheOrderPriceInTheAccountingCurrency()
    {
        var line = Assert.Single(GrIrAccrualCalculator.Calculate([Item(received: 10m, invoiced: 4m, price: 12.5m, rate: 0.9m)]));

        Assert.Equal((6m, 0m, 75m, 67.5m, 0.9m), (line.OpenQuantity, line.OverInvoicedQuantity, line.Amount, line.AmountBase, line.ExchangeRate));
    }

    [Fact]
    public void Calculate_NetsTheReturnsAgainstTheGoodsReceived()
    {
        var line = Assert.Single(GrIrAccrualCalculator.Calculate([Item(received: 10m, returned: 3m, invoiced: 2m)]));

        Assert.Equal(5m, line.OpenQuantity);
    }

    [Fact]
    public void Calculate_AnInvoiceBeyondTheGoodsAccruesNothingAndIsReportedNotNetted()
    {
        var lines = GrIrAccrualCalculator.Calculate([Item(received: 5m, invoiced: 8m), Item(received: 2m)]);

        var only = Assert.Single(lines);
        Assert.Equal(2m, only.OpenQuantity);
        Assert.Equal(0m, only.OverInvoicedQuantity);
    }

    [Fact]
    public void Calculate_ReportsTheOverInvoicedQuantityOfAFullyInvoicedLine()
    {
        var lines = GrIrAccrualCalculator.Calculate([Item(received: 5m, invoiced: 8m)]);

        Assert.Empty(lines);
    }

    [Fact]
    public void Calculate_MoreReturnedThanReceivedIsClampedToZero() =>
        Assert.Empty(GrIrAccrualCalculator.Calculate([Item(received: 2m, returned: 5m)]));

    [Fact]
    public void Calculate_AnOrderWithoutARateUsesOne()
    {
        var line = Assert.Single(GrIrAccrualCalculator.Calculate([Item(received: 1m, price: 10m, rate: 0m)]));

        Assert.Equal((1m, 10m), (line.ExchangeRate, line.AmountBase));
    }

    [Fact]
    public void Calculate_RoundsTheAmountsAwayFromZeroToTwoDecimals()
    {
        var line = Assert.Single(GrIrAccrualCalculator.Calculate([Item(received: 3m, price: 0.335m, rate: 1m)]));

        Assert.Equal((1.01m, 1.01m), (line.Amount, line.AmountBase));
    }

    [Fact]
    public void Calculate_RejectsNullItems() => Assert.Throws<ArgumentNullException>(() => GrIrAccrualCalculator.Calculate(null!));

    [Fact]
    public void Total_SumsTheAccountingAmountsAndRoundsToTwoDecimals()
    {
        var lines = GrIrAccrualCalculator.Calculate([Item(received: 1m, price: 10.004m), Item(received: 1m, price: 5.005m)]);

        Assert.Equal(15.01m, GrIrAccrualCalculator.Total(lines));
        Assert.Equal(0m, GrIrAccrualCalculator.Total([]));
    }

    [Fact]
    public void Total_RejectsNullLines() => Assert.Throws<ArgumentNullException>(() => GrIrAccrualCalculator.Total(null!));

    private static GrIrOpenItem Item(decimal received, decimal returned = 0m, decimal invoiced = 0m, decimal price = 10m, decimal rate = 1m) =>
        new(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "EUR", rate, 10m, received, returned, invoiced, price);
}
