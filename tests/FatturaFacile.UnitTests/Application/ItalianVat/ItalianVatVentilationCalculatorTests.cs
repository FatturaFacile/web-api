// <copyright file="ItalianVatVentilationCalculatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ItalianVat;
using FatturaFacile.Application.ItalianVat.Receipts;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.UnitTests.Application.ItalianVat;

public sealed class ItalianVatVentilationCalculatorTests
{
    [Fact]
    public void Ventilate_SplitsByThePurchases()
    {
        var result = ItalianVatVentilationCalculator.Ventilate(1000m, [new(22m, 600m, "N4"), new(10m, 300m), new(0m, 100m, "N4")]);

        Assert.Equal(
            [
                new ItalianVatVentilationLine(22m, null, 60m, 600m, 491.80m, 108.20m),
                new ItalianVatVentilationLine(10m, null, 30m, 300m, 272.73m, 27.27m),
                new ItalianVatVentilationLine(0m, "N4", 10m, 100m, 100m, 0m),
            ],
            result.Lines);
        Assert.Equal((864.53m, 135.47m), (result.TotalTaxable, result.TotalVat));
    }

    [Fact]
    public void Ventilate_TheLastLineTakesTheRemainder()
    {
        var result = ItalianVatVentilationCalculator.Ventilate(100m, [new(22m, 1m), new(10m, 1m), new(4m, 1m)]);

        Assert.Equal([33.33m, 33.33m, 33.34m], result.Lines.Select(line => line.Gross));
        Assert.All(result.Lines, line => Assert.Equal(33.33m, line.Share));
        Assert.Equal(100m, result.TotalTaxable + result.TotalVat);
    }

    [Fact]
    public void Ventilate_RefusesUnusableInput()
    {
        static string Code(decimal takings, params ItalianVatPurchaseBasisLine[] basis) =>
            Assert.Throws<BusinessRuleViolationException>(() => ItalianVatVentilationCalculator.Ventilate(takings, basis)).Code;

        Assert.Equal(ItalianVatRefusals.TakingsMustBePositiveCode, Code(0m, new ItalianVatPurchaseBasisLine(22m, 1m)));
        Assert.Equal(ItalianVatRefusals.PurchaseBasisNegativeCode, Code(10m, new ItalianVatPurchaseBasisLine(22m, -1m)));
        Assert.Equal(ItalianVatRefusals.PurchaseBasisEmptyCode, Code(10m, new ItalianVatPurchaseBasisLine(22m, 0m), new ItalianVatPurchaseBasisLine(10m, null)));
        Assert.Equal(ItalianVatRefusals.VatNatureRequired, Code(10m, new ItalianVatPurchaseBasisLine(null, 5m)));
        Assert.Throws<ArgumentNullException>(() => ItalianVatVentilationCalculator.Ventilate(1m, null!));
    }
}
