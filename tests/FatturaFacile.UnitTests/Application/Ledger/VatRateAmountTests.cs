// <copyright file="VatRateAmountTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.CountryReturns;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class VatRateAmountTests
{
    [Fact]
    public void Sum_AddsTheBasesAndTheTaxAndDropsTheRate()
    {
        var sum = VatRateAmount.Sum([new VatRateAmount(7m, 100m, 7m), new VatRateAmount(19m, 200m, 38m)]);

        Assert.Equal(new VatRateAmount(0m, 300m, 45m), sum);
    }

    [Fact]
    public void Sum_OfNothingIsZero() =>
        Assert.Equal(new VatRateAmount(0m, 0m, 0m), VatRateAmount.Sum([]));

    [Fact]
    public void Sum_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => VatRateAmount.Sum(null!));
}
