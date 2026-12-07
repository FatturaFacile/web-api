// <copyright file="Modelo390ReturnBuilderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.CountryReturns;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class Modelo390ReturnBuilderTests
{
    [Fact]
    public void Build_SumsTheYearAndListsTheResultOfEveryQuarter()
    {
        var vatReturn = Modelo390ReturnBuilder.Build(2026, Quarters(), "EUR");

        Assert.Equal(("ES", "modelo-390", "2026-01-01", "2026-12-31"), (vatReturn.Country, vatReturn.Form, vatReturn.From, vatReturn.To));
        Assert.Equal((400m, 84m, 52.5m, 31.5m), (Amount(vatReturn, "07"), Amount(vatReturn, "09"), Amount(vatReturn, "29"), Amount(vatReturn, "46")));
        Assert.Equal([10.5m, 42m, 0m, -21m], new[] { "T1", "T2", "T3", "T4" }.Select(code => Amount(vatReturn, code)));
        Assert.Equal(19, vatReturn.Boxes.Count);
        Assert.Equal((84m, 52.5m, 31.5m, 0m), (vatReturn.OutputVat, vatReturn.InputVat, vatReturn.Payable, vatReturn.Credit));
        Assert.Empty(vatReturn.Warnings);
    }

    [Fact]
    public void Build_NeedsFourQuarters() =>
        Assert.Throws<ArgumentException>(() => Modelo390ReturnBuilder.Build(2026, [], "EUR"));

    [Fact]
    public void Build_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => Modelo390ReturnBuilder.Build(2026, null!, "EUR"));

    private static decimal Amount(CountryVatReturnDto vatReturn, string code) => vatReturn.Boxes.Single(b => string.Equals(b.Code, code, StringComparison.Ordinal)).Amount;

    private static CountryVatFigures[] Quarters() =>
    [
        Quarter(1, 100m, 21m, 50m, 10.5m),
        Quarter(2, 200m, 42m, 0m, 0m),
        Quarter(3, 0m, 0m, 0m, 0m),
        Quarter(4, 100m, 21m, 200m, 42m),
    ];

    private static CountryVatFigures Quarter(int number, decimal outputBase, decimal outputTax, decimal inputBase, decimal inputTax)
    {
        var first = new DateOnly(2026, ((number - 1) * 3) + 1, 1);
        return new CountryVatFigures(
            first,
            first.AddMonths(3).AddDays(-1),
            outputTax == 0m ? [] : [new VatRateAmount(21m, outputBase, outputTax)],
            inputTax == 0m ? [] : [new VatRateAmount(21m, inputBase, inputTax)],
            Configured: true);
    }
}
