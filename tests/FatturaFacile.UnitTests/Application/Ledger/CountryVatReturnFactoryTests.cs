// <copyright file="CountryVatReturnFactoryTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.CountryReturns;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class CountryVatReturnFactoryTests
{
    [Fact]
    public void Box_BuildsABoxWithOptionalRateAndBase()
    {
        Assert.Equal(new CountryVatReturnBoxDto("01", "Text", null, null, 5m), CountryVatReturnFactory.Box("01", "Text", 5m));
        Assert.Equal(new CountryVatReturnBoxDto("02", "Text", 21m, 100m, 21m), CountryVatReturnFactory.Box("02", "Text", 21m, 21m, 100m));
    }

    [Fact]
    public void Create_ASurplusOfOutputVatIsPayable()
    {
        var figures = CountryReturnHarness.Figures([new VatRateAmount(21m, 1000m, 210m)], [new VatRateAmount(21m, 500m, 105m)]);

        var vatReturn = CountryVatReturnFactory.Create(CountryVatForms.Ca3, figures, "EUR", 5m, [], ["watch"]);

        Assert.Equal(("FR", "ca3", "2026-03-01", "2026-03-31", "EUR"), (vatReturn.Country, vatReturn.Form, vatReturn.From, vatReturn.To, vatReturn.Currency));
        Assert.Equal((210m, 105m, 5m, 100m, 0m), (vatReturn.OutputVat, vatReturn.InputVat, vatReturn.CreditBroughtForward, vatReturn.Payable, vatReturn.Credit));
        Assert.Equal(["watch"], vatReturn.Warnings);
    }

    [Fact]
    public void Create_ASurplusOfInputVatIsACreditAndAnUnconfiguredLedgerIsReported()
    {
        var figures = CountryReturnHarness.Figures([], [new VatRateAmount(21m, 500m, 105m)], configured: false);

        var vatReturn = CountryVatReturnFactory.Create(CountryVatForms.Ustva, figures, "EUR", 0m, [], []);

        Assert.Equal((0m, 105m), (vatReturn.Payable, vatReturn.Credit));
        Assert.Equal(CountryVatReturnFactory.NotConfigured, Assert.Single(vatReturn.Warnings));
    }

    [Fact]
    public void Create_RefusesAnUnknownForm() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => CountryVatReturnFactory.Create("f24", CountryReturnHarness.Figures([], []), "EUR", 0m, [], []));

    [Fact]
    public void Create_RejectsNullArguments()
    {
        var figures = CountryReturnHarness.Figures([], []);

        Assert.Throws<ArgumentNullException>(() => CountryVatReturnFactory.Create(null!, figures, "EUR", 0m, [], []));
        Assert.Throws<ArgumentNullException>(() => CountryVatReturnFactory.Create("ca3", null!, "EUR", 0m, [], []));
        Assert.Throws<ArgumentNullException>(() => CountryVatReturnFactory.Create("ca3", figures, null!, 0m, [], []));
        Assert.Throws<ArgumentNullException>(() => CountryVatReturnFactory.Create("ca3", figures, "EUR", 0m, null!, []));
        Assert.Throws<ArgumentNullException>(() => CountryVatReturnFactory.Create("ca3", figures, "EUR", 0m, [], null!));
    }
}
