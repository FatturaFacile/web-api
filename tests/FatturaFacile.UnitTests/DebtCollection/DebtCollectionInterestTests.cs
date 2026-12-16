// <copyright file="DebtCollectionInterestTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.DebtCollection.Common;
using FatturaFacile.Application.DebtCollection.InterestRates;
using FatturaFacile.Application.DebtCollection.Policies;
using FatturaFacile.Application.Mapping;
using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Exceptions;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.UnitTests.DebtCollection;

/// <summary>The late-payment interest calculation, the jurisdiction rule and the lists of the dunning module.</summary>
public sealed class DebtCollectionInterestTests
{
    private static readonly DateOnly Start = new(2025, 1, 1);

    [Fact]
    public void MappingProfile_IsValid() =>
        new MapperConfiguration(cfg => cfg.AddProfile<DebtCollectionMappingProfile>(), NullLoggerFactory.Instance).AssertConfigurationIsValid();

    [Fact]
    public void MappingProfile_SplitsTheChannelsAndFlagsTheGlobalRates()
    {
        var mapper = new MapperConfiguration(cfg => cfg.AddProfile<DebtCollectionMappingProfile>(), NullLoggerFactory.Instance).CreateMapper();

        var level = mapper.Map<PolicyLevelDto>(new DunningPolicyLevel { Channels = "email,pec" });
        var rate = mapper.Map<InterestRateDto>(new DunningInterestRate());

        Assert.Equal(["email", "pec"], level.Channels);
        Assert.True(rate.IsGlobal);
    }

    [Theory]
    [InlineData(InterestBases.Actual365, 2.74)]
    [InlineData(InterestBases.Actual360, 2.78)]
    [InlineData(InterestBases.ActualActual, 2.74)]
    public void Interest_CountsTheDaysAfterTheDueDate_OnEachBasis(string basis, double expected)
    {
        var result = InterestCalculator.Calculate(1000m, Start, Start.AddDays(10), basis, [new InterestRatePeriod(Start, To: null, Rate: 10m)], contractualRate: null);

        Assert.Equal((decimal)expected, result.Interest);
        Assert.Equal((10, 10m, basis), (result.Days, result.RatePercent, result.Basis));
        var segment = Assert.Single(result.Segments);
        Assert.Equal((new DateOnly(2025, 1, 2), new DateOnly(2025, 1, 11)), (segment.From, segment.To));
    }

    [Fact]
    public void Interest_IsCutAtTheTurnOfTheYear_OnTheActualActualBasis()
    {
        var result = InterestCalculator.Calculate(1000m, new DateOnly(2024, 12, 25), new DateOnly(2025, 1, 4), InterestBases.ActualActual, [new InterestRatePeriod(new DateOnly(2020, 1, 1), To: null, Rate: 10m)], contractualRate: null);

        Assert.Equal(2.74m, result.Interest);
        Assert.Equal([6, 4], result.Segments.Select(s => s.Days));
        Assert.Equal([1.64m, 1.10m], result.Segments.Select(s => s.Interest));
    }

    [Fact]
    public void Interest_IsCutWhereTheRateChanges()
    {
        IReadOnlyList<InterestRatePeriod> periods =
        [
            new(Start, new DateOnly(2025, 1, 5), 10m),
            new(new DateOnly(2025, 1, 6), To: null, Rate: 20m),
        ];

        var result = InterestCalculator.Calculate(3650m, Start, Start.AddDays(10), InterestBases.Actual365, periods, contractualRate: null);

        Assert.Equal([4, 6], result.Segments.Select(s => s.Days));
        Assert.Equal([10m, 20m], result.Segments.Select(s => s.RatePercent));
        Assert.Equal(16m, result.Interest);
        Assert.Equal([4m, 12m], result.Segments.Select(s => s.Interest));
        Assert.Equal(20m, result.RatePercent);
    }

    [Fact]
    public void Interest_TakesTheLatestStartingPeriod_WhenTwoOverlap()
    {
        IReadOnlyList<InterestRatePeriod> periods = [new(Start, To: null, Rate: 5m), new(Start.AddDays(1), To: null, Rate: 50m)];

        var result = InterestCalculator.Calculate(365m, Start, Start.AddDays(2), InterestBases.Actual365, periods, contractualRate: null);

        Assert.Equal(1m, result.Interest);
        Assert.Equal(50m, Assert.Single(result.Segments).RatePercent);
    }

    [Fact]
    public void Interest_ChargesTheContractualRate_OnlyWhenItIsHigher()
    {
        IReadOnlyList<InterestRatePeriod> periods = [new(Start, To: null, Rate: 10m)];

        var higher = InterestCalculator.Calculate(365m, Start, Start.AddDays(10), InterestBases.Actual365, periods, contractualRate: 20m);
        var lower = InterestCalculator.Calculate(365m, Start, Start.AddDays(10), InterestBases.Actual365, periods, contractualRate: 5m);

        Assert.Equal((2m, 20m), (higher.Interest, higher.RatePercent));
        Assert.Equal((1m, 10m), (lower.Interest, lower.RatePercent));
    }

    [Fact]
    public void Interest_IsZero_WhenNothingIsOverdueOrNothingIsOwed()
    {
        IReadOnlyList<InterestRatePeriod> periods = [new(Start, new DateOnly(2025, 3, 31), 10m)];

        var notDue = InterestCalculator.Calculate(100m, Start, Start, InterestBases.Actual365, periods, contractualRate: null);
        var nothingOwed = InterestCalculator.Calculate(0m, Start, Start.AddDays(30), InterestBases.Actual365, periods, contractualRate: null);
        var afterThePeriods = InterestCalculator.Calculate(100m, new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 1), InterestBases.Actual365, periods, contractualRate: null);
        var noPeriods = InterestCalculator.Calculate(100m, Start, Start, InterestBases.Actual365, [], contractualRate: 7m);
        var noPeriodsAtAll = InterestCalculator.Calculate(100m, Start, Start, InterestBases.Actual365, [], contractualRate: null);

        Assert.All([notDue, nothingOwed, noPeriods, noPeriodsAtAll], r => Assert.Equal((0m, 0), (r.Interest, r.Days)));
        Assert.Empty(notDue.Segments);
        Assert.Equal(10m, notDue.RatePercent);
        Assert.Equal(10m, afterThePeriods.RatePercent);
        Assert.Equal(7m, noPeriods.RatePercent);
        Assert.Equal(0m, noPeriodsAtAll.RatePercent);
    }

    [Fact]
    public void Interest_IsRefused_WhenTheBasisIsUnknownOrADayHasNoRate()
    {
        IReadOnlyList<InterestRatePeriod> periods = [new(Start.AddDays(5), To: null, Rate: 10m)];

        var basis = Assert.Throws<BusinessRuleViolationException>(() => InterestCalculator.Calculate(100m, Start, Start.AddDays(3), "weekly", periods, contractualRate: null));
        var gap = Assert.Throws<BusinessRuleViolationException>(() => InterestCalculator.Calculate(100m, Start, Start.AddDays(10), InterestBases.Actual365, periods, contractualRate: null));

        Assert.Equal("debt_collection_invalid_interest_basis", basis.Code);
        Assert.Equal("debt_collection_no_interest_rate", gap.Code);
        Assert.Throws<ArgumentNullException>(() => InterestCalculator.Calculate(100m, Start, Start, null!, periods, contractualRate: null));
        Assert.Throws<ArgumentNullException>(() => InterestCalculator.Calculate(100m, Start, Start, InterestBases.Actual365, null!, contractualRate: null));
    }

    [Fact]
    public void Round2_RoundsHalfAwayFromZero()
    {
        Assert.Equal(0.13m, InterestCalculator.Round2(0.125m));
        Assert.Equal(-0.13m, InterestCalculator.Round2(-0.125m));
    }

    [Theory]
    [InlineData("CH", "IT", DebtJurisdictions.Switzerland)]
    [InlineData("li", "IT", DebtJurisdictions.Switzerland)]
    [InlineData("IT", "CH", DebtJurisdictions.Italy)]
    [InlineData("sm", "CH", DebtJurisdictions.Italy)]
    [InlineData("VA", "CH", DebtJurisdictions.Italy)]
    [InlineData("FR", "CH", DebtJurisdictions.Switzerland)]
    [InlineData("DE", "li", DebtJurisdictions.Switzerland)]
    [InlineData("DE", "IT", DebtJurisdictions.Italy)]
    [InlineData(null, "IT", DebtJurisdictions.Italy)]
    public void Jurisdiction_FollowsTheCountryOfTheCustomer_ThenTheCompany(string? customer, string company, string expected) =>
        Assert.Equal(expected, DebtJurisdictionResolver.Of(customer, company));

    [Fact]
    public void Channels_AreStoredAsACommaSeparatedList()
    {
        Assert.Equal("email,pec", DunningChannels.Join(["email", "pec"]));
        Assert.Equal(string.Empty, DunningChannels.Join(null));
        Assert.Equal(["email", "pec"], DunningChannels.Split(" email , pec,,"));
        Assert.Empty(DunningChannels.Split(null));
        Assert.Empty(DunningChannels.Split("  "));
    }

    [Fact]
    public void Kinds_FollowTheJurisdiction()
    {
        Assert.Equal(InterestKinds.StatutoryCh, InterestKinds.For(DebtJurisdictions.Switzerland));
        Assert.Equal(InterestKinds.EcbIt, InterestKinds.For(DebtJurisdictions.Italy));
    }

    [Fact]
    public async Task PostedInterest_IsZero_UntilTheNoticesExist()
    {
        var posted = await new NoPostedInterest().PostedAsync(Guid.NewGuid(), CancellationToken.None);

        Assert.Equal(0m, posted);
    }
}
