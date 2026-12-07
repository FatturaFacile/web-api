// <copyright file="TaxSettlementF24DtoTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class TaxSettlementF24DtoTests
{
    [Theory]
    [InlineData("monthly", 3, "6003", "2026-04-16")]
    [InlineData("monthly", 12, "6012", "2027-01-16")]
    [InlineData("quarterly", 1, "6031", "2026-04-16")]
    [InlineData("quarterly", 3, "6033", "2026-10-16")]
    [InlineData("quarterly", 4, "6099", "2027-03-16")]
    public void From_BuildsTheTaxCodeAndTheDueDate(string type, int period, string taxCode, string due)
    {
        var range = VatPeriodRange.Calendar(type, 2026, period)!;
        var settlement = new VatSettlement(type, 2026, period, range.From, range.To, "IT", "EUR", null);
        settlement.ApplyCalculation(new VatSettlementFigures { PayableAmount = 108.5m, InterestAmount = 1m }, null);

        var dto = TaxSettlementF24Dto.From(settlement);

        Assert.Equal((settlement.Id, taxCode, due, "108.50", "1.00", "EUR"), (dto.SettlementId, dto.TaxCode, dto.DueDate, dto.Amount, dto.InterestAmount, dto.Currency));
        Assert.Equal((type, 2026, period, settlement.SettlementPeriod), (dto.PeriodType, dto.Year, dto.Period, dto.ReferencePeriod));
    }

    [Fact]
    public void From_RefusesAMissingSettlement() =>
        Assert.Throws<ArgumentNullException>(() => TaxSettlementF24Dto.From(null!));
}
