// <copyright file="OrderVatSplitTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.Application.Sales.Invoices;

public sealed class OrderVatSplitTests
{
    [Fact]
    public void NetByRate_GroupsTheLinesByRateInOrderOfAppearance()
    {
        var bases = OrderVatSplit.NetByRate([Line(100m, 22m), Line(50m, 8.1m), Line(25m, 22m), Line(10m, 22.004m)]);

        Assert.Equal([(22m, 135m), (8.1m, 50m)], bases);
    }

    [Fact]
    public void NetByRate_DropsTheRatesWithoutNet()
    {
        var bases = OrderVatSplit.NetByRate([Line(100m, 22m), Line(0m, 8.1m), Line(50m, 4m), Line(-50m, 4m)]);

        Assert.Equal([(22m, 100m)], bases);
    }

    [Fact]
    public void NetByRate_NoLinesGiveNoBases() =>
        Assert.Empty(OrderVatSplit.NetByRate([]));

    [Fact]
    public void NetByRate_NullLines_Throw() =>
        Assert.Throws<ArgumentNullException>(() => OrderVatSplit.NetByRate(null!));

    [Fact]
    public void Split_DistributesTheAmountInProportionAndTheLastTakesTheRemainder()
    {
        var shares = OrderVatSplit.Split(100m, [(22m, 100m), (8.1m, 200m)], 300m);

        Assert.Equal([(22m, 33.33m), (8.1m, 66.67m)], shares);
        Assert.Equal(100m, shares.Sum(s => s.Amount));
    }

    [Fact]
    public void Split_ASingleRateTakesTheWholeAmount() =>
        Assert.Equal([(22m, 40m)], OrderVatSplit.Split(40m, [(22m, 100m)], 100m));

    [Fact]
    public void Split_ASharesThatRoundsToZeroIsDropped()
    {
        Assert.Equal([(22m, 0.01m)], OrderVatSplit.Split(0.01m, [(22m, 1000m), (8.1m, 1m)], 1001m));
        Assert.Equal([(8.1m, 0.01m)], OrderVatSplit.Split(0.01m, [(22m, 1m), (8.1m, 1000m)], 1001m));
    }

    [Fact]
    public void Split_NullBases_Throw() =>
        Assert.Throws<ArgumentNullException>(() => OrderVatSplit.Split(1m, null!, 1m));

    private static SalesOrderItem Line(decimal net, decimal rate)
    {
        var item = new SalesOrderItem(Guid.NewGuid(), "Line", 1m, Math.Abs(net), rate);
        item.SetAmounts(0m, net);
        return item;
    }
}
