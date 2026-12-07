// <copyright file="GoodwillAcquisitionDtoTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GoodwillAcquisitionDtoTests
{
    [Fact]
    public void From_WritesTheGoodwillAndItsSchedule()
    {
        var acquisition = new ConsolidationAcquisition(Guid.NewGuid(), Guid.NewGuid(), new DateOnly(2025, 7, 1), 800m);
        var result = new GoodwillResult(acquisition, 800m, 640m, 1000m, 360m, [new GoodwillScheduleRow(2025, 360m, 18m, 0m, 342m)]);

        var dto = GoodwillAcquisitionDto.From(result);

        Assert.Equal((acquisition.Id, acquisition.MemberTenantId, "2025-07-01"), (dto.AcquisitionId, dto.MemberTenantId, dto.AcquisitionDate));
        Assert.Equal(("1000.0000", "800.0000", "640.0000", "360.0000"), (dto.Cost, dto.FairNetAssets, dto.AcquiredShare, dto.Goodwill));
        Assert.Equal("342.0000", Assert.Single(dto.Schedule).Closing);
    }

    [Fact]
    public void From_AcceptsANegativeGoodwillWithoutASchedule()
    {
        var acquisition = new ConsolidationAcquisition(Guid.NewGuid(), Guid.NewGuid(), new DateOnly(2025, 7, 1), 800m);

        var dto = GoodwillAcquisitionDto.From(new GoodwillResult(acquisition, 800m, 800m, 700m, -100m, []));

        Assert.Equal("-100.0000", dto.Goodwill);
        Assert.Empty(dto.Schedule);
    }

    [Fact]
    public void From_RejectsANullResult() =>
        Assert.Throws<ArgumentNullException>(() => GoodwillAcquisitionDto.From(null!));
}
