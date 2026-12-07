// <copyright file="ConsolidationVocabularyTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class ConsolidationVocabularyTests
{
    [Fact]
    public void Vocabularies_ListTheirWords()
    {
        Assert.Equal(["keep_difference", "post_to_difference_account"], ConsolidationVocabulary.EliminationDifferencePolicies);
        Assert.Equal(["none", "straight_line", "impairment_only"], ConsolidationVocabulary.GoodwillMethods);
        Assert.Equal(["pro_rata", "full_year"], ConsolidationVocabulary.FairValueFirstYearRules);
        Assert.Equal(["consolidation_reserve", "immediate_income"], ConsolidationVocabulary.NegativeGoodwillTreatments);
        Assert.Equal(["historical", "closing"], ConsolidationVocabulary.GoodwillTranslations);
        Assert.Equal(["full", "proportional", "equity"], ConsolidationVocabulary.ConsolidationMethods);
        Assert.Equal(["own_year", "interim_twelve_months"], ConsolidationVocabulary.ConsolidationBases);
        Assert.Equal(["receivable_payable", "revenue_cost", "investment_equity"], ConsolidationVocabulary.MappingTypes);
        Assert.Equal(["asset", "liability"], ConsolidationVocabulary.AdjustmentAccountTypes);
    }

    [Fact]
    public void SyntheticDefaults_CoverEveryRole()
    {
        Assert.Equal(8, ConsolidationVocabulary.SyntheticDefaults.Count);
        Assert.Equal("CONS-GW", ConsolidationVocabulary.SyntheticDefaults[ConsolidationVocabulary.RoleGoodwill]);
        Assert.All(ConsolidationVocabulary.SyntheticDefaults.Values, code => Assert.InRange(code.Length, 1, ConsolidationVocabulary.ValueMaxLength));
    }

    [Fact]
    public void Has_RecognisesAWordOfTheVocabulary()
    {
        Assert.True(ConsolidationVocabulary.Has(ConsolidationVocabulary.GoodwillMethods, "none"));
        Assert.False(ConsolidationVocabulary.Has(ConsolidationVocabulary.GoodwillMethods, "NONE"));
        Assert.False(ConsolidationVocabulary.Has(ConsolidationVocabulary.GoodwillMethods, null));
    }

    [Fact]
    public void Has_RejectsANullVocabulary() =>
        Assert.Throws<ArgumentNullException>(() => ConsolidationVocabulary.Has(null!, "x"));

    [Fact]
    public void Require_ReturnsAnAllowedWordAndRejectsOthers()
    {
        Assert.Equal("full", ConsolidationVocabulary.Require(ConsolidationVocabulary.ConsolidationMethods, "full", "method"));
        Assert.Throws<ArgumentOutOfRangeException>(() => ConsolidationVocabulary.Require(ConsolidationVocabulary.ConsolidationMethods, "other", "method"));
        Assert.Throws<ArgumentOutOfRangeException>(() => ConsolidationVocabulary.Require(ConsolidationVocabulary.ConsolidationMethods, null, "method"));
    }

    [Fact]
    public void RunStatuses_AreCompletedAndLocked() =>
        Assert.Equal(["completed", "locked"], ConsolidationVocabulary.RunStatuses);

    [Fact]
    public void AdjustmentTypes_CoverTheElevenTypesOfLaravel()
    {
        Assert.Equal(11, ConsolidationVocabulary.AdjustmentTypes.Count);
        Assert.Contains(ConsolidationVocabulary.AdjustmentIntercompanyBalance, ConsolidationVocabulary.AdjustmentTypes);
        Assert.Contains(ConsolidationVocabulary.AdjustmentIntercompanyRevenueCost, ConsolidationVocabulary.AdjustmentTypes);
        Assert.Contains(ConsolidationVocabulary.AdjustmentInvestmentEquity, ConsolidationVocabulary.AdjustmentTypes);
        Assert.Contains(ConsolidationVocabulary.AdjustmentEquityMethod, ConsolidationVocabulary.AdjustmentTypes);
        Assert.Contains(ConsolidationVocabulary.AdjustmentTranslationDifference, ConsolidationVocabulary.AdjustmentTypes);
        Assert.Contains(ConsolidationVocabulary.AdjustmentGoodwill, ConsolidationVocabulary.AdjustmentTypes);
        Assert.Contains(ConsolidationVocabulary.AdjustmentGoodwillAmortisation, ConsolidationVocabulary.AdjustmentTypes);
        Assert.Contains(ConsolidationVocabulary.AdjustmentUnrealisedProfit, ConsolidationVocabulary.AdjustmentTypes);
        Assert.Contains(ConsolidationVocabulary.AdjustmentDividend, ConsolidationVocabulary.AdjustmentTypes);
        Assert.Contains(ConsolidationVocabulary.AdjustmentFairValueRelease, ConsolidationVocabulary.AdjustmentTypes);
        Assert.Contains(ConsolidationVocabulary.AdjustmentProvisionRelease, ConsolidationVocabulary.AdjustmentTypes);
        Assert.All(ConsolidationVocabulary.AdjustmentTypes, type => Assert.InRange(type.Length, 1, ConsolidationVocabulary.ValueMaxLength));
    }

    [Fact]
    public void AssetTypes_AreInventoryAndFixedAsset() =>
        Assert.Equal(["inventory", "fixed_asset"], ConsolidationVocabulary.AssetTypes);

    [Fact]
    public void RateBases_HaveTheirWords()
    {
        Assert.Equal("none", ConsolidationVocabulary.RateNone);
        Assert.Equal("closing", ConsolidationVocabulary.RateClosing);
        Assert.Equal("average", ConsolidationVocabulary.RateAverage);
    }
}
