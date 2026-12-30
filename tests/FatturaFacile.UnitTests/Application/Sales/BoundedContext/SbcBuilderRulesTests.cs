// <copyright file="SbcBuilderRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Sales.BoundedContext;
using FatturaFacile.Application.Sales.BoundedContext.Commissions;
using FatturaFacile.Application.Sales.BoundedContext.DdtInvoices;
using FatturaFacile.Application.Sales.BoundedContext.GdoRebates;
using FatturaFacile.Application.Sales.BoundedContext.MarketingCampaigns;
using FatturaFacile.Application.Sales.BoundedContext.Opportunities;
using FatturaFacile.Application.Sales.BoundedContext.ReverseReturns;
using FatturaFacile.Application.Sales.BoundedContext.Subscriptions;
using FatturaFacile.Application.Sales.BoundedContext.Surveys;
using FatturaFacile.Application.Sales.BoundedContext.WelfareConventions;
using FatturaFacile.Domain.Sales.BoundedContext;

namespace FatturaFacile.UnitTests.Application.Sales.BoundedContext;

public sealed class SbcBuilderRulesTests
{
    [Fact]
    public void Commission_AccruesEachTierOnItsSlice()
    {
        var tiers = Tiers(/*lang=json,strict*/ "[{\"up_to\":50000,\"rate_pct\":5},{\"up_to\":150000,\"rate_pct\":7},{\"up_to\":null,\"rate_pct\":9}]");

        Assert.Equal(2500m, CalculateCommissionBuilder.GrossCommission(50_000m, tiers));
        Assert.Equal(2500m + 700m, CalculateCommissionBuilder.GrossCommission(60_000m, tiers));
        Assert.Equal(2500m + 7000m + 900m, CalculateCommissionBuilder.GrossCommission(160_000m, tiers));
        Assert.Equal(0m, CalculateCommissionBuilder.GrossCommission(0m, tiers));
        Assert.Equal(0m, CalculateCommissionBuilder.GrossCommission(100m, []));
        Assert.Throws<ArgumentNullException>(() => CalculateCommissionBuilder.GrossCommission(1m, null!));
    }

    [Fact]
    public void GdoRebate_ResolvesTheHighestReachedTier()
    {
        var tiers = Tiers(/*lang=json,strict*/ "[{\"min_volume\":100000,\"rate_pct\":2.5},{\"min_volume\":250000,\"rate_pct\":4},{\"min_volume\":500000,\"rate_pct\":6}]");

        Assert.Equal(0m, StoreGdoRebateAgreementBuilder.ResolveRate(99_999m, tiers));
        Assert.Equal(2.5m, StoreGdoRebateAgreementBuilder.ResolveRate(100_000m, tiers));
        Assert.Equal(4m, StoreGdoRebateAgreementBuilder.ResolveRate(300_000m, tiers));
        Assert.Equal(6m, StoreGdoRebateAgreementBuilder.ResolveRate(900_000m, tiers));
        Assert.Throws<ArgumentNullException>(() => StoreGdoRebateAgreementBuilder.ResolveRate(1m, null!));
    }

    [Theory]
    [InlineData("closed_won", 100)]
    [InlineData("negotiation", 75)]
    [InlineData("proposal", 50)]
    [InlineData("qualification", 25)]
    [InlineData("closed_lost", 0)]
    [InlineData("anything", 15)]
    public void Opportunity_DefaultsTheProbabilityFromTheStage(string stage, int expected) =>
        Assert.Equal(expected, StoreOpportunityForecastBuilder.DefaultProbability(stage));

    [Theory]
    [InlineData("closed_won", 100, ForecastCategories.ClosedWon)]
    [InlineData("closed_lost", 0, ForecastCategories.Omitted)]
    [InlineData("negotiation", 70, ForecastCategories.Commit)]
    [InlineData("proposal", 45, ForecastCategories.BestCase)]
    [InlineData("qualification", 10, ForecastCategories.Pipeline)]
    public void Opportunity_CategorizesTheForecast(string stage, int probability, string expected) =>
        Assert.Equal(expected, StoreOpportunityForecastBuilder.CategoryOf(stage, probability));

    [Theory]
    [InlineData("deferred_summary_invoice", "TD24", "FD-TD24-")]
    [InlineData("credit_note", "TD04", "NC-TD04-")]
    [InlineData("debit_note", "TD05", "ND-TD05-")]
    [InlineData("immediate_invoice", "TD01", "FT-")]
    [InlineData("lieferschein_ch", null, "LS-CH-")]
    [InlineData("ddt_it", null, "DDT-")]
    public void DdtInvoice_DerivesTheSdiTypeAndThePrefix(string kind, string? sdiType, string prefix)
    {
        Assert.Equal(sdiType, IssueDdtInvoiceBuilder.SdiTypeOf(kind));
        Assert.Equal(prefix, IssueDdtInvoiceBuilder.PrefixOf(kind));
    }

    [Theory]
    [InlineData(4.2, RfmSegmentCodes.Champions)]
    [InlineData(3.2, RfmSegmentCodes.Loyal)]
    [InlineData(2.2, RfmSegmentCodes.AtRisk)]
    [InlineData(1.0, RfmSegmentCodes.Hibernating)]
    public void Campaign_SegmentsTheAudienceFromTheRfmAverage(double average, string expected) =>
        Assert.Equal(expected, ExecuteMarketingCampaignBuilder.SegmentOf(Math.Round((decimal)average, 8, MidpointRounding.ToEven)));

    [Theory]
    [InlineData(10, NpsRespondentCategories.Promoter)]
    [InlineData(9, NpsRespondentCategories.Promoter)]
    [InlineData(8, NpsRespondentCategories.Passive)]
    [InlineData(7, NpsRespondentCategories.Passive)]
    [InlineData(6, NpsRespondentCategories.Detractor)]
    [InlineData(0, NpsRespondentCategories.Detractor)]
    public void Survey_ClassifiesTheRespondent(int nps, string expected) =>
        Assert.Equal(expected, RecordPostDeliverySurveyBuilder.Classify(nps));

    [Theory]
    [InlineData(BStockConditionGrades.GradeALikeNew, "restock_a")]
    [InlineData(BStockConditionGrades.GradeBRefurbished, "b_stock_outlet")]
    [InlineData(BStockConditionGrades.GradeCSalvage, "supplier_claim")]
    [InlineData(BStockConditionGrades.ScrapWriteoff, "scrap")]
    public void ReverseReturn_DerivesTheDispositionFromTheGrade(string grade, string expected) =>
        Assert.Equal(expected, ProcessReverseReturnBuilder.DispositionOf(grade));

    [Theory]
    [InlineData(WelfareFiscalRegimes.ItArt51Tuir, 1000)]
    [InlineData(WelfareFiscalRegimes.ChRekaRailLunch, 600)]
    [InlineData(WelfareFiscalRegimes.B2bCralDiscount, 2500)]
    public void Welfare_DerivesTheAnnualLimitFromTheRegime(string regime, int expected) =>
        Assert.Equal(expected, ProcessWelfareSplitBillingBuilder.AnnualLimitOf(regime));

    [Theory]
    [InlineData("annual", 1200, 100)]
    [InlineData("quarterly", 300, 100)]
    [InlineData("monthly", 120, 120)]
    public void Subscription_NormalizesTheRecurringRevenueToAMonth(string cycle, int amount, int expected) =>
        Assert.Equal(expected, CreateSubscriptionBuilder.MonthlyRevenue(amount, cycle));

    [Fact]
    public void Codes_AreStable_ForTheSameIdentifier()
    {
        var id = Guid.NewGuid();

        Assert.Equal(SbcCodes.From("X-", id, 6), SbcCodes.From("X-", id, 6));
        Assert.Equal(8, SbcCodes.From("X-", id, 6).Length);
        Assert.StartsWith("Q-", SbcCodes.Next("Q-", 8), StringComparison.Ordinal);
        Assert.Equal(10, SbcCodes.Next("Q-", 8).Length);
        Assert.Equal(8, SbcCodes.QrSeed().Length);
        Assert.Throws<ArgumentOutOfRangeException>(() => SbcCodes.Next("Q-", 40));
        Assert.Throws<ArgumentNullException>(() => SbcCodes.Next(null!, 4));
        Assert.Throws<ArgumentNullException>(() => SbcCodes.From(null!, id, 4));
    }

    private static IEnumerable<JsonElement> Tiers(string json) => SbcJson.Items(JsonSerializer.Deserialize<JsonElement>(json));
}
