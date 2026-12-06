// <copyright file="GrIrClosingPresenterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.GrIrClosings;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class GrIrClosingPresenterTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public void MapRun_FormatsTheAmountsAndLeavesTheLinesOutWhenNotLoaded()
    {
        var data = new GrIrTestData(_harness);
        var run = data.AddRun("2026-11", 40m, new DateOnly(2026, 11, 30));

        var dto = GrIrClosingPresenter.MapRun(run, null);

        Assert.Equal((run.Id, "2026-11", "posted", "pending", "40.00", 1), (dto.Id, dto.PeriodKey, dto.Status, dto.ReversalStatus, dto.TotalAmount, dto.LineCount));
        Assert.Equal((new DateOnly(2026, 12, 1), "oic", "2010", "2020"), (dto.ReversalDate, dto.AccountingStandard, dto.ClearingAccountCode, dto.AccruedAccountCode));
        Assert.Null(dto.Lines);
        Assert.Null(dto.JournalEntryId);
    }

    [Fact]
    public void MapRun_FormatsTheLinesWithFourAndSixDecimals()
    {
        var data = new GrIrTestData(_harness);
        var (_, line) = data.AddLine(unitPrice: 12.5m);
        var run = data.AddRun("2026-11", 62.5m, new DateOnly(2026, 11, 30));
        var closingLine = data.AddRunLine(run, line, 5m);

        var dto = GrIrClosingPresenter.MapRun(run, [closingLine]);

        var row = Assert.Single(dto.Lines!);
        Assert.Equal(("1.000000", "10.0000", "5.0000", "12.500000", "62.50"), (row.ExchangeRate, row.OrderedQuantity, row.OpenQuantity, row.UnitPrice, row.Amount));
    }

    [Fact]
    public void MapAccrual_FormatsTheCalculatedLine()
    {
        var item = new GrIrOpenItem(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "USD", 0.9m, 10m, 6m, 1m, 2m, 12.5m);
        var accrual = Assert.Single(GrIrAccrualCalculator.Calculate([item]));

        var dto = GrIrClosingPresenter.MapAccrual(accrual);

        Assert.Equal(("USD", "0.900000", "6.0000", "1.0000", "2.0000", "3.0000", "0.0000"), (dto.Currency, dto.ExchangeRate, dto.ReceivedQuantity, dto.ReturnedQuantity, dto.InvoicedQuantity, dto.OpenQuantity, dto.OverInvoicedQuantity));
        Assert.Equal(("12.500000", "37.50", "33.75"), (dto.UnitPrice, dto.Amount, dto.AmountBase));
    }

    [Fact]
    public void Mappers_RejectNullArguments()
    {
        Assert.Throws<ArgumentNullException>(() => GrIrClosingPresenter.MapRun(null!, null));
        Assert.Throws<ArgumentNullException>(() => GrIrClosingPresenter.MapAccrual(null!));
    }
}
