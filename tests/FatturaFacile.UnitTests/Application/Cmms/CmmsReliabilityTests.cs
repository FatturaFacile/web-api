// <copyright file="CmmsReliabilityTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Cmms.Reports;
using FatturaFacile.Domain.Cmms;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Cmms;

/// <summary>Reliability figures and report periods.</summary>
public sealed class CmmsReliabilityTests
{
    private static readonly DateTime From = new(2027, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    /// <summary>Without failures the availability is full.</summary>
    [Fact]
    public void Calculate_WithoutFailures_IsFullyAvailable()
    {
        var metrics = CmmsReliability.Calculate([], From, From.AddDays(2), 12m, From.AddDays(10));

        Assert.Equal(24m, metrics.OperatingHours);
        Assert.Equal(100m, metrics.AvailabilityPercentage);
        Assert.Null(metrics.MttrHours);
        Assert.Null(metrics.MtbfHours);
    }

    /// <summary>The downtime is clipped to the period and failures outside it are ignored.</summary>
    [Fact]
    public void Calculate_ClipsTheDowntime()
    {
        CmmsFailure[] failures =
        [
            new(From.AddHours(-2), From.AddHours(2), From, From.AddHours(1)),
            new(From.AddHours(20), RestoredAt: null, StartedAt: null, CompletedAt: null),
            new(From.AddDays(-3), From.AddDays(-2), StartedAt: null, CompletedAt: null),
        ];

        var metrics = CmmsReliability.Calculate(failures, From, From.AddDays(1), 24m, From.AddDays(5));

        Assert.Equal(2, metrics.FailuresCount);
        Assert.Equal(360, metrics.DowntimeMinutes);
        Assert.Equal(18m, metrics.OperatingHours);
        Assert.Equal(3m, metrics.MttrHours);
        Assert.Equal(9m, metrics.MtbfHours);
        Assert.Equal(75m, metrics.AvailabilityPercentage);
        Assert.Equal(1m, metrics.ActiveRepairMttrHours);
    }

    /// <summary>A period that starts in the future has no time.</summary>
    [Fact]
    public void Calculate_FuturePeriod_HasNoTime() =>
        Assert.Equal(0m, CmmsReliability.Calculate([], From, From.AddDays(1), 24m, From.AddDays(-1)).OperatingHours);

    /// <summary>The period defaults to the last ninety days and includes the whole last day.</summary>
    [Fact]
    public void Period_UsesDefaultsAndWholeDays()
    {
        var (start, end) = CmmsReportRules.Period(new CmmsReportScope(), From);
        var (first, last) = CmmsReportRules.Period(new CmmsReportScope("2027-02-01", "2027-02-02"), From);

        Assert.Equal(From, end);
        Assert.Equal(From.AddDays(-90), start);
        Assert.Equal(new DateTime(2027, 2, 1, 0, 0, 0, DateTimeKind.Utc), first);
        Assert.Equal(new DateTime(2027, 2, 3, 0, 0, 0, DateTimeKind.Utc).AddTicks(-1), last);
    }

    /// <summary>Malformed parameters are reported.</summary>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="asset">The asset.</param>
    /// <param name="expected">The number of failures.</param>
    [Theory]
    [InlineData("x", "y", "z", 3)]
    [InlineData("2027-02-02", "2027-02-01", null, 1)]
    [InlineData(null, null, null, 0)]
    public void Check_ReportsBadParameters(string? from, string? to, string? asset, int expected)
    {
        var failures = new List<ValidationFailure>();

        CmmsReportRules.Check(failures, new CmmsReportScope(from, to, asset));

        Assert.Equal(expected, failures.Count);
    }
}
