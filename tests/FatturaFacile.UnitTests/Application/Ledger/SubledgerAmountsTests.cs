// <copyright file="SubledgerAmountsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Subledgers;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class SubledgerAmountsTests
{
    [Theory]
    [InlineData(5, "5.0000")]
    [InlineData(12.34567, "12.3457")]
    [InlineData(-0.5, "-0.5000")]
    public void Format_UsesFourDecimals(double amount, string expected) =>
        Assert.Equal(expected, SubledgerAmounts.Format(Math.Round((decimal)amount, 8, MidpointRounding.ToEven)));
}
