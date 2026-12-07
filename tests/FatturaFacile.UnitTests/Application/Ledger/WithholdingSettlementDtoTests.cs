// <copyright file="WithholdingSettlementDtoTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Withholding;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class WithholdingSettlementDtoTests
{
    private readonly WithholdingHarness _harness = new();

    [Fact]
    public void From_WithoutLinesLeavesThemOut()
    {
        var settlement = _harness.AddSettlement();

        var dto = WithholdingSettlementDto.From(settlement, null);

        Assert.Equal((settlement.Id, 2026, 3, "EUR", "200.00", "200.00", "2026-04-16", "calculated", null, null), (dto.Id, dto.Year, dto.Month, dto.Currency, dto.TotalWithheld, dto.TotalF24, dto.DueDate, dto.Status, dto.PaymentDate, dto.PaymentJournalId));
        Assert.Null(dto.Lines);
    }

    [Fact]
    public void From_WithLinesMapsThem()
    {
        var settlement = _harness.AddSettlement();

        var dto = WithholdingSettlementDto.From(settlement, [.. _harness.Lines.Items]);

        Assert.Equal("1040", Assert.Single(dto.Lines!).F24Code);
    }

    [Fact]
    public void From_APaidSettlementShowsThePayment()
    {
        var settlement = _harness.AddSettlement();
        var journal = Guid.NewGuid();
        settlement.MarkPaid(new DateOnly(2026, 4, 16), null, journal);

        var dto = WithholdingSettlementDto.From(settlement, []);

        Assert.Equal(("paid", "2026-04-16", journal), (dto.Status, dto.PaymentDate, dto.PaymentJournalId));
        Assert.Empty(dto.Lines!);
    }

    [Fact]
    public void From_RejectsAMissingSettlement() =>
        Assert.Throws<ArgumentNullException>(() => WithholdingSettlementDto.From(null!, null));
}
