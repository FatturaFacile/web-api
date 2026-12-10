// <copyright file="CpqCalculationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Cpq;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Cpq;

public sealed class CpqCalculationTests
{
    [Fact]
    public void Line_ComputesListNetCostAndMargin()
    {
        var result = MarginCalculator.ForLine(new MarginLine(2m, 100m, 10m, 30m, 10m));

        Assert.Equal(200m, result.ListTotal);
        Assert.Equal(10m, result.DiscountPercentage);
        Assert.Equal(180m, result.NetTotal);
        Assert.Equal(80m, result.CostTotal);
        Assert.Equal(100m, result.MarginAmount);
        Assert.Equal(55.56m, result.MarginPercent);
    }

    [Fact]
    public void Line_AppliesTheCostExchangeRateAndTreatsAZeroRateAsOne()
    {
        var converted = MarginCalculator.ForLine(new MarginLine(2m, 100m, 10m, 30m, 10m, 2m));
        var zeroRate = MarginCalculator.ForLine(new MarginLine(2m, 100m, 10m, 30m, 10m, 0m));

        Assert.Equal(160m, converted.CostTotal);
        Assert.Equal(11.11m, converted.MarginPercent);
        Assert.Equal(80m, zeroRate.CostTotal);
    }

    [Fact]
    public void Line_ClampsTheDiscountAndHasNoPercentageForAZeroNetPrice()
    {
        var over = MarginCalculator.ForLine(new MarginLine(1m, 100m, 150m, 10m, 0m));
        var under = MarginCalculator.ForLine(new MarginLine(1m, 100m, -5m, 10m, 0m));

        Assert.Equal(100m, over.DiscountPercentage);
        Assert.Equal(0m, over.NetTotal);
        Assert.Null(over.MarginPercent);
        Assert.Equal(-10m, over.MarginAmount);
        Assert.Equal(0m, under.DiscountPercentage);
        Assert.Equal(100m, under.NetTotal);
        Assert.Throws<ArgumentNullException>(() => MarginCalculator.ForLine(null!));
    }

    [Fact]
    public void Calculate_AppliesGlobalDiscountSurchargeAndSetupCost()
    {
        var lines = new[] { new MarginLine(1m, 100m, 0m, 40m, 0m), new MarginLine(1m, 50m, 20m, 10m, 0m) };

        var result = MarginCalculator.Calculate(lines, new MarginHeader(10m, 5m, 20m));

        Assert.Equal(2, result.Lines.Count);
        Assert.Equal(150m, result.Totals.ListTotal);
        Assert.Equal(10m, result.Totals.LineDiscountTotal);
        Assert.Equal(10m, result.Totals.GlobalDiscountPercent);
        Assert.Equal(14m, result.Totals.GlobalDiscountAmount);
        Assert.Equal(5m, result.Totals.SurchargeAmount);
        Assert.Equal(131m, result.Totals.NetTotal);
        Assert.Equal(70m, result.Totals.CostTotal);
        Assert.Equal(61m, result.Totals.MarginAmount);
        Assert.Equal(46.56m, result.Totals.MarginPercent);
    }

    [Fact]
    public void Calculate_IgnoresNegativeHeaderFiguresAndHandlesNoLines()
    {
        var clamped = MarginCalculator.Calculate([new MarginLine(1m, 100m, 0m, 0m, 0m)], new MarginHeader(150m, -5m, -9m));
        var empty = MarginCalculator.Calculate([]);

        Assert.Equal(100m, clamped.Totals.GlobalDiscountPercent);
        Assert.Equal(0m, clamped.Totals.NetTotal);
        Assert.Equal(0m, clamped.Totals.SurchargeAmount);
        Assert.Equal(0m, clamped.Totals.CostTotal);
        Assert.Null(empty.Totals.MarginPercent);
        Assert.Equal(0m, empty.Totals.ListTotal);
        Assert.Throws<ArgumentNullException>(() => MarginCalculator.Calculate(null!));
    }

    [Fact]
    public void Round2_RoundsHalfAwayFromZero()
    {
        Assert.Equal(1.01m, MarginCalculator.Round2(1.005m));
        Assert.Equal(-1.01m, MarginCalculator.Round2(-1.005m));
        Assert.Null(MarginCalculator.MarginPercent(10m, 0m));
        Assert.Equal(50m, MarginCalculator.MarginPercent(50m, 100m));
    }

    [Fact]
    public void MarginLines_SkipAnOptionalLineThatWasNotTaken()
    {
        var harness = new CpqHarness();
        var quote = harness.Sales.AddQuote();
        var taken = harness.AddLine(quote, unitPrice: 10m, cost: 4m, position: 0);
        var optionalTaken = harness.AddLine(quote, unitPrice: 20m, optional: true, selected: true, position: 1);
        var optionalSkipped = harness.AddLine(quote, unitPrice: 30m, optional: true, selected: false, position: 2);

        var lines = QuoteMarginLines.From([taken, optionalTaken, optionalSkipped], 2m);

        Assert.Equal(2, lines.Count);
        Assert.Equal(4m, lines[0].UnitCost);
        Assert.Equal(2m, lines[0].CostExchangeRate);
        Assert.Throws<ArgumentNullException>(() => QuoteMarginLines.From(null!));
    }

    [Fact]
    public void SignatureToken_IsRandomAndHashesWithSha256()
    {
        var first = QuoteSignatureToken.Create();
        var second = QuoteSignatureToken.Create();

        Assert.Equal(64, first.Length);
        Assert.NotEqual(first, second);
        Assert.Equal("ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad", QuoteSignatureToken.Hash("abc"));
        Assert.Throws<ArgumentNullException>(() => QuoteSignatureToken.Hash(null!));
    }

    [Fact]
    public void PayloadHash_IsStableAndChangesWithTheQuote()
    {
        var harness = new CpqHarness();
        var quote = harness.Sales.AddQuote(validUntil: new DateOnly(2026, 7, 1));
        var first = harness.AddLine(quote, unitPrice: 10m, position: 0);
        var second = harness.AddLine(quote, unitPrice: 20m, position: 1);
        quote.SetTotals(30m, 0m, 30m, 6.6m, 36.6m);

        var hash = QuotePayloadHasher.Hash(quote, [first, second]);
        var reordered = QuotePayloadHasher.Hash(quote, [second, first]);
        quote.SetTotals(30m, 0m, 31m, 6.6m, 36.6m);
        var changed = QuotePayloadHasher.Hash(quote, [first, second]);
        var withoutValidity = QuotePayloadHasher.Hash(harness.Sales.AddQuote("QT-2026-0002"), []);

        Assert.Equal(64, hash.Length);
        Assert.Equal(hash, reordered);
        Assert.NotEqual(hash, changed);
        Assert.NotEqual(hash, withoutValidity);
        Assert.Throws<ArgumentNullException>(() => QuotePayloadHasher.Hash(null!, []));
        Assert.Throws<ArgumentNullException>(() => QuotePayloadHasher.Hash(quote, null!));
    }

    [Fact]
    public void Locales_MapTheTwoLetterLanguagesToTheSupportedLocales()
    {
        Assert.True(CpqLocales.IsSupported("de"));
        Assert.False(CpqLocales.IsSupported("es"));
        Assert.False(CpqLocales.IsSupported(null));
        Assert.Equal("de-CH", CpqLocales.ToLocaleCode("de").Value);
        Assert.Equal("fr-CH", CpqLocales.ToLocaleCode("fr").Value);
        Assert.Equal("en", CpqLocales.ToLocaleCode("en").Value);
        Assert.Equal("it-CH", CpqLocales.ToLocaleCode("it").Value);
        Assert.Equal("it-CH", CpqLocales.ToLocaleCode("xx").Value);
        Assert.Equal("it-CH", CpqLocales.ToLocaleCode(null).Value);
    }

    [Fact]
    public void Evidence_StoresTheSignatureOfTheCustomer()
    {
        var link = new QuoteSignatureRequest(Guid.NewGuid(), "hash", "it", SalesFixtures.Now.AddDays(1));

        link.MarkSigned(new QuoteSignatureEvidence("Jane", "CEO", "PO-1", "typed", "Jane", "[]", "10.0.0.1", "agent", "abc"), SalesFixtures.Now);

        Assert.Equal(QuoteSignatureStatuses.SignedOnline, link.Status);
        Assert.Equal("PO-1", link.PurchaseOrderNumber);
        Assert.Equal("abc", link.PayloadHash);
        Assert.Equal(SalesFixtures.Now, link.SignedAt);
        Assert.Throws<ArgumentNullException>(() => link.MarkSigned(null!, SalesFixtures.Now));
    }
}
