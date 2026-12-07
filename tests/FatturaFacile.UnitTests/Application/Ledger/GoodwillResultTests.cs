// <copyright file="GoodwillResultTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GoodwillResultTests
{
    [Fact]
    public void Properties_SplitTheCurrentYearFromThePriorYears()
    {
        var result = Result(
            new GoodwillScheduleRow(2024, 500m, 50m, 10m, 440m),
            new GoodwillScheduleRow(2025, 440m, 100m, 0m, 340m),
            new GoodwillScheduleRow(2026, 340m, 100m, 20m, 220m));

        Assert.Equal(100m, result.CurrentAmortisation);
        Assert.Equal(20m, result.CurrentImpairment);
        Assert.Equal(150m, result.PriorAmortisation);
        Assert.Equal(10m, result.PriorImpairment);
        Assert.Equal(220m, result.Closing);
    }

    [Fact]
    public void Properties_TreatASingleYearAsWithoutPriorYears()
    {
        var result = Result(new GoodwillScheduleRow(2026, 500m, 100m, 0m, 400m));

        Assert.Equal(0m, result.PriorAmortisation);
        Assert.Equal(0m, result.PriorImpairment);
        Assert.Equal(100m, result.CurrentAmortisation);
        Assert.Equal(400m, result.Closing);
    }

    [Fact]
    public void Properties_AreZeroWithoutSchedule()
    {
        var result = Result();

        Assert.Equal(0m, result.CurrentAmortisation);
        Assert.Equal(0m, result.CurrentImpairment);
        Assert.Equal(0m, result.PriorAmortisation);
        Assert.Equal(0m, result.PriorImpairment);
        Assert.Equal(0m, result.Closing);
    }

    private static GoodwillResult Result(params GoodwillScheduleRow[] rows)
    {
        var group = ConsolidationEngineFixtures.Group();
        var acquisition = ConsolidationEngineFixtures.Acquisition(group, Guid.NewGuid(), new DateOnly(2024, 1, 1), 1000m, 1500m);
        return new GoodwillResult(acquisition, 1000m, 1000m, 1500m, 500m, rows);
    }
}
