// <copyright file="NaturalOrderComparerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Collections;
using FatturaFacile.Application.Inventory.Picking;

namespace FatturaFacile.UnitTests.Application.Inventory;

public sealed class NaturalOrderComparerTests
{
    [Theory]
    [InlineData("B2", "B10", -1)]
    [InlineData("B10", "B2", 1)]
    [InlineData("B2", "B2", 0)]
    [InlineData("B02", "B2", 0)]
    [InlineData("A1", "B1", -1)]
    [InlineData("R1B", "R1", 1)]
    [InlineData("R1", "R1B", -1)]
    [InlineData("", "A", -1)]
    [InlineData("A", "", 1)]
    [InlineData("A9", "A10", -1)]
    public void Compare_OrdersRunsOfDigitsAsNumbers(string left, string right, int expected)
    {
        var result = NaturalOrderComparer.Instance.Compare(left, right);

        Assert.Equal(expected, Math.Sign(result));
    }

    [Fact]
    public void Compare_TreatsNullAsEmpty_AlsoThroughTheNonGenericContract()
    {
        IComparer plain = NaturalOrderComparer.Instance;

        Assert.Equal(0, NaturalOrderComparer.Instance.Compare(null, string.Empty));
        Assert.True(plain.Compare("B2", "B10") < 0);
        Assert.Equal(0, plain.Compare(null, null));
    }
}
