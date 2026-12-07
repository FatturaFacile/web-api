// <copyright file="UsTaxRateDtoTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.UsTax;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class UsTaxRateDtoTests
{
    [Fact]
    public void From_FormatsTheRateAndTheDays()
    {
        var jurisdiction = Guid.NewGuid();
        var rate = new UsTaxRate(jurisdiction, 7.25m, new DateOnly(2026, 1, 1), new DateOnly(2026, 6, 30), appliesToShipping: true);

        var dto = UsTaxRateDto.From(rate);

        Assert.Equal((rate.Id, jurisdiction, "7.2500", "2026-01-01", "2026-06-30", true), (dto.Id, dto.JurisdictionId, dto.RatePercent, dto.EffectiveFrom, dto.EffectiveTo, dto.AppliesToShipping));
    }

    [Fact]
    public void From_AnOpenPeriodHasNoEnd()
    {
        var rate = new UsTaxRate(Guid.NewGuid(), 5m, new DateOnly(2026, 1, 1), null, appliesToShipping: false);

        Assert.Null(UsTaxRateDto.From(rate).EffectiveTo);
    }

    [Fact]
    public void From_RejectsAMissingRate() =>
        Assert.Throws<ArgumentNullException>(() => UsTaxRateDto.From(null!));
}
