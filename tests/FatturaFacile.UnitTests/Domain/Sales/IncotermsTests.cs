// <copyright file="IncotermsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.Domain.Sales;

public sealed class IncotermsTests
{
    [Theory]
    [InlineData("EXW", true)]
    [InlineData("DAP", true)]
    [InlineData("CIF", true)]
    [InlineData("exw", false)]
    [InlineData("XYZ", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void IsValid_AcceptsTheIncoterms2020Codes(string? code, bool expected) =>
        Assert.Equal(expected, Incoterms.IsValid(code));

    [Fact]
    public void All_ListsElevenCodes() => Assert.Equal(11, Incoterms.All.Count);
}
