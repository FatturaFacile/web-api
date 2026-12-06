// <copyright file="QrBillChecksTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;

namespace FatturaFacile.UnitTests.Domain.Banking;

public sealed class QrBillChecksTests
{
    private const string SwissIban = "CH9300762011623852957";
    private const string QrIban = "CH4431999123000889012";
    private const string QrReference = "210000000003139471430009017";
    private const string CreditorReference = "RF18539007547034";

    [Fact]
    public void Mod10RecursiveCheckDigit_MatchesTheOfficialExample()
    {
        Assert.Equal(7, QrBillChecks.Mod10RecursiveCheckDigit("21000000000313947143000901"));
        Assert.Equal(0, QrBillChecks.Mod10RecursiveCheckDigit(string.Empty));
        Assert.Equal(7, QrBillChecks.Mod10RecursiveCheckDigit("2100 0000 0003 1394 7143 0009 01"));
        Assert.Throws<ArgumentNullException>(() => QrBillChecks.Mod10RecursiveCheckDigit(null!));
    }

    [Theory]
    [InlineData(QrReference, true)]
    [InlineData("21 00000 00003 13947 14300 09017", true)]
    [InlineData("210000000003139471430009018", false)]
    [InlineData("21000000000313947143000901", false)]
    [InlineData("2100000000031394714300090A7", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void IsValidQrReference_ChecksLengthDigitsAndTheCheckDigit(string? reference, bool expected) =>
        Assert.Equal(expected, QrBillChecks.IsValidQrReference(reference));

    [Theory]
    [InlineData(CreditorReference, true)]
    [InlineData("rf18 5390 0754 7034", true)]
    [InlineData("RF19539007547034", false)]
    [InlineData("XX18539007547034", false)]
    [InlineData("RF18", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void IsValidCreditorReference_ChecksThePatternAndModulo97(string? reference, bool expected) =>
        Assert.Equal(expected, QrBillChecks.IsValidCreditorReference(reference));

    [Fact]
    public void CheckReference_AnOrdinaryIbanWithoutReferenceIsValid()
    {
        var check = QrBillChecks.CheckReference(SwissIban, null);

        Assert.Equal((QrBillReferenceTypes.None, null, true), (check.Type, check.Normalized, check.IsValid));
    }

    [Fact]
    public void CheckReference_AnOrdinaryIbanAcceptsACreditorReference()
    {
        var check = QrBillChecks.CheckReference(" ch93 0076 2011 6238 5295 7 ", "rf18 5390 0754 7034");

        Assert.Equal((QrBillReferenceTypes.CreditorReference, CreditorReference, true), (check.Type, check.Normalized, check.IsValid));
    }

    [Fact]
    public void CheckReference_AQrIbanAcceptsAQrReference()
    {
        var check = QrBillChecks.CheckReference(QrIban, QrReference);

        Assert.Equal((QrBillReferenceTypes.QrReference, QrReference, true), (check.Type, check.Normalized, check.IsValid));
    }

    [Theory]
    [InlineData(QrIban, null, "reference_mismatch")]
    [InlineData(QrIban, CreditorReference, "reference_mismatch")]
    [InlineData(SwissIban, QrReference, "reference_mismatch")]
    [InlineData(QrIban, "210000000003139471430009018", "invalid_reference")]
    [InlineData(SwissIban, "RF19539007547034", "invalid_reference")]
    public void CheckReference_ReportsTheReferenceError(string iban, string? reference, string expected)
    {
        var check = QrBillChecks.CheckReference(iban, reference);

        Assert.Equal([expected], check.Errors);
        Assert.False(check.IsValid);
    }

    [Theory]
    [InlineData("DE89370400440532013000")]
    [InlineData("CH9300762011623852958")]
    [InlineData(null)]
    public void CheckReference_RejectsAnAccountThatIsNotAValidSwissIban(string? iban) =>
        Assert.Contains("invalid_creditor_iban", QrBillChecks.CheckReference(iban, null).Errors);
}
