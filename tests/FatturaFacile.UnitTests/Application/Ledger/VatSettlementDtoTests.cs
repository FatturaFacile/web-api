// <copyright file="VatSettlementDtoTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class VatSettlementDtoTests
{
    [Fact]
    public void From_MapsACalculatedSettlement()
    {
        var settlement = Calculated();

        var dto = VatSettlementDto.From(settlement);

        Assert.Equal((settlement.Id, "2026-03", "calculated", "2026-03-01", "2026-03-31", "IT", "EUR"), (dto.Id, dto.SettlementPeriod, dto.Status, dto.PeriodFrom, dto.PeriodTo, dto.Country, dto.Currency));
        Assert.Equal((220m, 110m, 100m, 5m), (dto.OutputVatAmount, dto.InputVatAmount, dto.NetVatPayable, dto.NetVatCredit));
        Assert.Equal(("1000.00", "900.00", "1220.00", "100.00", "500.00", "10.00", "7.00", "1.00", "108.00"), (dto.Turnover, dto.TaxableTurnover, dto.GrossTurnover, dto.ExemptTurnover, dto.PassiveOperations, dto.PreviousCredit, dto.PreviousDebit, dto.InterestAmount, dto.PayableAmount));
        Assert.Equal(("2.00", "0.5000", "3.0000", "4.0000", true), (dto.AcquisitionTaxBase, dto.AcquisitionTaxAmount, dto.GrossInputVatForfeited, dto.FlatRateAdjustmentAmount, dto.BelowMinimumPayment));
        Assert.Equal((JsonValueKind.Array, JsonValueKind.Array, JsonValueKind.Array), (dto.RateBreakdown.ValueKind, dto.EstvBoxes.ValueKind, dto.Warnings.ValueKind));
        Assert.Equal((null, null, null, null, null), (dto.PostedAt, dto.PaidAt, dto.PaymentDate, dto.PaymentJournalId, dto.SettlementJournalId));
    }

    [Fact]
    public void From_MapsAPaidSettlement()
    {
        var settlement = Calculated();
        var posted = Guid.NewGuid();
        var payment = Guid.NewGuid();
        settlement.MarkPosted(posted, new DateTime(2026, 4, 1, 8, 0, 0, DateTimeKind.Utc), null);
        settlement.MarkPaid(new DateOnly(2026, 4, 16), new DateTime(2026, 4, 16, 9, 0, 0, DateTimeKind.Utc), null, payment);

        var dto = VatSettlementDto.From(settlement);

        Assert.Equal(("paid", posted, payment, "2026-04-16"), (dto.Status, dto.SettlementJournalId, dto.PaymentJournalId, dto.PaymentDate));
        Assert.StartsWith("2026-04-01T08:00:00", dto.PostedAt, StringComparison.Ordinal);
        Assert.StartsWith("2026-04-16T09:00:00", dto.PaidAt, StringComparison.Ordinal);
    }

    [Fact]
    public void From_ReadsEmptyJsonColumnsAsEmptyArrays()
    {
        var settlement = Calculated(new VatSettlementFigures { RateBreakdownJson = string.Empty, WarningsJson = " ", EstvBoxesJson = "[]" });

        var dto = VatSettlementDto.From(settlement);

        Assert.Equal((0, 0, 0), (dto.RateBreakdown.GetArrayLength(), dto.Warnings.GetArrayLength(), dto.EstvBoxes.GetArrayLength()));
    }

    [Fact]
    public void From_RefusesAMissingSettlement() =>
        Assert.Throws<ArgumentNullException>(() => VatSettlementDto.From(null!));

    [Fact]
    public void Two_AndFour_FormatWithTheInvariantCulture() =>
        Assert.Equal(("1234.50", "1234.5000"), (VatSettlementDto.Two(1234.5m), VatSettlementDto.Four(1234.5m)));

    private static VatSettlement Calculated(VatSettlementFigures? figures = null)
    {
        var settlement = new VatSettlement("monthly", 2026, 3, new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31), "IT", "EUR", null);
        settlement.ApplyCalculation(
            figures ?? new VatSettlementFigures
            {
                OutputVat = 220m,
                InputVat = 110m,
                PriorCreditUsed = 10m,
                NetVatPayable = 100m,
                NetVatCredit = 5m,
                Turnover = 1000m,
                TaxableTurnover = 900m,
                GrossTurnover = 1220m,
                ExemptTurnover = 100m,
                PassiveOperations = 500m,
                PreviousDebit = 7m,
                InterestAmount = 1m,
                PayableAmount = 108m,
                BelowMinimumPayment = true,
                AcquisitionTaxBase = 2m,
                AcquisitionTaxAmount = 0.5m,
                GrossInputVatForfeited = 3m,
                FlatRateAdjustmentAmount = 4m,
            },
            null);
        return settlement;
    }
}
