// <copyright file="Ca3ReturnBuilderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.CountryReturns;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class Ca3ReturnBuilderTests
{
    [Fact]
    public void Build_FillsTheLinesFromTheRates()
    {
        var figures = CountryReturnHarness.Figures(
            [
                new VatRateAmount(2.1m, 100m, 2.1m),
                new VatRateAmount(5.5m, 200m, 11m),
                new VatRateAmount(8.5m, 100m, 8.5m),
                new VatRateAmount(10m, 300m, 30m),
                new VatRateAmount(20m, 1000m, 200m),
            ],
            [new VatRateAmount(20m, 400m, 80m)]);

        var vatReturn = Ca3ReturnBuilder.Build(figures, "EUR", 20m);

        Assert.Equal(("FR", "ca3"), (vatReturn.Country, vatReturn.Form));
        Assert.Equal(["01", "08", "09", "9B", "11", "16", "19", "22", "23", "25", "28", "32"], vatReturn.Boxes.Select(b => b.Code));
        Assert.Equal(
            [1700m, 200m, 11m, 30m, 2.1m, 251.6m, 80m, 20m, 100m, 0m, 151.6m, 151.6m],
            vatReturn.Boxes.Select(b => b.Amount));
        Assert.Equal((1000m, 20m), (vatReturn.Boxes[1].Base, vatReturn.Boxes[1].Rate));
        Assert.Equal((251.6m, 80m, 20m, 151.6m, 0m), (vatReturn.OutputVat, vatReturn.InputVat, vatReturn.CreditBroughtForward, vatReturn.Payable, vatReturn.Credit));
        Assert.Contains("only in the total of line 16", Assert.Single(vatReturn.Warnings), StringComparison.Ordinal);
    }

    [Fact]
    public void Build_ASurplusOfDeductibleVatIsACredit()
    {
        var figures = CountryReturnHarness.Figures([new VatRateAmount(20m, 100m, 20m)], [new VatRateAmount(20m, 250m, 50m)]);

        var vatReturn = Ca3ReturnBuilder.Build(figures, "EUR", 0m);

        Assert.Equal((30m, 0m, 0m), (vatReturn.Boxes.Single(b => string.Equals(b.Code, "25", StringComparison.Ordinal)).Amount, vatReturn.Boxes.Single(b => string.Equals(b.Code, "28", StringComparison.Ordinal)).Amount, vatReturn.Boxes.Single(b => string.Equals(b.Code, "32", StringComparison.Ordinal)).Amount));
        Assert.Equal((0m, 30m), (vatReturn.Payable, vatReturn.Credit));
        Assert.Empty(vatReturn.Warnings);
    }

    [Fact]
    public void Build_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => Ca3ReturnBuilder.Build(null!, "EUR", 0m));
}
