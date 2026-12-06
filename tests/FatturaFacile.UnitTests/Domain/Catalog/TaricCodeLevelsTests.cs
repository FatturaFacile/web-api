// <copyright file="TaricCodeLevelsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;

namespace FatturaFacile.UnitTests.Domain.Catalog;

public sealed class TaricCodeLevelsTests
{
    [Fact]
    public void All_ListsEveryLevel() =>
        Assert.Equal(["HS6", "CN8", "TARIC10"], TaricCodeLevels.All);

    [Theory]
    [InlineData("HS6", true)]
    [InlineData("CN8", true)]
    [InlineData("TARIC10", true)]
    [InlineData("hs6", false)]
    [InlineData(null, false)]
    public void IsValid_ChecksTheSupportedLevels(string? level, bool expected) =>
        Assert.Equal(expected, TaricCodeLevels.IsValid(level));

    [Theory]
    [InlineData("123456", true)]
    [InlineData("12345678", true)]
    [InlineData("1234567890", true)]
    [InlineData("12345", false)]
    [InlineData("1234567", false)]
    [InlineData("123456789", false)]
    [InlineData("12345678901", false)]
    [InlineData("12345a", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void IsValidCode_ChecksTheDigits(string? code, bool expected) =>
        Assert.Equal(expected, TaricCodeLevels.IsValidCode(code));

    [Theory]
    [InlineData("12", true)]
    [InlineData("1", false)]
    [InlineData("123", false)]
    [InlineData("1a", false)]
    [InlineData(null, false)]
    public void IsValidChapter_ChecksTwoDigits(string? chapter, bool expected) =>
        Assert.Equal(expected, TaricCodeLevels.IsValidChapter(chapter));

    [Theory]
    [InlineData("123456", "HS6")]
    [InlineData("12345678", "CN8")]
    [InlineData("1234567890", "TARIC10")]
    public void ForCode_ReturnsTheLevelOfTheCode(string code, string expected) =>
        Assert.Equal(expected, TaricCodeLevels.ForCode(code));

    [Fact]
    public void ForCode_MalformedCode_Throws() =>
        Assert.Throws<ArgumentException>(() => TaricCodeLevels.ForCode("1234"));

    [Fact]
    public void ForCode_NullCode_Throws() =>
        Assert.Throws<ArgumentNullException>(() => TaricCodeLevels.ForCode(null!));
}
