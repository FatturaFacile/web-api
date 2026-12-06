// <copyright file="SwissQrBillParserTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Purchases.PassiveInvoices;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Purchases.PassiveInvoices;

public sealed class SwissQrBillParserTests
{
    [Fact]
    public void Parse_ReadsAValidQrBill()
    {
        var bill = SwissQrBillParser.Parse(QrBillPayload.Build());

        Assert.True(bill.Valid);
        Assert.Equal(QrBillPayload.QrIban, bill.Iban);
        Assert.True(bill.IsQrIban);
        Assert.Equal("Robert Schneider AG", bill.CreditorName);
        Assert.Equal("CH", bill.CreditorCountry);
        Assert.Equal(1949.75m, bill.Amount);
        Assert.Equal("CHF", bill.Currency);
        Assert.Equal("QRR", bill.ReferenceType);
        Assert.Equal(QrBillPayload.QrReference, bill.Reference);
        Assert.Equal("Invoice 4711", bill.Message);
        Assert.Empty(bill.Errors);
    }

    [Theory]
    [InlineData("\r\n")]
    [InlineData("\r")]
    public void Parse_AcceptsAnyLineBreak(string newline) =>
        Assert.True(SwissQrBillParser.Parse(QrBillPayload.Build(newline: newline)).Valid);

    [Fact]
    public void Parse_ReadsASwissAccountWithACreditorReferenceAndSpaces()
    {
        var payload = QrBillPayload.Build(QrBillPayload.Iban, "SCOR", "RF18 5390 0754 7034", currency: "EUR");

        var bill = SwissQrBillParser.Parse(payload);

        Assert.True(bill.Valid);
        Assert.False(bill.IsQrIban);
        Assert.Equal("RF18539007547034", bill.Reference);
        Assert.Equal("EUR", bill.Currency);
    }

    [Fact]
    public void Parse_ReadsABillWithoutReferenceNorAmountNorMessage()
    {
        var payload = QrBillPayload.Build(QrBillPayload.Iban, "NON", string.Empty, amount: string.Empty, message: string.Empty);

        var bill = SwissQrBillParser.Parse(payload);

        Assert.True(bill.Valid);
        Assert.Null(bill.Reference);
        Assert.Null(bill.Amount);
        Assert.Null(bill.Message);
    }

    [Theory]
    [InlineData("SPC")]
    [InlineData("")]
    public void Parse_RefusesATextThatIsTooShort(string payload)
    {
        var exception = Assert.Throws<BusinessRuleViolationException>(() => SwissQrBillParser.Parse(payload));

        Assert.Equal(SwissQrBillParser.InvalidPayloadCode, exception.Code);
    }

    [Fact]
    public void Parse_RefusesATextThatDoesNotStartWithSpc()
    {
        var payload = QrBillPayload.Build().Replace("SPC", "XXX", StringComparison.Ordinal);

        Assert.Equal(SwissQrBillParser.InvalidPayloadCode, Assert.Throws<BusinessRuleViolationException>(() => SwissQrBillParser.Parse(payload)).Code);
    }

    [Theory]
    [InlineData("version", "unsupported_version")]
    [InlineData("coding", "unsupported_coding")]
    [InlineData("trailer", "missing_trailer")]
    [InlineData("currency", "invalid_currency")]
    [InlineData("amount", "invalid_amount")]
    [InlineData("name", "missing_creditor_address")]
    [InlineData("country", "missing_creditor_address")]
    [InlineData("type", "invalid_reference_type")]
    [InlineData("reference", "invalid_reference")]
    [InlineData("iban", "invalid_creditor_iban")]
    [InlineData("mismatch", "reference_mismatch")]
    public void Parse_ReportsTheViolationsOfTheStandard(string defect, string expected)
    {
        var payload = defect switch
        {
            "version" => QrBillPayload.Build(version: "0100"),
            "coding" => QrBillPayload.Build(coding: "2"),
            "trailer" => QrBillPayload.Build(trailer: "XXX"),
            "currency" => QrBillPayload.Build(currency: "USD"),
            "amount" => QrBillPayload.Build(amount: "12.5"),
            "name" => QrBillPayload.Build(name: string.Empty),
            "country" => QrBillPayload.Build(country: string.Empty),
            "type" => QrBillPayload.Build(referenceType: "ABC"),
            "reference" => QrBillPayload.Build(reference: "210000000003139471430009018"),
            "iban" => QrBillPayload.Build(iban: "CH0000000000000000000"),
            _ => QrBillPayload.Build(referenceType: "SCOR", reference: QrBillPayload.CreditorReference),
        };

        var bill = SwissQrBillParser.Parse(payload);

        Assert.False(bill.Valid);
        Assert.Contains(expected, bill.Errors);
    }

    [Fact]
    public void Parse_ReportsAReferenceThatDisagreesWithItsDeclaredType()
    {
        var bill = SwissQrBillParser.Parse(QrBillPayload.Build(QrBillPayload.Iban, "QRR", QrBillPayload.CreditorReference));

        Assert.Contains("invalid_reference", bill.Errors);
    }

    [Fact]
    public void Parse_ListsEachViolationOnce()
    {
        var bill = SwissQrBillParser.Parse(QrBillPayload.Build(amount: "x", name: string.Empty, country: string.Empty));

        Assert.Equal(bill.Errors.Distinct(StringComparer.Ordinal).Count(), bill.Errors.Count);
    }

    [Fact]
    public void Parse_NullPayload_Throws() =>
        Assert.Throws<ArgumentNullException>(() => SwissQrBillParser.Parse(null!));
}
