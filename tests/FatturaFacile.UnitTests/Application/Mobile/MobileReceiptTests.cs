// <copyright file="MobileReceiptTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Mobile.Receipts;

namespace FatturaFacile.UnitTests.Application.Mobile;

public sealed class MobileReceiptTests
{
    private const string ItalianReceipt =
        "SUPERMERCATO ROSSI SRL\n" +
        "Via Roma 1, Como\n" +
        "P.IVA 01234567890\n" +
        "Data: 15/03/2026\n" +
        "Pane            2,50\n" +
        "Latte           1,20\n" +
        "Imponibile      3,03\n" +
        "IVA 22%         0,67\n" +
        "TOTALE EURO     3,70";

    private const string SwissReceipt =
        "Migros Lugano\n" +
        "CHE-123.456.789 MWST\n" +
        "Quittung 12.03.26\n" +
        "Total CHF 45.90\n" +
        "MWST 8.1% 3.44";

    [Fact]
    public void Parse_ReadsAnItalianReceipt()
    {
        var result = ReceiptTextParser.Parse(ItalianReceipt);

        Assert.Equal("SUPERMERCATO ROSSI SRL", result.Vendor);
        Assert.Equal("2026-03-15", result.Date);
        Assert.Equal(3.70m, result.Total);
        Assert.Equal("EUR", result.Currency);
        Assert.Equal(0.67m, result.VatAmount);
        Assert.Equal(22m, result.VatRate);
        Assert.Equal("IT01234567890", result.VatNumber);
        Assert.Equal(1m, result.Confidence);
    }

    [Fact]
    public void Parse_ReadsASwissReceipt()
    {
        var result = ReceiptTextParser.Parse(SwissReceipt);

        Assert.Equal("Migros Lugano", result.Vendor);
        Assert.Equal("2026-03-12", result.Date);
        Assert.Equal(45.90m, result.Total);
        Assert.Equal("CHF", result.Currency);
        Assert.Equal(3.44m, result.VatAmount);
        Assert.Equal(8.1m, result.VatRate);
        Assert.Equal("CHE-123.456.789 MWST", result.VatNumber);
        Assert.Equal(1m, result.Confidence);
    }

    [Fact]
    public void Parse_FallsBackToTheLargestAmountWhenNoLineSaysTotal()
    {
        var result = ReceiptTextParser.Parse("Bar Centrale\n12,50\n3,00");

        Assert.Equal(12.50m, result.Total);
        Assert.Equal("Bar Centrale", result.Vendor);
        Assert.Null(result.Date);
        Assert.Null(result.VatNumber);
        Assert.Null(result.VatAmount);
        Assert.Null(result.VatRate);
        Assert.Equal(0.5m, result.Confidence);
    }

    [Fact]
    public void Parse_FindsNothingInTextWithoutFields()
    {
        var result = ReceiptTextParser.Parse("???\n12");

        Assert.Null(result.Vendor);
        Assert.Null(result.Total);
        Assert.Null(result.Date);
        Assert.Equal("EUR", result.Currency);
        Assert.Equal(0m, result.Confidence);
    }

    [Theory]
    [InlineData("Totale 1.234,56", "1234.56")]
    [InlineData("Totale 1'234.50", "1234.50")]
    [InlineData("Gesamtbetrag CHF 99.00", "99.00")]
    [InlineData("A payer 7,5 puis 8,25", "8.25")]
    [InlineData("Subtotal 10,00\nTotal 12,20", "12.20")]
    public void Parse_ReadsTheAmountsOfDifferentLocales(string text, string expected) =>
        Assert.Equal(decimal.Parse(expected, CultureInfo.InvariantCulture), ReceiptTextParser.Parse(text).Total);

    [Theory]
    [InlineData("Data 15-03-26", "2026-03-15")]
    [InlineData("Datum 15.03.2026", "2026-03-15")]
    [InlineData("Date 2026-03-15", "2026-03-15")]
    [InlineData("Data 31/02/2026", null)]
    [InlineData("Data 15/13/2026", null)]
    [InlineData("Data 00/01/2026", null)]
    public void Parse_ReadsTheDateInTheCommonFormats_AndRejectsImpossibleOnes(string text, string? expected) =>
        Assert.Equal(expected, ReceiptTextParser.Parse(text).Date);

    [Theory]
    [InlineData("Partita IVA: 12345678901", "IT12345678901")]
    [InlineData("VAT: IT 01234567890", "IT01234567890")]
    [InlineData("vat fr12345678901", "FR12345678901")]
    [InlineData("CHE 123.456.789 TVA", "CHE 123.456.789 TVA")]
    [InlineData("P.IVA 123", null)]
    public void Parse_ReadsTheVatNumber(string text, string? expected) =>
        Assert.Equal(expected, ReceiptTextParser.Parse(text).VatNumber);

    [Theory]
    [InlineData("Fr. 12.50", "CHF")]
    [InlineData("Prezzo CHF 5.00", "CHF")]
    [InlineData("Prezzo 5,00", "EUR")]
    public void Parse_TellsTheCurrentCurrency(string text, string currency) =>
        Assert.Equal(currency, ReceiptTextParser.Parse(text).Currency);

    [Fact]
    public void Parse_TakesTheVendorFromTheFirstLinesAndSkipsHeadings()
    {
        Assert.Equal("Bar Roma", ReceiptTextParser.Parse("Scontrino fiscale\n12345\nBar Roma").Vendor);
        Assert.Null(ReceiptTextParser.Parse("1\n2\n3\n4\n5\nBar Roma").Vendor);
        Assert.Equal(120, ReceiptTextParser.Parse(new string('a', 150)).Vendor!.Length);
    }

    [Fact]
    public void Parse_KeepsLookingForTheVatLineThatCarriesFigures()
    {
        var result = ReceiptTextParser.Parse("IVA\nIVA 10% 1,00");

        Assert.Equal(1.00m, result.VatAmount);
        Assert.Equal(10m, result.VatRate);
    }

    [Fact]
    public void Parse_ReadsAVatRateWithoutAnAmount()
    {
        var result = ReceiptTextParser.Parse("IVA 4,5%");

        Assert.Equal(4.5m, result.VatRate);
        Assert.Null(result.VatAmount);
    }

    [Fact]
    public void Parse_IgnoresAmountsTooBigToRepresent()
    {
        var result = ReceiptTextParser.Parse("Totale " + new string('9', 40) + ",99");

        Assert.Null(result.Total);
    }

    [Fact]
    public void Parse_RejectsNull() => _ = Assert.Throws<ArgumentNullException>(() => ReceiptTextParser.Parse(null!));

    [Fact]
    public async Task Handler_ParsesTheText_AndTheValidatorChecksIt()
    {
        var handler = new ParseReceiptQueryHandler();
        var validator = new ParseReceiptQueryValidator();

        var result = await handler.Handle(new ParseReceiptQuery(SwissReceipt), default);

        Assert.Equal(45.90m, result.Total);
        Assert.True((await validator.ValidateAsync(new ParseReceiptQuery("x"))).IsValid);
        Assert.False((await validator.ValidateAsync(new ParseReceiptQuery(null))).IsValid);
        Assert.False((await validator.ValidateAsync(new ParseReceiptQuery(string.Empty))).IsValid);
        Assert.True((await validator.ValidateAsync(new ParseReceiptQuery(new string('x', 10000)))).IsValid);
        Assert.False((await validator.ValidateAsync(new ParseReceiptQuery(new string('x', 10001)))).IsValid);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }
}
