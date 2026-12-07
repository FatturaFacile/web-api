// <copyright file="WithholdingSettlementF24DtoTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Withholding;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class WithholdingSettlementF24DtoTests
{
    private readonly WithholdingHarness _harness = new();

    [Fact]
    public void From_AddsUpTheLinesByTaxCode()
    {
        var settlement = _harness.AddSettlement(withheld: 200m);
        _harness.Lines.Items.Add(Line(settlement, "1040", 50m));
        _harness.Lines.Items.Add(Line(settlement, "1038", 30m));

        var dto = WithholdingSettlementF24Dto.From(settlement, [.. _harness.Lines.Items]);

        Assert.Equal((settlement.Id, 2026, 3, "2026-03", "2026-04-16", "EUR", "200.00"), (dto.SettlementId, dto.Year, dto.Month, dto.ReferencePeriod, dto.DueDate, dto.Currency, dto.TotalAmount));
        Assert.Equal([("1038", "2026-03", "30.00"), ("1040", "2026-03", "250.00")], dto.Rows.Select(r => (r.TaxCode, r.ReferencePeriod, r.Amount)));
    }

    [Fact]
    public void From_LeavesOutTheLinesWithoutATaxCode()
    {
        var settlement = _harness.AddSettlement(withheld: 200m, f24Code: null);

        var dto = WithholdingSettlementF24Dto.From(settlement, [.. _harness.Lines.Items]);

        Assert.Empty(dto.Rows);
        Assert.Equal("0.00", dto.TotalAmount);
    }

    [Fact]
    public void From_RejectsMissingArguments()
    {
        var settlement = _harness.AddSettlement();

        _ = Assert.Throws<ArgumentNullException>(() => WithholdingSettlementF24Dto.From(null!, []));
        _ = Assert.Throws<ArgumentNullException>(() => WithholdingSettlementF24Dto.From(settlement, null!));
    }

    private static WithholdingSettlementLine Line(WithholdingSettlement settlement, string code, decimal withheld) =>
        new(settlement.Id, Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "FT-2", new DateOnly(2026, 3, 11), "RT01", new WithholdingLineAmounts("A", code, withheld * 6, withheld * 5, 20m, withheld, DetailAssumed: false));
}
