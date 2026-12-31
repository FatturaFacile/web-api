// <copyright file="StatutoryRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.StatutoryFinancials;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.StatutoryFinancials;

namespace FatturaFacile.UnitTests.Application.StatutoryFinancials;

public sealed class StatutoryRulesTests
{
    [Theory]
    [InlineData("100000", "100000", "2", "IT_OIC_Micro", "eligibility.micro")]
    [InlineData("1000000", "2000000", "20", "IT_OIC_Abbreviato", "eligibility.abbreviated")]
    [InlineData("9000000", "20000000", "80", "IT_OIC_Ordinario", "eligibility.ordinary")]
    public void Italy_RecommendsTheSchemeOfTheSize(string assets, string revenue, string employees, string expected, string message)
    {
        var check = StatutoryStandards.For(StatutoryVocabulary.ItMicro).EvaluateEligibility(new EntityMetricsDto(assets, revenue, employees), StatutoryVocabulary.ItMicro);

        Assert.Equal(expected, check.RecommendedStandard);
        Assert.Equal(message, check.MessageKey);
        var micro = string.Equals(expected, StatutoryVocabulary.ItMicro, StringComparison.Ordinal);
        Assert.Equal(micro, check.Warnings.Count == 0);
        Assert.Equal(micro, check.ChosenAllowed);
    }

    [Fact]
    public void Switzerland_RequiresTheCashFlowForLargeCompaniesAndFer()
    {
        var strategy = StatutoryStandards.For(StatutoryVocabulary.ChCo);
        var small = new EntityMetricsDto("1", "1", "1");
        var large = new EntityMetricsDto("30000000", "50000000", "10");

        Assert.False(strategy.CashFlowRequired(StatutoryVocabulary.ChCo, small));
        Assert.True(strategy.CashFlowRequired(StatutoryVocabulary.ChCo, large));
        Assert.True(strategy.CashFlowRequired(StatutoryVocabulary.ChFer, small));
        Assert.Equal(["total_assets", "revenue"], strategy.EvaluateEligibility(large, StatutoryVocabulary.ChCo).Exceeded);
        Assert.Contains("ch.notes.fer_framework", strategy.NoteStructure(StatutoryVocabulary.ChFer).Sections);
        Assert.Equal("ch.is.cs.profit", strategy.RoundingCodes(StatutoryVocabulary.CostOfSales).IsProfit);
    }

    [Fact]
    public void Standards_RejectAnUnknownValue() =>
        Assert.Equal("unsupported_standard", Assert.Throws<BusinessRuleViolationException>(() => StatutoryStandards.For("US_GAAP")).Code);

    [Fact]
    public void ProfitAllocation_CapsTheLegalReserve()
    {
        var proposal = ProfitAllocationCalculator.Calculate("a", 1000m, 100m, 1000m, 180m, new AllocationInputs { Dividends = 5000m });

        Assert.Equal("20.0000", proposal.LegalReserveAllocation);
        Assert.Equal("-3920.0000", proposal.CarriedForwardOut);
        Assert.Equal(["allocation_exceeds_distributable"], proposal.Warnings);
        Assert.False(proposal.LegalReserveCapReached);
    }

    [Fact]
    public void ProfitAllocation_OfALossKeepsTheReserve()
    {
        var proposal = ProfitAllocationCalculator.Calculate("a", -500m, 0m, 1000m, 500m, new AllocationInputs());

        Assert.Equal("0.0000", proposal.LegalReserveAllocation);
        Assert.True(proposal.LegalReserveCapReached);
        Assert.Empty(proposal.Warnings);
    }

    [Fact]
    public void HiddenReserves_AreShownInTheFairView()
    {
        var config = new HiddenReservesConfig
        {
            Enabled = true,
            TaxRatePercent = 20m,
            ReservesReleased = 100m,
            Items = [new HiddenReserveItem { Label = "Stock", BookValue = 100m, FerValue = 300m }],
        };

        var result = HiddenReservesCalculator.Evaluate(StatutoryVocabulary.ChFer, config, 1000m, 500m);

        Assert.Equal("1160.0000", result["fer_view"]!["equity"]!.GetValue<string>());
        Assert.Equal("420.0000", result["fer_view"]!["profit"]!.GetValue<string>());
        Assert.True(result["anhang_disclosure_required"]!.GetValue<bool>());
        Assert.Single(result["warnings"]!.AsArray());
        Assert.False(HiddenReservesCalculator.Evaluate(StatutoryVocabulary.ChCo, new HiddenReservesConfig(), 0m, 0m)["enabled"]!.GetValue<bool>());
    }

    [Fact]
    public void CogsAllocation_MovesTheSharesToTheCostOfGoods()
    {
        var nature = new Dictionary<string, decimal>(StringComparer.Ordinal)
        {
            ["ch.is.tc.material"] = 100m,
            ["ch.is.tc.personnel"] = 200m,
            ["ch.is.tc.depr"] = 40m,
        };
        var shares = new Dictionary<string, decimal>(StringComparer.Ordinal) { ["personnel"] = 50m, ["depr"] = 150m };

        var result = CogsAllocation.Convert(nature, shares);

        Assert.Equal(240m, result["ch.is.cs.cogs"]);
        Assert.Equal(100m, result["ch.is.cs.admin_sales"]);
    }

    [Fact]
    public void Classifier_MovesAnOverdrawnBankToTheLiabilities()
    {
        var result = AccountClassifier.Classify(
            StatutoryVocabulary.ItOrdinary,
            [new StatutoryAccountBalance(Guid.NewGuid(), "2200", "Bank", "asset", "bank", "cash", null, 0m, 50m)]);

        Assert.Equal(50m, result.BalanceLeaves.Values.Single());
        Assert.Equal("opposite", result.Bifront.Single().Side);
        Assert.Empty(result.Unmapped);
    }

    [Fact]
    public void Classifier_ReportsAnAccountWithoutARule()
    {
        var result = AccountClassifier.Classify(
            StatutoryVocabulary.ChCo,
            [new StatutoryAccountBalance(Guid.NewGuid(), "X1", "Odd", "expense", null, null, null, 10m, 0m)]);

        Assert.Equal("X1", result.Unmapped.Single().AccountCode);
        Assert.Equal(10m, result.IncomeLeaves["ch.is.tc.other_opex"]);
    }

    [Theory]
    [InlineData("IT_OIC_Ordinario")]
    [InlineData("IT_OIC_Micro")]
    [InlineData("CH_CO_Art959")]
    public void Quadrature_KeepsTheRoundedStatementsInBalance(string standard)
    {
        var strategy = StatutoryStandards.For(standard);
        var family = strategy.Jurisdiction;
        var scheme = StatutoryStandards.Scheme(standard);
        var balance = new LineCatalog(StatutoryReferenceData.Definitions(family, "balance_sheet").Values, scheme);
        var income = new LineCatalog(StatutoryReferenceData.Definitions(family, "income_statement", "total_cost").Values, scheme);
        var codes = strategy.RoundingCodes("total_cost");
        var asset = balance.Leaves.First(l => string.Equals(l.Side, "asset", StringComparison.Ordinal)).Code;
        var revenue = income.Leaves.First(l => string.Equals(l.Side, "revenue", StringComparison.Ordinal)).Code;

        var result = RoundingQuadrature.Apply(
            balance,
            income,
            new Dictionary<string, decimal>(StringComparer.Ordinal) { [asset] = 100.4m },
            new Dictionary<string, decimal>(StringComparer.Ordinal) { [revenue] = 100.4m },
            codes,
            0);

        Assert.Equal(result.BalanceSheetTotals.Of(codes.BsAssets), result.BalanceSheetTotals.Of(codes.BsLiabilities));
        Assert.Equal(100m, result.IncomeStatementTotals.Of(codes.IsProfit));
    }

    [Fact]
    public void ReferenceData_IsConsistent()
    {
        var codes = StatutoryReferenceData.Lines.Select(l => l.Code).ToHashSet(StringComparer.Ordinal);

        Assert.All(StatutoryReferenceData.Lines, l => Assert.True(l.ParentCode is null || codes.Contains(l.ParentCode), l.Code));
        Assert.All(StatutoryReferenceData.Mappings, m => Assert.Contains(m.LineCode, codes));
        Assert.NotEmpty(StatutoryReferenceData.Ratios);
        Assert.NotEmpty(StatutoryReferenceData.Templates);
    }

    [Fact]
    public void Money_RoundsHalfAwayFromZero()
    {
        Assert.Equal("-0.0001", SfMoney.Text(-0.00005m));
        Assert.Equal(0m, SfMoney.Parse("abc"));
    }
}
