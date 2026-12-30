// <copyright file="SupplierVocabularyTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.UnitTests.Domain.Procurement;

public sealed class SupplierVocabularyTests
{
    [Theory]
    [InlineData("qualified", true)]
    [InlineData("conditional", true)]
    [InlineData("preferred", true)]
    [InlineData("prospect", false)]
    [InlineData("blacklisted", false)]
    [InlineData(null, false)]
    public void CanOrder_IsTrueOnlyForQualifiedConditionalAndPreferred(string? status, bool expected) =>
        Assert.Equal(expected, SupplierQualificationStatuses.CanOrder(status));

    [Fact]
    public void QualificationStatuses_ListTheNineLaravelValues()
    {
        Assert.Equal(9, SupplierQualificationStatuses.All.Count);
        Assert.All(SupplierQualificationStatuses.All, status => Assert.True(SupplierQualificationStatuses.IsValid(status)));
        Assert.False(SupplierQualificationStatuses.IsValid("unknown"));
        Assert.False(SupplierQualificationStatuses.IsValid(null));
    }

    [Theory]
    [InlineData("suspended", true)]
    [InlineData("blocked", true)]
    [InlineData("active", false)]
    [InlineData(null, false)]
    public void StopsPurchasing_IsTrueForSuspendedAndBlocked(string? status, bool expected) =>
        Assert.Equal(expected, SupplierStatuses.StopsPurchasing(status));

    [Theory]
    [InlineData(100, "A")]
    [InlineData(90, "A")]
    [InlineData(89.99, "B")]
    [InlineData(75, "B")]
    [InlineData(74.99, "C")]
    [InlineData(60, "C")]
    [InlineData(59.99, "D")]
    [InlineData(0, "D")]
    public void FromScore_MapsTheBands(double score, string expected) =>
        Assert.Equal(expected, SupplierRatings.FromScore(Math.Round((decimal)score, 8, MidpointRounding.ToEven)));

    [Fact]
    public void Ratings_AreTheFourLetters()
    {
        Assert.Equal(["A", "B", "C", "D"], SupplierRatings.All);
        Assert.True(SupplierRatings.IsValid("C"));
        Assert.False(SupplierRatings.IsValid("c"));
        Assert.False(SupplierRatings.IsValid(null));
    }
}
