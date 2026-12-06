// <copyright file="SdiPaymentTermsCodesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;

namespace FatturaFacile.UnitTests.Domain.Catalog;

public sealed class SdiPaymentTermsCodesTests
{
    [Fact]
    public void All_ListsEveryCode() =>
        Assert.Equal(["TP01", "TP02", "TP03"], SdiPaymentTermsCodes.All);

    [Theory]
    [InlineData("TP01", true)]
    [InlineData("TP02", true)]
    [InlineData("TP03", true)]
    [InlineData("TP04", false)]
    [InlineData("tp01", false)]
    [InlineData(null, false)]
    public void IsValid_ChecksTheSupportedCodes(string? code, bool expected) =>
        Assert.Equal(expected, SdiPaymentTermsCodes.IsValid(code));
}
