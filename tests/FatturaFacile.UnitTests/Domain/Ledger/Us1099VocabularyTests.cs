// <copyright file="Us1099VocabularyTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class Us1099VocabularyTests
{
    [Theory]
    [InlineData("1099-NEC", true)]
    [InlineData("1099-MISC", true)]
    [InlineData("1099-nec", false)]
    [InlineData("1099-K", false)]
    [InlineData(null, false)]
    public void IsForm_AcceptsOnlyTheForms(string? value, bool expected) =>
        Assert.Equal(expected, Us1099Vocabulary.IsForm(value));

    [Theory]
    [InlineData("ein", true)]
    [InlineData("ssn", true)]
    [InlineData("EIN", false)]
    [InlineData("itin", false)]
    [InlineData(null, false)]
    public void IsTinType_AcceptsOnlyTheTypes(string? value, bool expected) =>
        Assert.Equal(expected, Us1099Vocabulary.IsTinType(value));

    [Fact]
    public void BoxesOf_ListsTheBoxesOfAForm()
    {
        Assert.Equal(["1", "4"], Us1099Vocabulary.BoxesOf("1099-NEC"));
        Assert.Equal(["1", "2", "3", "4", "6", "10"], Us1099Vocabulary.BoxesOf("1099-MISC"));
        Assert.Empty(Us1099Vocabulary.BoxesOf("1099-K"));
        Assert.Empty(Us1099Vocabulary.BoxesOf(null));
    }

    [Theory]
    [InlineData("1099-NEC", "1", true)]
    [InlineData("1099-NEC", "4", true)]
    [InlineData("1099-NEC", "2", false)]
    [InlineData("1099-MISC", "10", true)]
    [InlineData("1099-MISC", "5", false)]
    [InlineData("1099-K", "1", false)]
    [InlineData(null, "1", false)]
    [InlineData("1099-NEC", null, false)]
    public void IsBox_ChecksTheBoxAgainstTheForm(string? form, string? box, bool expected) =>
        Assert.Equal(expected, Us1099Vocabulary.IsBox(form, box));

    [Theory]
    [InlineData("1099-NEC", "1", "600")]
    [InlineData("1099-NEC", "4", "0.01")]
    [InlineData("1099-MISC", "2", "10")]
    [InlineData("1099-MISC", "6", "600")]
    public void ThresholdOf_GivesTheAmountFromWhichABoxIsReported(string form, string box, string expected) =>
        Assert.Equal(decimal.Parse(expected, CultureInfo.InvariantCulture), Us1099Vocabulary.ThresholdOf(form, box));

    [Theory]
    [InlineData("1099-K", "1")]
    [InlineData("1099-NEC", "9")]
    [InlineData(null, "1")]
    [InlineData("1099-NEC", null)]
    public void ThresholdOf_IsNullWhenTheBoxIsUnknown(string? form, string? box) =>
        Assert.Null(Us1099Vocabulary.ThresholdOf(form, box));

    [Theory]
    [InlineData("12-3456789", true)]
    [InlineData("123456789", true)]
    [InlineData("123-45-6789", true)]
    [InlineData("12345-6789", false)]
    [InlineData("12-345678", false)]
    [InlineData("12-3456789\n", false)]
    [InlineData("ab-3456789", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void IsTin_AcceptsAnEinOrAnSsn(string? value, bool expected) =>
        Assert.Equal(expected, Us1099Vocabulary.IsTin(value));

    [Theory]
    [InlineData("12-3456789", "6789")]
    [InlineData("123456789", "6789")]
    [InlineData("123-45-6789", "6789")]
    public void TinLast4_GivesTheLastFourDigits(string tin, string expected) =>
        Assert.Equal(expected, Us1099Vocabulary.TinLast4(tin));

    [Fact]
    public void TinLast4_RejectsAMalformedNumber() =>
        Assert.Throws<ArgumentException>(() => Us1099Vocabulary.TinLast4("1234"));

    [Fact]
    public void Constants_KeepTheDefaults()
    {
        Assert.Equal(("1099-NEC", "1099-MISC", "ein", "ssn", "USD"), (Us1099Vocabulary.FormNec, Us1099Vocabulary.FormMisc, Us1099Vocabulary.TinEin, Us1099Vocabulary.TinSsn, Us1099Vocabulary.Currency));
        Assert.Equal(["1099-NEC", "1099-MISC"], Us1099Vocabulary.Forms);
        Assert.Equal(["ein", "ssn"], Us1099Vocabulary.TinTypes);
    }
}
