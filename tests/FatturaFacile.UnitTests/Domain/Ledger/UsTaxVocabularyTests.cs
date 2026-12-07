// <copyright file="UsTaxVocabularyTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class UsTaxVocabularyTests
{
    [Theory]
    [InlineData("state", true)]
    [InlineData("county", true)]
    [InlineData("city", true)]
    [InlineData("special", true)]
    [InlineData("State", false)]
    [InlineData("other", false)]
    [InlineData(null, false)]
    public void IsLevel_AcceptsOnlyTheLevels(string? value, bool expected) =>
        Assert.Equal(expected, UsTaxVocabulary.IsLevel(value));

    [Theory]
    [InlineData("physical", true)]
    [InlineData("economic", true)]
    [InlineData("affiliate", true)]
    [InlineData("marketplace", true)]
    [InlineData("Physical", false)]
    [InlineData(null, false)]
    public void IsNexusType_AcceptsOnlyTheTypes(string? value, bool expected) =>
        Assert.Equal(expected, UsTaxVocabulary.IsNexusType(value));

    [Theory]
    [InlineData("resale", true)]
    [InlineData("government", true)]
    [InlineData("nonprofit", true)]
    [InlineData("agricultural", true)]
    [InlineData("manufacturing", true)]
    [InlineData("other", true)]
    [InlineData("gift", false)]
    [InlineData(null, false)]
    public void IsReason_AcceptsOnlyTheReasons(string? value, bool expected) =>
        Assert.Equal(expected, UsTaxVocabulary.IsReason(value));

    [Theory]
    [InlineData("state", null)]
    [InlineData("county", "county")]
    [InlineData("city", "city")]
    [InlineData("special", "zip_prefix")]
    public void RequiredLocator_NamesTheFieldOfTheLevel(string level, string? expected) =>
        Assert.Equal(expected, UsTaxVocabulary.RequiredLocator(level));

    [Fact]
    public void NormalizeState_UpperCasesTwoLetters() =>
        Assert.Equal("CA", UsTaxVocabulary.NormalizeState("ca"));

    [Theory]
    [InlineData(null)]
    [InlineData("C")]
    [InlineData("CAL")]
    [InlineData("C1")]
    public void NormalizeState_RejectsAnythingElse(string? value) =>
        Assert.Throws<ArgumentException>(() => UsTaxVocabulary.NormalizeState(value));
}
