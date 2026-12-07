// <copyright file="VatAnnualPeriodDtoTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class VatAnnualPeriodDtoTests
{
    [Fact]
    public void From_MapsTheRowOfASettlement()
    {
        var settlement = new VatSettlement("quarterly", 2026, 2, new DateOnly(2026, 4, 1), new DateOnly(2026, 6, 30), "IT", "EUR", null);
        settlement.ApplyCalculation(new VatSettlementFigures { OutputVat = 220m, InputVat = 110m, NetVatPayable = 110m, NetVatCredit = 1m, PayableAmount = 111m }, null);

        var dto = VatAnnualPeriodDto.From(settlement);

        Assert.Equal((settlement.Id, "2026-Q2", "quarterly", 2, "2026-04-01", "2026-06-30", "calculated"), (dto.SettlementId, dto.SettlementPeriod, dto.PeriodType, dto.Period, dto.PeriodFrom, dto.PeriodTo, dto.Status));
        Assert.Equal((220m, 110m, 110m, 1m, 111m), (dto.OutputVat, dto.InputVat, dto.NetVatPayable, dto.NetVatCredit, dto.PayableAmount));
    }

    [Fact]
    public void From_RefusesAMissingSettlement() =>
        Assert.Throws<ArgumentNullException>(() => VatAnnualPeriodDto.From(null!));
}
