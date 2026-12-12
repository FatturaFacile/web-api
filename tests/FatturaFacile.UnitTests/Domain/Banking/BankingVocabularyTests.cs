// <copyright file="BankingVocabularyTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;

namespace FatturaFacile.UnitTests.Domain.Banking;

public sealed class BankingVocabularyTests
{
    [Theory]
    [InlineData("1000", true)]
    [InlineData("A.b-9", true)]
    [InlineData("", false)]
    [InlineData("12 34", false)]
    [InlineData("123456789012345678901", false)]
    public void IsLedgerAccountCode_ChecksTheShape(string code, bool expected) =>
        Assert.Equal(expected, BankingVocabulary.IsLedgerAccountCode(code));

    [Fact]
    public void IsLedgerAccountCode_RejectsNull() => Assert.False(BankingVocabulary.IsLedgerAccountCode(null));

    [Theory]
    [InlineData("credit", true)]
    [InlineData("debit", true)]
    [InlineData("other", false)]
    [InlineData(null, false)]
    public void IsDirection_KnowsTheTwoDirections(string? value, bool expected) =>
        Assert.Equal(expected, BankingVocabulary.IsDirection(value));

    [Theory]
    [InlineData("invoice", true)]
    [InlineData("passive_invoice", true)]
    [InlineData("category", false)]
    [InlineData(null, false)]
    public void IsInvoiceMatch_KnowsTheInvoiceTypes(string? value, bool expected) =>
        Assert.Equal(expected, BankingVocabulary.IsInvoiceMatch(value));

    [Theory]
    [InlineData("CH9300762011623852957", true)]
    [InlineData("IT60 X054 2811 1010 0000 0123 456", true)]
    [InlineData("1234567890123456", false)]
    [InlineData("CHXX00762011623852957", false)]
    [InlineData("CH93-0076201162385295", false)]
    [InlineData("CH93", false)]
    [InlineData(null, false)]
    public void IsIbanShape_ChecksTheShape(string? iban, bool expected) =>
        Assert.Equal(expected, BankingVocabulary.IsIbanShape(iban));

    [Fact]
    public void TheLists_HoldTheKnownValues()
    {
        Assert.Contains(BankingVocabulary.BankFee, BankingVocabulary.NonInvoiceCategories);
        Assert.Equal(4, BankingVocabulary.ExceptionCodes.Count);
        Assert.Equal(["draft", "partially_reconciled", "reconciled"], BankingVocabulary.StatementStatuses);
        Assert.Equal(["cbi", "camt053", "camt054", "csv"], BankingVocabulary.SourceFormats);
        Assert.Equal(["none", "write_off", "partial"], BankingVocabulary.DifferenceHandlings);
    }
}
