// <copyright file="BudgetingRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Application.Budgeting.Lines;
using FatturaFacile.Application.Budgeting.Versions;
using FatturaFacile.Application.Mapping;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Exceptions;
using FluentValidation.Results;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.UnitTests.Budgeting;

/// <summary>The allocation, the form rules and the maps of the budgets.</summary>
public sealed class BudgetingRulesTests
{
    [Fact]
    public void Spread_Even_GivesTheRemainderToTheLastPeriod()
    {
        var amounts = BudgetSpread.Spread(100.009m, 2, 4, BudgetSpreadMethods.Even);

        Assert.Equal([2, 3, 4], amounts.Keys);
        Assert.Equal([33.33m, 33.33m, 33.34m], amounts.Values);
    }

    [Fact]
    public void Spread_OfATinyAmount_NeverGoesNegative()
    {
        var amounts = BudgetSpread.Spread(0.06m, 1, 12, BudgetSpreadMethods.Even);

        Assert.Equal(0.06m, amounts.Values.Sum());
        Assert.DoesNotContain(amounts.Values, a => a < 0m);
    }

    [Fact]
    public void Spread_FollowsSeasonalWeightsAndPercentages()
    {
        decimal[] weights = [1, 3, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0];

        Assert.Equal([25m, 75m], BudgetSpread.Spread(100m, 1, 2, BudgetSpreadMethods.Seasonal, weights).Values);
        Assert.Equal([10m, 90m], BudgetSpread.Spread(100m, 1, 2, BudgetSpreadMethods.Percentage, percentages: [10m, 90m]).Values);
    }

    [Theory]
    [InlineData(0, 2, "even", "budget_spread_range")]
    [InlineData(1, 13, "even", "budget_spread_range")]
    [InlineData(3, 2, "even", "budget_spread_range")]
    [InlineData(1, 2, "other", "budget_spread_method")]
    [InlineData(1, 2, "seasonal", "budget_spread_no_seasonal_weights")]
    [InlineData(1, 2, "percentage", "budget_spread_percentages_count")]
    public void Spread_RefusesWhatItCannotAllocate(int from, int to, string method, string code)
    {
        var error = Assert.Throws<FieldRuleViolationException>(() => BudgetSpread.Spread(1m, from, to, method));

        Assert.Equal(code, error.Code);
    }

    [Fact]
    public void Spread_RefusesBadPercentagesAndEmptyWeights()
    {
        decimal[] summer = [0, 0, 0, 0, 0, 1, 1, 0, 0, 0, 0, 0];

        Assert.Equal("budget_spread_percentages_sum", Assert.Throws<FieldRuleViolationException>(() => BudgetSpread.Spread(1m, 1, 2, "percentage", percentages: [10m, 10m])).Code);
        Assert.Equal("budget_spread_percentages_sum", Assert.Throws<FieldRuleViolationException>(() => BudgetSpread.Spread(1m, 1, 2, "percentage", percentages: [-10m, 110m])).Code);
        Assert.Equal("budget_spread_weights_invalid", Assert.Throws<FieldRuleViolationException>(() => BudgetSpread.Spread(1m, 1, 2, "seasonal", summer)).Code);
        Assert.Equal("budget_spread_weights_count", Assert.Throws<FieldRuleViolationException>(() => BudgetVersionRules.Weights([1m])).Code);
    }

    [Fact]
    public void Apply_KeepsTheScenarioKindOnlyOnScenarios()
    {
        var version = new BudgetVersion();

        BudgetVersionRules.Apply(version, new CreateBudgetVersionCommand { VersionType = Some<string?>("scenario"), ScenarioKind = Some<string?>("best_case") });
        Assert.Equal("best_case", version.ScenarioKind);

        BudgetVersionRules.Apply(version, new UpdateBudgetVersionCommand { VersionType = Some<string?>("forecast") });
        Assert.Null(version.ScenarioKind);
        Assert.False(BudgetVersionRules.IsFormal(version.VersionType));
    }

    [Fact]
    public void Apply_KeepsAbsentFieldsAndClearsNullOnes()
    {
        var version = new BudgetVersion { Name = "A", Description = "d", SeasonalWeightsJson = "[1]" };

        BudgetVersionRules.Apply(version, new UpdateBudgetVersionCommand { Description = Some<string?>(null), SeasonalWeights = Some<IReadOnlyList<decimal>?>(null) });

        Assert.Equal("A", version.Name);
        Assert.Null(version.Description);
        Assert.Null(version.SeasonalWeightsJson);
    }

    [Fact]
    public void Check_AsksOnlyForWhatAChangeSends()
    {
        var failures = new List<ValidationFailure>();

        BudgetVersionRules.Check(failures, new UpdateBudgetVersionCommand(), creating: false);
        BudgetLineRules.Check(failures, new UpdateBudgetLineCommand(), creating: false);

        Assert.Empty(failures);
    }

    [Fact]
    public void Check_OfASpread_ReportsEveryField()
    {
        var failures = new List<ValidationFailure>();

        BudgetLineRules.Check(failures, new SpreadBudgetAmountCommand { StartPeriod = Some<int?>(3), EndPeriod = Some<int?>(2), Percentages = Some<IReadOnlyList<decimal>?>([.. Enumerable.Repeat(101m, 13)]) });

        var fields = failures.ConvertAll(f => f.PropertyName);
        Assert.Contains("account_id", fields);
        Assert.Contains("total_amount", fields);
        Assert.Contains("method", fields);
        Assert.Contains("end_period", fields);
        Assert.Contains("percentages", fields);
        Assert.Contains("percentages.0", fields);
    }

    [Fact]
    public void Profile_IsValidAndWritesTheFigures()
    {
        var configuration = new MapperConfiguration(cfg => cfg.AddProfile<BudgetingMappingProfile>(), NullLoggerFactory.Instance);
        configuration.AssertConfigurationIsValid();
        var mapper = configuration.CreateMapper();

        var line = mapper.Map<BudgetLineDto>(new BudgetLine { Amount = 1.5m });
        var version = mapper.Map<BudgetVersionDto>(new BudgetVersion { SeasonalWeightsJson = BudgetNumbers.WriteList([1m, 2m]) });

        Assert.Equal("1.50", line.Amount);
        Assert.Null(line.Quantity);
        Assert.True(version.IsFormal);
        Assert.Equal([1m, 2m], version.SeasonalWeights!);
    }

    private static Optional<T> Some<T>(T value) => new(value);
}
