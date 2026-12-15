// <copyright file="SmartReconciliationRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Currencies.Rates;
using FatturaFacile.Application.Treasury.Collections;
using FatturaFacile.Application.Treasury.SmartReconciliation;

namespace FatturaFacile.UnitTests.Treasury;

/// <summary>The pure rules of the smart reconciliation and of the collections.</summary>
public sealed class SmartReconciliationRulesTests
{
    private static readonly SmartSettings Defaults = new();

    [Theory]
    [InlineData("100.00", "0", true, "100.00", AssessmentKinds.Exact, "0")]
    [InlineData("99.97", "0", true, "100.00", AssessmentKinds.Exact, "0")]
    [InlineData("90.00", "10.00", true, "100.00", AssessmentKinds.Exact, "10.00")]
    [InlineData("90.00", "0", true, "100.00", AssessmentKinds.FeeTolerance, "10.00")]
    [InlineData("90.00", "0", false, "100.00", AssessmentKinds.Partial, "0")]
    [InlineData("50.00", "0", true, "100.00", AssessmentKinds.Partial, "0")]
    public void Assess_ClassifiesASameCurrencyMovement(string amount, string fee, bool credit, string due, string kind, string expectedFee)
    {
        var movement = new StatementMovement(Money(amount), Money(fee), "EUR", credit);

        var found = AmountAssessor.Assess(movement, "EUR", Money(due), rate: null, Defaults);

        Assert.NotNull(found);
        Assert.Equal((kind, Money(expectedFee)), (found.Kind, found.FeeAmount));
    }

    [Fact]
    public void Assess_RefusesAnExcess_AClosedBalance_AndAPartialWhenForbidden()
    {
        var movement = new StatementMovement(200m, 0m, "EUR", IsCredit: true);
        var small = new StatementMovement(20m, 0m, "EUR", IsCredit: true);

        Assert.Null(AmountAssessor.Assess(movement, "EUR", 100m, null, Defaults));
        Assert.Null(AmountAssessor.Assess(movement, "EUR", 0m, null, Defaults));
        Assert.Null(AmountAssessor.Assess(small, "EUR", 100m, null, Defaults with { AllowPartial = false }));
    }

    [Fact]
    public void Assess_ConvertsAForeignDocument_WithinTheExchangeTolerance()
    {
        var credit = new StatementMovement(106m, 0m, "EUR", IsCredit: true);
        var debit = new StatementMovement(104m, 1m, "EUR", IsCredit: false);

        var gain = AmountAssessor.Assess(credit, "CHF", 100m, 0.95m, Defaults);
        var paid = AmountAssessor.Assess(debit, "CHF", 100m, 0.95m, Defaults);

        Assert.Equal((AssessmentKinds.Fx, 0.70m), (gain!.Kind, gain.FxDifference));
        Assert.Equal((1.20m, 0.95m), (paid!.FxDifference, paid.FeeAmount));
        Assert.Null(AmountAssessor.Assess(credit, "CHF", 100m, null, Defaults));
        Assert.Null(AmountAssessor.Assess(credit, "CHF", 80m, 0.95m, Defaults));
    }

    [Fact]
    public void MatchingText_ReadsNumbersIdentifiersAndNames()
    {
        Assert.Equal("INV2026001", MatchingText.Compact("inv-2026/001"));
        Assert.Equal(2, MatchingText.Tokens("pay, now!").Count);
        Assert.True(MatchingText.Mentions("cf RSSMRA80A01H501U ok", "rssmra80a01h501u"));
        Assert.False(MatchingText.Mentions("cfRSSMRA80A01H501U", "RSSMRA80A01H501U"));
        Assert.False(MatchingText.Mentions("short 123", "123"));
        Assert.True(MatchingText.NameMatches("Rossi S.r.l.", "ROSSI SPA", 0.85m));
        Assert.True(MatchingText.NameMatches("Giovanni Bianchi", "Giovani Bianchi", 0.85m));
        Assert.False(MatchingText.NameMatches("Verdi", "Neri", 0.85m));
        Assert.False(MatchingText.NameMatches(null, "Neri", 0.85m));
        Assert.True(MatchingText.OneTypo("INV001", ["INV", "002"]));
        Assert.False(MatchingText.OneTypo("INV001", ["INV001"]));
        Assert.False(MatchingText.OneTypo("A1", ["A2"]));
    }

    [Theory]
    [InlineData(0, "current", 0)]
    [InlineData(9, "1_30", 0)]
    [InlineData(10, "1_30", 1)]
    [InlineData(30, "1_30", 2)]
    [InlineData(60, "31_60", 3)]
    [InlineData(90, "61_90", 3)]
    [InlineData(91, "over_90", 3)]
    public void CollectionRules_BucketsAndLevelsByTheDaysOverdue(int days, string bucket, int level)
    {
        var today = new DateOnly(2026, 6, 30);

        Assert.Equal(bucket, CollectionRules.BucketOf(today.AddDays(-days), today));
        Assert.Equal(level, CollectionRules.DunningLevelOf(days));
    }

    [Fact]
    public void RateFormat_WritesSixDecimals_AndMatchRulesRankByStrength()
    {
        Assert.Equal("1.234568", RateFormat.Text(1.2345675m));
        Assert.True(MatchRules.Rank(MatchRules.StructuredReference) < MatchRules.Rank(MatchRules.AmountCounterparty));
        Assert.True(MatchRules.Rank(MatchRules.AmountCounterparty) < MatchRules.Rank(MatchRules.FuzzyInvoice));
    }

    private static decimal Money(string value) => decimal.Parse(value, System.Globalization.CultureInfo.InvariantCulture);
}
