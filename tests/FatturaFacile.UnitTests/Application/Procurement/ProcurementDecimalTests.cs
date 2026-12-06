// <copyright file="ProcurementDecimalTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class ProcurementDecimalTests
{
    [Fact]
    public void Round_GoesHalfAwayFromZero()
    {
        Assert.Equal(2.35m, ProcurementDecimal.Round(2.345m));
        Assert.Equal(-2.35m, ProcurementDecimal.Round(-2.345m));
        Assert.Equal(2.3457m, ProcurementDecimal.Round(2.34565m, 4));
    }

    [Fact]
    public void PercentOf_RoundsAndGuardsAgainstAZeroWhole()
    {
        Assert.Equal(33.33m, ProcurementDecimal.PercentOf(1m, 3m));
        Assert.Equal(0m, ProcurementDecimal.PercentOf(5m, 0m));
    }

    [Fact]
    public void Text_WritesTwoDecimals()
    {
        Assert.Equal("12.50", ProcurementDecimal.Text(12.5m));
        Assert.Equal("2.35", ProcurementDecimal.Text(2.345m));
        decimal? none = null;
        Assert.Null(ProcurementDecimal.Text(none));
        decimal? one = 1m;
        Assert.Equal("1.00", ProcurementDecimal.Text(one));
    }

    [Fact]
    public void Text_WithAScale_WritesAFixedCountOfDecimals()
    {
        Assert.Equal("1.5000", ProcurementDecimal.Text(1.5m, 4));
        Assert.Equal("10", ProcurementDecimal.Text(9.5m, 0));
        decimal? missing = null;
        Assert.Null(ProcurementDecimal.Text(missing, 4));
        decimal? quarter = 0.25m;
        Assert.Equal("0.2500", ProcurementDecimal.Text(quarter, 4));
    }
}
