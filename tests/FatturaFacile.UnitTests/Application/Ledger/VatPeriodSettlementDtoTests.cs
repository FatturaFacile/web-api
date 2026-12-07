// <copyright file="VatPeriodSettlementDtoTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Ledger.VatPeriods;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class VatPeriodSettlementDtoTests
{
    private readonly VatPeriodHarness _harness = new();

    [Fact]
    public void From_WithTheCalculationKeepsTheSnapshot()
    {
        var period = _harness.AddPeriod();

        var dto = VatPeriodSettlementDto.From(period, withCalculation: true);

        Assert.Equal((period.Id, "IT", "monthly", "2026-03-01", "2026-03-31", "effective", null, "110.00", "LOCKED", _harness.Vat.Ledger.UserId), (dto.Id, dto.Jurisdiction, dto.PeriodType, dto.PeriodFrom, dto.PeriodTo, dto.Regime, dto.Basis, dto.PayableAmount, dto.Status, dto.LockedBy));
        Assert.Equal(("2027-01-15T10:00:00+00:00", null), (dto.LockedAt, dto.FiledAt));
        Assert.Equal("calculated", dto.Calculation!.Value.GetProperty("status").GetString());
    }

    [Fact]
    public void From_WithoutTheCalculationLeavesItOut()
    {
        var dto = VatPeriodSettlementDto.From(_harness.AddPeriod(), withCalculation: false);

        Assert.Null(dto.Calculation);
        Assert.DoesNotContain("calculation", JsonSerializer.Serialize(dto, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower }), StringComparison.Ordinal);
    }

    [Fact]
    public void From_ReportsTheFilingAndTheLinkedSettlement()
    {
        var settlement = Guid.NewGuid();
        var period = new VatSettlementPeriod("CH", "quarterly", new DateOnly(2026, 1, 1), new DateOnly(2026, 3, 31), null, "received", "{}", 0m, settlement);
        period.Lock(_harness.Vat.Ledger.Now, null);
        period.MarkFiled(_harness.Vat.Ledger.Now);

        var dto = VatPeriodSettlementDto.From(period, withCalculation: false);

        Assert.Equal((settlement, "FILED", "received", "0.00"), (dto.VatSettlementId, dto.Status, dto.Basis, dto.PayableAmount));
        Assert.NotNull(dto.FiledAt);
    }

    [Fact]
    public void From_RefusesAMissingPeriod() =>
        Assert.Throws<ArgumentNullException>(() => VatPeriodSettlementDto.From(null!, withCalculation: true));
}
