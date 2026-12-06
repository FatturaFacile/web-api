// <copyright file="FiscalDocumentTypesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.Domain.Sales;

public sealed class FiscalDocumentTypesTests
{
    [Fact]
    public void All_ListsEveryKnownType()
    {
        Assert.Equal(20, FiscalDocumentTypes.All.Count);
        Assert.Contains("TD28", FiscalDocumentTypes.All);
    }

    [Theory]
    [InlineData("TD01", true)]
    [InlineData("TD29", true)]
    [InlineData("TD99", false)]
    [InlineData(null, false)]
    public void IsKnown_ChecksTheVocabulary(string? code, bool expected) =>
        Assert.Equal(expected, FiscalDocumentTypes.IsKnown(code));

    [Fact]
    public void Describe_ReturnsTheDescriptionOrFails()
    {
        Assert.Equal("Fattura", FiscalDocumentTypes.Describe("TD01"));
        Assert.Throws<ArgumentOutOfRangeException>(() => FiscalDocumentTypes.Describe("TD99"));
        Assert.Throws<ArgumentNullException>(() => FiscalDocumentTypes.Describe(null!));
    }

    [Theory]
    [InlineData("TD16", true)]
    [InlineData("TD28", true)]
    [InlineData("TD21", false)]
    [InlineData("TD01", false)]
    public void SwapsParties_ListsTheReverseChargeTypes(string code, bool expected) =>
        Assert.Equal(expected, FiscalDocumentTypes.SwapsParties(code));

    [Theory]
    [InlineData("TD16", true)]
    [InlineData("TD21", true)]
    [InlineData("TD27", true)]
    [InlineData("TD01", false)]
    [InlineData("TD04", false)]
    public void IsSelfInvoice_CoversSwappedAndSamePartyTypes(string code, bool expected) =>
        Assert.Equal(expected, FiscalDocumentTypes.IsSelfInvoice(code));

    [Theory]
    [InlineData("TD17", true)]
    [InlineData("TD21", true)]
    [InlineData("TD27", false)]
    [InlineData("TD01", false)]
    public void CanStartFromPassiveInvoice_AcceptsSwappedTypesAndTd21(string code, bool expected) =>
        Assert.Equal(expected, FiscalDocumentTypes.CanStartFromPassiveInvoice(code));

    [Theory]
    [InlineData("TD18", "self_invoice")]
    [InlineData("TD01", "invoice")]
    public void SeriesOf_SelectsTheNumberSeries(string code, string expected) =>
        Assert.Equal(expected, FiscalDocumentTypes.SeriesOf(code));
}
