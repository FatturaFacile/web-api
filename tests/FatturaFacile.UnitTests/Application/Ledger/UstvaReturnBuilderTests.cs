// <copyright file="UstvaReturnBuilderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.CountryReturns;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class UstvaReturnBuilderTests
{
    [Fact]
    public void Build_FillsTheKennzahlenFromTheRates()
    {
        var figures = CountryReturnHarness.Figures(
            [new VatRateAmount(0m, 500m, 0m), new VatRateAmount(7m, 1000m, 70m), new VatRateAmount(19m, 800m, 152m), new VatRateAmount(21m, 100m, 21m)],
            [new VatRateAmount(19m, 500m, 95m)]);

        var vatReturn = UstvaReturnBuilder.Build(figures, "EUR", 10m);

        Assert.Equal(("DE", "ustva"), (vatReturn.Country, vatReturn.Form));
        Assert.Equal(["81", "86", "35", "41", "66", "39", "83"], vatReturn.Boxes.Select(b => b.Code));
        Assert.Equal((800m, 152m, 19m), (Box(vatReturn, "81").Base, Box(vatReturn, "81").Amount, Box(vatReturn, "81").Rate));
        Assert.Equal((1000m, 70m), (Box(vatReturn, "86").Base, Box(vatReturn, "86").Amount));
        Assert.Equal((100m, 21m), (Box(vatReturn, "35").Base, Box(vatReturn, "35").Amount));
        Assert.Equal((500m, 0m), (Box(vatReturn, "41").Base, Box(vatReturn, "41").Amount));
        Assert.Equal((500m, 95m), (Box(vatReturn, "66").Base, Box(vatReturn, "66").Amount));
        Assert.Equal(10m, Box(vatReturn, "39").Amount);
        Assert.Equal(138m, Box(vatReturn, "83").Amount);
        Assert.Equal((243m, 95m, 10m, 138m, 0m), (vatReturn.OutputVat, vatReturn.InputVat, vatReturn.CreditBroughtForward, vatReturn.Payable, vatReturn.Credit));
        Assert.Empty(vatReturn.Warnings);
    }

    [Fact]
    public void Build_ASurplusOfInputTaxIsACreditAndNegativeInBox83()
    {
        var figures = CountryReturnHarness.Figures([], [new VatRateAmount(19m, 500m, 95m)], configured: false);

        var vatReturn = UstvaReturnBuilder.Build(figures, "EUR", 0m);

        Assert.Equal(-95m, Box(vatReturn, "83").Amount);
        Assert.Equal((0m, 95m), (vatReturn.Payable, vatReturn.Credit));
        Assert.Equal(CountryVatReturnFactory.NotConfigured, Assert.Single(vatReturn.Warnings));
    }

    [Fact]
    public void Build_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => UstvaReturnBuilder.Build(null!, "EUR", 0m));

    private static CountryVatReturnBoxDto Box(CountryVatReturnDto vatReturn, string code) => vatReturn.Boxes.Single(b => string.Equals(b.Code, code, StringComparison.Ordinal));
}
