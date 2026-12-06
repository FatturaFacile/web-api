// <copyright file="CatalogTextTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;

namespace FatturaFacile.UnitTests.Domain.Catalog;

public sealed class CatalogTextTests
{
    [Fact]
    public void Required_TrimsTheValue() =>
        Assert.Equal("abc", CatalogText.Required("  abc ", 10, "p"));

    [Fact]
    public void Required_AcceptsTheExactMaximumLength() =>
        Assert.Equal("abcde", CatalogText.Required(" abcde ", 5, "p"));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Required_BlankValue_ThrowsArgumentException(string? value)
    {
        var exception = Assert.Throws<ArgumentException>(() => CatalogText.Required(value, 10, "name"));

        Assert.Equal("name", exception.ParamName);
    }

    [Fact]
    public void Required_TooLong_ThrowsArgumentOutOfRange()
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => CatalogText.Required("abcdef", 5, "name"));

        Assert.Equal("name", exception.ParamName);
        Assert.Contains("5", exception.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void Optional_BlankValue_ReturnsNull(string? value) =>
        Assert.Null(CatalogText.Optional(value, 10, "p"));

    [Fact]
    public void Optional_TrimsTheValue() =>
        Assert.Equal("abc", CatalogText.Optional(" abc ", 10, "p"));

    [Fact]
    public void Optional_TooLong_ThrowsArgumentOutOfRange()
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => CatalogText.Optional("abcdef", 5, "notes"));

        Assert.Equal("notes", exception.ParamName);
    }
}
