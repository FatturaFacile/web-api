// <copyright file="Modelo303ReturnBuilderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.CountryReturns;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class Modelo303ReturnBuilderTests
{
    [Fact]
    public void Build_FillsTheCasillasFromTheRates()
    {
        var vatReturn = Modelo303ReturnBuilder.Build(Figures(), "EUR", 31.5m);

        Assert.Equal(("ES", "modelo-303"), (vatReturn.Country, vatReturn.Form));
        Assert.Equal(["01", "03", "04", "06", "07", "09", "27", "28", "29", "45", "46", "64", "67", "69", "71"], vatReturn.Boxes.Select(b => b.Code));
        Assert.Equal(
            [100m, 4m, 200m, 20m, 1000m, 210m, 236.5m, 500m, 105m, 105m, 131.5m, 131.5m, 31.5m, 100m, 100m],
            vatReturn.Boxes.Select(b => b.Amount));
        Assert.Equal((236.5m, 105m, 31.5m, 100m, 0m), (vatReturn.OutputVat, vatReturn.InputVat, vatReturn.CreditBroughtForward, vatReturn.Payable, vatReturn.Credit));
    }

    [Fact]
    public void Build_WarnsAboutRatesWithoutACasilla()
    {
        var vatReturn = Modelo303ReturnBuilder.Build(Figures(), "EUR", 0m);

        Assert.Contains("only in the total of casilla 27", Assert.Single(vatReturn.Warnings), StringComparison.Ordinal);
    }

    [Fact]
    public void Warnings_AreEmptyWhenEveryRateHasACasilla()
    {
        var figures = CountryReturnHarness.Figures([new VatRateAmount(21m, 100m, 21m)], []);

        Assert.Empty(Modelo303ReturnBuilder.Warnings(figures));
    }

    [Fact]
    public void Boxes_ACreditLeavesANegativeResult()
    {
        var figures = CountryReturnHarness.Figures([], [new VatRateAmount(21m, 100m, 21m)]);

        var boxes = Modelo303ReturnBuilder.Boxes(figures, 0m);

        Assert.Equal(-21m, boxes.Single(b => string.Equals(b.Code, "71", StringComparison.Ordinal)).Amount);
    }

    [Fact]
    public void Methods_RejectNull()
    {
        Assert.Throws<ArgumentNullException>(() => Modelo303ReturnBuilder.Build(null!, "EUR", 0m));
        Assert.Throws<ArgumentNullException>(() => Modelo303ReturnBuilder.Boxes(null!, 0m));
        Assert.Throws<ArgumentNullException>(() => Modelo303ReturnBuilder.Warnings(null!));
    }

    private static CountryVatFigures Figures() =>
        CountryReturnHarness.Figures(
            [new VatRateAmount(4m, 100m, 4m), new VatRateAmount(5m, 50m, 2.5m), new VatRateAmount(10m, 200m, 20m), new VatRateAmount(21m, 1000m, 210m)],
            [new VatRateAmount(21m, 500m, 105m)]);
}
