// <copyright file="CreditScoringTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using AutoMapper;
using FatturaFacile.Application.CreditManagement.Common;
using FatturaFacile.Application.CreditManagement.Scorecard;
using FatturaFacile.Application.CreditManagement.Scoring;
using FatturaFacile.Application.Mapping;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Exceptions;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.UnitTests.CreditManagement;

/// <summary>The scorecard rules, the score calculation and the limit proposal of the credit management.</summary>
public sealed class CreditScoringTests
{
    private static readonly Dictionary<string, decimal> NoInputs = [with(StringComparer.Ordinal)];

    [Fact]
    public void MappingProfile_IsValid() =>
        new MapperConfiguration(cfg => cfg.AddProfile<CreditManagementMappingProfile>(), NullLoggerFactory.Instance).AssertConfigurationIsValid();

    [Fact]
    public void MappingProfile_ReadsTheStoredBreakdown()
    {
        var mapper = new MapperConfiguration(cfg => cfg.AddProfile<CreditManagementMappingProfile>(), NullLoggerFactory.Instance).CreateMapper();
        var lines = new[] { new ScoreBreakdownLineDto { Code = "x", Weight = "10.00", SubScore = "50.00", Contribution = "500.00" } };
        var score = new CreditScore { Breakdown = ScoreBreakdownJson.Write(lines), Rating = "B" };

        var dto = mapper.Map<ScoreDto>(score);

        Assert.Equal("x", Assert.Single(dto.Breakdown).Code);
        Assert.Equal("B", dto.Rating);
    }

    [Theory]
    [InlineData(0, 0, 0, 0, 100)]
    [InlineData(1000, 250, 0, 25, 75)]
    [InlineData(1000, 1000, 0, 100, 0)]
    [InlineData(1000, 5000, 0, 100, 0)]
    public void OverdueRatio_FallsWithTheOverdueShare(double open, double overdue, int days, double raw, double sub)
    {
        var outcome = ScoreCalculator.Compute([Factor("overdue_ratio", ScorecardFactorSources.OverdueRatio, 10m)], Figures(Math.Round((decimal)open, 8, MidpointRounding.ToEven), Math.Round((decimal)overdue, 8, MidpointRounding.ToEven), days), NoInputs);

        var line = Assert.Single(outcome.Lines);
        Assert.Equal((ScoreCalculator.Text(Math.Round((decimal)raw, 8, MidpointRounding.ToEven)), ScoreCalculator.Text(Math.Round((decimal)sub, 8, MidpointRounding.ToEven))), (line.RawValue, line.SubScore));
        Assert.Equal(Math.Round((decimal)sub, 8, MidpointRounding.ToEven), outcome.Score);
    }

    [Theory]
    [InlineData(0, 100)]
    [InlineData(30, 66.67)]
    [InlineData(90, 0)]
    [InlineData(200, 0)]
    public void MaxDaysOverdue_FallsLinearlyToNinetyDays(int days, double sub)
    {
        var outcome = ScoreCalculator.Compute([Factor("max_days_overdue", ScorecardFactorSources.MaxDaysOverdue, 10m)], Figures(1m, 1m, days), NoInputs);

        var line = Assert.Single(outcome.Lines);
        Assert.Equal(days.ToString(System.Globalization.CultureInfo.InvariantCulture), line.RawValue);
        Assert.Equal(Math.Round((decimal)sub, 8, MidpointRounding.ToEven), outcome.Score);
    }

    [Theory]
    [InlineData(null, null, 50)]
    [InlineData(50.0, "50.00", 100)]
    [InlineData(70.0, "70.00", 100)]
    [InlineData(110.0, "110.00", 50)]
    [InlineData(150.0, "150.00", 0)]
    [InlineData(300.0, "300.00", 0)]
    public void LimitUtilisation_StaysFullUpToSeventyPercent(double? utilisation, string? raw, double sub)
    {
        var figures = new CustomerScoringFigures(0m, 0m, 0, utilisation is { } u ? Math.Round((decimal)u, 8, MidpointRounding.ToEven) : null, 0);

        var outcome = ScoreCalculator.Compute([Factor("limit_utilisation", ScorecardFactorSources.LimitUtilisation, 10m)], figures, NoInputs);

        var line = Assert.Single(outcome.Lines);
        Assert.Equal(raw, line.RawValue);
        Assert.Equal(Math.Round((decimal)sub, 8, MidpointRounding.ToEven), outcome.Score);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(9, 25)]
    [InlineData(36, 100)]
    [InlineData(120, 100)]
    public void RelationshipMonths_GrowLinearlyToThirtySixMonths(int months, double sub)
    {
        var figures = new CustomerScoringFigures(0m, 0m, 0, null, months);

        var outcome = ScoreCalculator.Compute([Factor("relationship_months", ScorecardFactorSources.RelationshipMonths, 10m)], figures, NoInputs);

        Assert.Equal(Math.Round((decimal)sub, 8, MidpointRounding.ToEven), outcome.Score);
        Assert.Equal(months.ToString(System.Globalization.CultureInfo.InvariantCulture), outcome.Lines[0].RawValue);
    }

    [Fact]
    public void ManualFactor_TakesTheValueOfTheAnalyst()
    {
        var inputs = new Dictionary<string, decimal>(StringComparer.Ordinal) { ["opinion"] = 72.5m };

        var outcome = ScoreCalculator.Compute([Factor("opinion", ScorecardFactorSources.Manual, 4m)], Figures(0m, 0m, 0), inputs);

        Assert.Equal(("72.50", "72.50", "290.00"), (outcome.Lines[0].RawValue, outcome.Lines[0].SubScore, outcome.Lines[0].Contribution));
        Assert.Equal(72.5m, outcome.Score);
    }

    [Theory]
    [InlineData(null)]
    [InlineData(-1)]
    [InlineData(101)]
    public void ManualFactor_RefusesAMissingOrOutOfRangeValue(int? value)
    {
        var inputs = new Dictionary<string, decimal>(StringComparer.Ordinal);
        if (value is { } given)
        {
            inputs["opinion"] = given;
        }

        var error = Assert.Throws<FieldRuleViolationException>(() => ScoreCalculator.Compute([Factor("opinion", ScorecardFactorSources.Manual, 1m)], Figures(0m, 0m, 0), inputs));

        Assert.Equal("credit_management_scorecard_manual_missing", error.Code);
        Assert.Equal("manual_inputs.opinion", error.Field);
    }

    [Fact]
    public void Score_IsTheWeightedAverageOfTheFactors()
    {
        var factors = new[]
        {
            Factor("a", ScorecardFactorSources.Manual, 60m),
            Factor("b", ScorecardFactorSources.Manual, 40m),
        };
        var inputs = new Dictionary<string, decimal>(StringComparer.Ordinal) { ["a"] = 80m, ["b"] = 50m };

        var outcome = ScoreCalculator.Compute(factors, Figures(0m, 0m, 0), inputs);

        Assert.Equal(68m, outcome.Score);
        Assert.Equal(["4800.00", "2000.00"], outcome.Lines.Select(l => l.Contribution));
        Assert.Equal(factors.Select(f => f.Id), outcome.Lines.Select(l => l.FactorId));
    }

    [Fact]
    public void Score_WithoutFactors_IsZero() => Assert.Equal(0m, ScoreCalculator.Compute([], Figures(0m, 0m, 0), NoInputs).Score);

    [Fact]
    public void Compute_RefusesMissingArguments()
    {
        Assert.Throws<ArgumentNullException>(() => ScoreCalculator.Compute(null!, Figures(0m, 0m, 0), NoInputs));
        Assert.Throws<ArgumentNullException>(() => ScoreCalculator.Compute([], null!, NoInputs));
        Assert.Throws<ArgumentNullException>(() => ScoreCalculator.Compute([], Figures(0m, 0m, 0), null!));
    }

    [Theory]
    [InlineData("1.005", "1.01")]
    [InlineData("2.5", "2.5")]
    [InlineData("-1.005", "-1.01")]
    public void Round2_RoundsHalfAwayFromZero(string value, string expected) =>
        Assert.Equal(decimal.Parse(expected, CultureInfo.InvariantCulture), ScoreCalculator.Round2(decimal.Parse(value, CultureInfo.InvariantCulture)));

    [Fact]
    public void Text_WritesTwoDecimals() => Assert.Equal("5.00", ScoreCalculator.Text(5m));

    [Theory]
    [InlineData(24000, 6000)]
    [InlineData(10, 2.5)]
    [InlineData(0, 0)]
    public void Quarterly_IsAQuarterOfTheTurnover(double turnover, double expected) =>
        Assert.Equal(Math.Round((decimal)expected, 8, MidpointRounding.ToEven), LimitProposalCalculator.Quarterly(Math.Round((decimal)turnover, 8, MidpointRounding.ToEven)));

    [Theory]
    [InlineData(6000, 0.6, 30000, 3600)]
    [InlineData(6050, 0.6, 30000, 3600)]
    [InlineData(100000, 1, 5000, 5000)]
    [InlineData(100000, 1.5, 250000, 150000)]
    [InlineData(6000, 0, 0, 0)]
    [InlineData(50, 1, 100, 0)]
    public void Propose_CapsByTheCeilingAndRoundsDownToTheHundred(double quarterly, double multiplier, double ceiling, double expected)
    {
        var band = new CreditRatingBand { LimitMultiplier = Math.Round((decimal)multiplier, 8, MidpointRounding.ToEven), LimitCeiling = Math.Round((decimal)ceiling, 8, MidpointRounding.ToEven) };

        Assert.Equal(Math.Round((decimal)expected, 8, MidpointRounding.ToEven), LimitProposalCalculator.Propose(Math.Round((decimal)quarterly, 8, MidpointRounding.ToEven), band));
    }

    [Fact]
    public void Propose_RefusesAMissingBand() => Assert.Throws<ArgumentNullException>(() => LimitProposalCalculator.Propose(1m, null!));

    [Fact]
    public void Breakdown_RoundTripsThroughItsJson()
    {
        var line = new ScoreBreakdownLineDto { FactorId = Guid.NewGuid(), Code = "c", Name = "n", Source = "manual", Weight = "10.00", RawValue = null, SubScore = "5.00", Contribution = "50.00" };

        var json = ScoreBreakdownJson.Write([line]);
        var read = Assert.Single(ScoreBreakdownJson.Read(json));

        Assert.Contains("\"factor_id\"", json, StringComparison.Ordinal);
        Assert.Equal(line, read);
        Assert.Empty(ScoreBreakdownJson.Read(null));
        Assert.Empty(ScoreBreakdownJson.Read(" "));
        Assert.Empty(ScoreBreakdownJson.Read("null"));
    }

    [Theory]
    [InlineData(null, 0)]
    [InlineData("2026-01-15", 11)]
    [InlineData("2026-01-16", 10)]
    [InlineData("2025-12-31", 11)]
    [InlineData("2026-12-20", 0)]
    [InlineData("2027-01-01", 0)]
    public void MonthsBetween_CountsFullMonths(string? first, int months)
    {
        DateOnly? start = first is null ? null : DateOnly.Parse(first, System.Globalization.CultureInfo.InvariantCulture);

        Assert.Equal(months, CustomerScoringSource.MonthsBetween(start, new DateOnly(2026, 12, 15)));
    }

    [Fact]
    public void DefaultScorecard_IsComplete()
    {
        Assert.Equal(100m, ScorecardDefaults.Factors.Sum(f => f.Weight));
        Assert.All(ScorecardDefaults.Factors, f => Assert.Contains(f.Source, ScorecardFactorSources.All));
        Assert.Equal(["A", "B", "C", "D", "E"], ScorecardDefaults.Bands.Select(b => b.Code));
        Assert.All(ScorecardDefaults.Bands, b => Assert.Contains(b.Risk, CreditRiskLevels.All));
        var ordered = ScorecardDefaults.Bands.OrderBy(b => b.Min).ToList();
        Assert.Equal(0m, ordered[0].Min);
        Assert.Equal(100m, ordered[^1].Max);
        for (var i = 1; i < ordered.Count; i++)
        {
            Assert.Equal(0.01m, ordered[i].Min - ordered[i - 1].Max);
        }
    }

    [Fact]
    public void FactorForm_IsCheckedWhenCreated()
    {
        var validator = new CreateScorecardFactorCommandValidator();

        var empty = validator.Validate(new CreateScorecardFactorCommand());
        var invalid = validator.Validate(new CreateScorecardFactorCommand
        {
            Code = new Optional<string?>("Bad Code"),
            Name = new Optional<string?>(new string('n', 121)),
            Source = new Optional<string?>("x"),
            Weight = new Optional<decimal?>(0m),
            SortOrder = new Optional<int?>(70_000),
        });
        var tooLong = validator.Validate(new CreateScorecardFactorCommand { Code = new Optional<string?>(new string('a', 41)), Weight = new Optional<decimal?>(101m) });
        var valid = validator.Validate(new CreateScorecardFactorCommand
        {
            Code = new Optional<string?>("code_1"),
            Name = new Optional<string?>("Name"),
            Source = new Optional<string?>("manual"),
            Weight = new Optional<decimal?>(100m),
            SortOrder = new Optional<int?>(0),
        });

        Assert.Equal(["code", "name", "source", "weight"], empty.Errors.Select(e => e.PropertyName));
        Assert.Equal(["code", "name", "source", "weight", "sort_order"], invalid.Errors.Select(e => e.PropertyName));
        Assert.Contains(tooLong.Errors, e => string.Equals(e.PropertyName, "code", StringComparison.Ordinal));
        Assert.Contains(tooLong.Errors, e => string.Equals(e.PropertyName, "weight", StringComparison.Ordinal));
        Assert.True(valid.IsValid);
    }

    [Fact]
    public void FactorForm_OnlyChecksWhatIsSentWhenChanged()
    {
        var validator = new UpdateScorecardFactorCommandValidator();

        var nothing = validator.Validate(new UpdateScorecardFactorCommand());
        var cleared = validator.Validate(new UpdateScorecardFactorCommand { Name = new Optional<string?>(null) });
        var negative = validator.Validate(new UpdateScorecardFactorCommand { SortOrder = new Optional<int?>(-1) });

        Assert.True(nothing.IsValid);
        Assert.Equal("name", Assert.Single(cleared.Errors).PropertyName);
        Assert.Equal("sort_order", Assert.Single(negative.Errors).PropertyName);
    }

    [Fact]
    public void FactorRules_CopyOnlyTheSentFields()
    {
        var factor = new CreditScorecardFactor { Code = "old", Name = "Old", Source = ScorecardFactorSources.Manual, Weight = 5m, IsActive = true, SortOrder = 2 };

        ScorecardFactorRules.Apply(factor, new UpdateScorecardFactorCommand { Weight = new Optional<decimal?>(7m), IsActive = new Optional<bool?>(false) });

        Assert.Equal(("old", "Old", 7m, false, 2), (factor.Code, factor.Name, factor.Weight, factor.IsActive, factor.SortOrder));
        Assert.Throws<ArgumentNullException>(() => ScorecardFactorRules.Apply(null!, new UpdateScorecardFactorCommand()));
        Assert.Throws<ArgumentNullException>(() => ScorecardFactorRules.Apply(factor, null!));
    }

    [Fact]
    public void BandForm_IsCheckedWhenCreated()
    {
        var validator = new CreateRatingBandCommandValidator();

        var empty = validator.Validate(new CreateRatingBandCommand());
        var invalid = validator.Validate(new CreateRatingBandCommand
        {
            Code = new Optional<string?>("TOOLONGCODE1"),
            Name = new Optional<string?>("n"),
            MinScore = new Optional<decimal?>(60m),
            MaxScore = new Optional<decimal?>(50m),
            RiskLevel = new Optional<string?>("x"),
            LimitMultiplier = new Optional<decimal?>(101m),
            LimitCeiling = new Optional<decimal?>(-1m),
        });
        var valid = validator.Validate(new CreateRatingBandCommand
        {
            Code = new Optional<string?>("A"),
            Name = new Optional<string?>("Top"),
            MinScore = new Optional<decimal?>(0m),
            MaxScore = new Optional<decimal?>(100m),
            RiskLevel = new Optional<string?>("low"),
            LimitMultiplier = new Optional<decimal?>(1m),
            LimitCeiling = new Optional<decimal?>(0m),
        });

        Assert.Equal(["code", "name", "min_score", "max_score", "risk_level", "limit_multiplier", "limit_ceiling"], empty.Errors.Select(e => e.PropertyName));
        Assert.Equal(["code", "risk_level", "limit_multiplier", "limit_ceiling", "max_score"], invalid.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal));
        Assert.True(valid.IsValid);
    }

    [Fact]
    public void BandForm_OnlyChecksWhatIsSentWhenChanged()
    {
        var validator = new UpdateRatingBandCommandValidator();

        Assert.True(validator.Validate(new UpdateRatingBandCommand()).IsValid);
        Assert.Equal("code", Assert.Single(validator.Validate(new UpdateRatingBandCommand { Code = new Optional<string?>(null) }).Errors).PropertyName);
    }

    [Fact]
    public void BandRules_CopyOnlyTheSentFields()
    {
        var band = new CreditRatingBand { Code = "A", Name = "Top", MinScore = 1m, MaxScore = 2m, RiskLevel = CreditRiskLevels.Low, LimitMultiplier = 1m, LimitCeiling = 9m };

        RatingBandRules.Apply(band, new UpdateRatingBandCommand { MaxScore = new Optional<decimal?>(5m), RiskLevel = new Optional<string?>("high") });

        Assert.Equal(("A", 1m, 5m, "high", 9m), (band.Code, band.MinScore, band.MaxScore, band.RiskLevel, band.LimitCeiling));
        Assert.Throws<ArgumentNullException>(() => RatingBandRules.Apply(null!, new UpdateRatingBandCommand()));
        Assert.Throws<ArgumentNullException>(() => RatingBandRules.Apply(band, null!));
    }

    [Fact]
    public void ScoreForm_IsChecked()
    {
        var validator = new CreateScoreCommandValidator();
        var inputs = new Dictionary<string, decimal>(StringComparer.Ordinal) { ["ok"] = 50m, ["low"] = -1m, ["high"] = 101m };

        var empty = validator.Validate(new CreateScoreCommand());
        var invalid = validator.Validate(new CreateScoreCommand
        {
            CustomerId = new Optional<Guid?>(Guid.NewGuid()),
            ManualInputs = new Optional<IReadOnlyDictionary<string, decimal>?>(inputs),
            Notes = new Optional<string?>(new string('x', 2001)),
        });
        var valid = validator.Validate(new CreateScoreCommand { CustomerId = new Optional<Guid?>(Guid.NewGuid()) });

        Assert.Equal("customer_id", Assert.Single(empty.Errors).PropertyName);
        Assert.Equal(["notes", "manual_inputs.low", "manual_inputs.high"], invalid.Errors.Select(e => e.PropertyName));
        Assert.True(valid.IsValid);
    }

    [Fact]
    public void Errors_CarryTheirCodesAndValues()
    {
        var noBand = CreditManagementErrors.NoBand("12.34");
        var manual = CreditManagementErrors.ManualMissing("opinion");

        Assert.Equal("credit_management_scorecard_no_band", noBand.Code);
        Assert.Equal("12.34", noBand.Parameters["score"]);
        Assert.Equal("opinion", manual.Parameters["code"]);
        Assert.Equal(
            [
                "credit_management_customer_not_found",
                "credit_management_factor_code_taken",
                "credit_management_band_overlap",
                "credit_management_band_code_taken",
                "credit_management_scorecard_already_configured",
                "credit_management_scorecard_missing_factors",
                "credit_management_score_missing",
            ],
            new[]
            {
                CreditManagementErrors.UnknownCustomer(),
                CreditManagementErrors.FactorCodeTaken(),
                CreditManagementErrors.BandOverlap(),
                CreditManagementErrors.BandCodeTaken(),
                CreditManagementErrors.ScorecardAlreadyConfigured(),
                CreditManagementErrors.MissingFactors(),
                CreditManagementErrors.ScoreMissing(),
            }.Select(e => e.Code));
        string[] codes = [CreditManagementErrors.FactorNotFound().Code, CreditManagementErrors.BandNotFound().Code, CreditManagementErrors.ScoreNotFound().Code];
        Assert.Equal(["credit_management_factor_not_found", "credit_management_band_not_found", "credit_management_score_not_found"], codes);
    }

    [Fact]
    public void Entities_StartWithTheLaravelDefaults()
    {
        var factor = new CreditScorecardFactor();
        var band = new CreditRatingBand();
        var score = new CreditScore();
        var tenant = Guid.NewGuid();
        factor.AssignTenant(tenant);
        band.AssignTenant(tenant);
        score.AssignTenant(tenant);

        Assert.Equal((true, ScorecardFactorSources.Manual, 0), (factor.IsActive, factor.Source, factor.SortOrder));
        Assert.Equal(CreditRiskLevels.Medium, band.RiskLevel);
        Assert.Equal("[]", score.Breakdown);
        Assert.Equal([tenant, tenant, tenant], new[] { factor.TenantId, band.TenantId, score.TenantId }.Select(t => t!.Value));
    }

    private static CreditScorecardFactor Factor(string code, string source, decimal weight) => new() { Code = code, Name = code, Source = source, Weight = weight };

    private static CustomerScoringFigures Figures(decimal open, decimal overdue, int days) => new(open, overdue, days, null, 0);
}
