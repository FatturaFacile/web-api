// <copyright file="GoodwillScheduleDtoTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GoodwillScheduleDtoTests
{
    private readonly ConsolidationHarness _harness = new();

    [Fact]
    public void Build_TotalsTheGoodwillOfEveryAcquisitionUpToThePeriod()
    {
        var group = _harness.AddGroup();
        group.SetPolicies(ConsolidationVocabulary.KeepDifference, ConsolidationVocabulary.GoodwillStraightLine, ConsolidationVocabulary.FullYear, ConsolidationVocabulary.Historical, ConsolidationVocabulary.ConsolidationReserve);
        group.SetGoodwillAmortisationYears(10);
        var run = _harness.AddRun(group);
        var acquisition = new ConsolidationAcquisition(group.Id, _harness.Subsidiary.Id, new DateOnly(2025, 6, 1), 800m);
        acquisition.Describe(1000m, 100m, inputCurrency: null, expectedFutureCharges: null, provisionReleaseYears: null);
        var impairment = new ConsolidationGoodwillImpairment(acquisition.Id, 2026, 20m);

        var dto = GoodwillScheduleDto.Build(run, group, [new AcquisitionInput(acquisition, [], [impairment], 1m)]);

        Assert.Equal((run.Id, "EUR", "2026-01-31", "straight_line", 10), (dto.RunId, dto.GroupCurrency, dto.PeriodEnd, dto.GoodwillMethod, dto.AmortisationYears));
        var row = Assert.Single(dto.Acquisitions);
        Assert.Equal("200.0000", row.Goodwill);
        Assert.Equal(["2025", "2026"], row.Schedule.Select(y => y.Year.ToString(System.Globalization.CultureInfo.InvariantCulture)));
        Assert.Equal(("200.0000", "40.0000", "20.0000", "140.0000"), (dto.TotalGoodwill, dto.TotalAmortisation, dto.TotalImpairment, dto.TotalClosing));
    }

    [Fact]
    public void Build_WithoutAcquisitionsIsAllZero()
    {
        var group = _harness.AddGroup();

        var dto = GoodwillScheduleDto.Build(_harness.AddRun(group), group, []);

        Assert.Empty(dto.Acquisitions);
        Assert.Equal(("0.0000", "0.0000", "0.0000", "0.0000"), (dto.TotalGoodwill, dto.TotalAmortisation, dto.TotalImpairment, dto.TotalClosing));
        Assert.Null(dto.AmortisationYears);
    }

    [Fact]
    public void Build_RejectsNullArguments()
    {
        var group = _harness.AddGroup();
        var run = _harness.AddRun(group);

        Assert.Throws<ArgumentNullException>(() => GoodwillScheduleDto.Build(null!, group, []));
        Assert.Throws<ArgumentNullException>(() => GoodwillScheduleDto.Build(run, null!, []));
        Assert.Throws<ArgumentNullException>(() => GoodwillScheduleDto.Build(run, group, null!));
    }
}
