// <copyright file="GoodwillYearDtoTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GoodwillYearDtoTests
{
    [Fact]
    public void From_WritesTheAmountsWithFourDecimals()
    {
        var dto = GoodwillYearDto.From(new GoodwillScheduleRow(2026, 100m, 10m, 5.5m, 84.5m));

        Assert.Equal((2026, "100.0000", "10.0000", "5.5000", "84.5000"), (dto.Year, dto.Opening, dto.Amortisation, dto.Impairment, dto.Closing));
    }

    [Fact]
    public void From_RejectsANullRow() =>
        Assert.Throws<ArgumentNullException>(() => GoodwillYearDto.From(null!));
}
