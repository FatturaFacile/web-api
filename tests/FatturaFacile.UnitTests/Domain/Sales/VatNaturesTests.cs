// <copyright file="VatNaturesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.Domain.Sales;

public sealed class VatNaturesTests
{
    [Fact]
    public void All_ListsTheFatturaPaNatures()
    {
        Assert.Equal(24, VatNatures.All.Count);
        Assert.Contains("N6.9", VatNatures.All);
    }

    [Fact]
    public void Issuable_ExcludesTheRetiredGenericNatures()
    {
        Assert.Equal(21, VatNatures.Issuable.Count);
        Assert.DoesNotContain("N2", VatNatures.Issuable);
        Assert.DoesNotContain("N3", VatNatures.Issuable);
        Assert.DoesNotContain("N6", VatNatures.Issuable);
    }

    [Theory]
    [InlineData("N1", true)]
    [InlineData("N6.1", true)]
    [InlineData("N2", false)]
    [InlineData("X", false)]
    [InlineData(null, false)]
    public void IsIssuable_ChecksTheIssuableList(string? code, bool expected) =>
        Assert.Equal(expected, VatNatures.IsIssuable(code));
}
