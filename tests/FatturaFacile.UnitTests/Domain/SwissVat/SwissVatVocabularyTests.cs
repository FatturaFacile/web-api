// <copyright file="SwissVatVocabularyTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.SwissVat;

namespace FatturaFacile.UnitTests.Domain.SwissVat;

public sealed class SwissVatVocabularyTests
{
    [Fact]
    public void Lists_HoldTheLaravelValues()
    {
        Assert.Equal(["effective", "saldosteuersatz"], SwissVatVocabulary.AccountingMethods);
        Assert.Equal(["agreed", "received"], SwissVatVocabulary.ConsiderationBases);
        Assert.Equal(["quarterly", "semiannual", "monthly"], SwissVatVocabulary.ReportingFrequencies);
        Assert.Equal(["chf_005", "standard_001"], SwissVatVocabulary.RoundingModes);
        Assert.Equal(6, SwissVatVocabulary.RateTypes.Count);
        Assert.Equal(["none", "exempt_with_deduction", "exempt_without_deduction", "out_of_scope"], SwissVatVocabulary.ExemptionTypes);
        Assert.Equal(["autoconsumo", "degrassazione", "mixed_use_reduction", "subsidy_reduction"], SwissVatVocabulary.AdjustmentTypes);
        Assert.Equal(["movable", "real_estate", "service", "general"], SwissVatVocabulary.AssetCategories);
    }

    [Theory]
    [InlineData("effective", true)]
    [InlineData("Effective", false)]
    [InlineData(null, false)]
    [InlineData("other", false)]
    public void IsAccountingMethod_MatchesExactly(string? value, bool expected) =>
        Assert.Equal(expected, SwissVatVocabulary.IsAccountingMethod(value));

    [Fact]
    public void EveryPredicate_AcceptsItsValuesAndRefusesOthers()
    {
        Assert.True(SwissVatVocabulary.IsConsiderationBasis("received"));
        Assert.True(SwissVatVocabulary.IsReportingFrequency("monthly"));
        Assert.True(SwissVatVocabulary.IsRoundingMode("chf_005"));
        Assert.True(SwissVatVocabulary.IsRateType("bezugsteuer"));
        Assert.True(SwissVatVocabulary.IsExemptionType("out_of_scope"));
        Assert.True(SwissVatVocabulary.IsAdjustmentType("subsidy_reduction"));
        Assert.True(SwissVatVocabulary.IsAssetCategory("real_estate"));
        Assert.False(SwissVatVocabulary.IsConsiderationBasis("x"));
        Assert.False(SwissVatVocabulary.IsReportingFrequency("x"));
        Assert.False(SwissVatVocabulary.IsRoundingMode("x"));
        Assert.False(SwissVatVocabulary.IsRateType("x"));
        Assert.False(SwissVatVocabulary.IsExemptionType("x"));
        Assert.False(SwissVatVocabulary.IsAdjustmentType("x"));
        Assert.False(SwissVatVocabulary.IsAssetCategory("x"));
    }

    [Theory]
    [InlineData("autoconsumo", "415", "Art. 31 MWSTG")]
    [InlineData("degrassazione", "410", "Art. 32 MWSTG")]
    [InlineData("mixed_use_reduction", "415", "Art. 30 MWSTG")]
    [InlineData("subsidy_reduction", "420", "Art. 33 MWSTG")]
    public void AdjustmentTypes_MapToTheirBoxAndLegalBasis(string type, string box, string basis)
    {
        Assert.Equal(box, SwissVatVocabulary.AfcBoxOf(type));
        Assert.Equal(basis, SwissVatVocabulary.LegalBasisOf(type));
    }
}
