// <copyright file="InvoiceMatchReadHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.InvoiceMatching;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Procurement;

using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class InvoiceMatchReadHandlersTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();
    private readonly InvoiceMatchFixtures _data;

    public InvoiceMatchReadHandlersTests()
    {
        _data = new InvoiceMatchFixtures(_harness);
    }

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Get_ReturnsTheRunWithItsLines()
    {
        var (_, _, _, run) = await RunAsync();

        var dto = await _harness.Send(new GetInvoiceMatchRunQuery(run.Id));

        Assert.Equal(run.Id, dto.Id);
        Assert.NotEmpty(dto.Lines!);
    }

    [Fact]
    public async Task Get_AnUnknownRunIsNotFound() =>
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new GetInvoiceMatchRunQuery(Guid.NewGuid())));

    [Fact]
    public async Task GrIr_ReturnsTheClearingFigures()
    {
        var (_, _, _, run) = await RunAsync();

        var dto = await _harness.Send(new GetInvoiceMatchGrIrQuery(run.Id));

        Assert.NotNull(dto.ExpectedClearingAmount);
        Assert.NotNull(dto.OpenBalance);
        Assert.NotNull(dto.Receipts);
    }

    [Fact]
    public async Task GrIr_ReadsTheAccrualAndTheClearingFromTheJournal()
    {
        var (_, order, invoice, run) = await RunAsync();
        var inventory = Account("1200");
        var clearing = Account("2010");
        var payables = Account("2000");
        var receipt = new PurchaseReceipt(order, "RCV-J", new DateOnly(2026, 11, 3), Guid.NewGuid());
        receipt.AssignTenant(_harness.Tenant);
        _harness.Repository<PurchaseReceipt>().Items.Add(receipt);
        Book(JournalTypes.GoodsReceiptSource, receipt.Id, new DateOnly(2026, 11, 3), (inventory, 100m, 0m), (clearing, 0m, 100m));
        Book(JournalTypes.VendorInvoiceSource, invoice, new DateOnly(2026, 11, 9), (clearing, 60m, 0m), (payables, 0m, 60m));

        var dto = await _harness.Send(new GetInvoiceMatchGrIrQuery(run.Id));

        Assert.Equal(("100.00", "60.00", "40.00"), (dto.AccruedAmount, dto.ClearedAmount, dto.OpenBalance));
        var accrual = Assert.Single(dto.Receipts, r => r.ReceiptId == receipt.Id);
        Assert.Equal(("RCV-J", "100.00", 2), (accrual.ReceiptNumber, accrual.ClearingAmount, accrual.Lines.Count));
        Assert.Equal("60.00", dto.Invoice!.ClearingAmount);
    }

    [Fact]
    public async Task GrIr_AnUnknownRunIsNotFound() =>
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new GetInvoiceMatchGrIrQuery(Guid.NewGuid())));

    [Fact]
    public async Task History_ListsEveryRunOfTheInvoice()
    {
        var (_, order, invoice, _) = await RunAsync();
        _ = await _harness.Send(new RunInvoiceMatchCommand(invoice, order));

        var history = await _harness.Send(new ListInvoiceMatchHistoryQuery(invoice));

        Assert.Equal(2, history.Count);
    }

    [Fact]
    public async Task History_OfAnUnknownInvoiceIsNotFound() =>
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new ListInvoiceMatchHistoryQuery(Guid.NewGuid())));

    [Fact]
    public async Task Summary_CountsTheCurrentRuns()
    {
        _ = await RunAsync();
        _ = await RunAsync(price: 9m);

        var summary = await _harness.Send(new SummarizeInvoiceMatchingQuery());

        Assert.Equal(2, summary.Total);
        Assert.Equal(1, summary.BlockedCount);
        Assert.Equal(1, summary.ByStatus[InvoiceMatchStatuses.Matched]);
    }

    [Fact]
    public async Task List_FiltersAndPages()
    {
        var (supplier, _, _, _) = await RunAsync();
        _ = await RunAsync(price: 9m);

        var all = await _harness.Send(new ListInvoiceMatchRunsQuery(new FatturaFacile.Application.Grid.GridRequest()));
        var blocked = await _harness.Send(new ListInvoiceMatchRunsQuery(new FatturaFacile.Application.Grid.GridRequest(), Queue: "blocked"));
        var bySupplier = await _harness.Send(new ListInvoiceMatchRunsQuery(new FatturaFacile.Application.Grid.GridRequest(), SupplierId: supplier.ToString()));
        var byStatus = await _harness.Send(new ListInvoiceMatchRunsQuery(new FatturaFacile.Application.Grid.GridRequest(), Status: InvoiceMatchStatuses.Matched));

        Assert.Equal(2, all.Page!.Items.Count);
        Assert.Single(blocked.Page!.Items);
        Assert.Single(bySupplier.Page!.Items);
        Assert.Single(byStatus.Page!.Items);
    }

    private async Task<(Guid Supplier, Guid Order, Guid Invoice, InvoiceMatchRunDto Run)> RunAsync(decimal price = 5m)
    {
        var (supplier, order, line) = _data.AddOrder();
        _ = _data.AddReceipt(order, line, 10m);
        var (invoice, _) = _data.AddInvoice(supplier, unitPrice: price);
        return (supplier, order.Id, invoice.Id, await _harness.Send(new RunInvoiceMatchCommand(invoice.Id, order.Id)));
    }

    private LedgerAccount Account(string code)
    {
        var account = new LedgerAccount(code, "Account " + code, LedgerAccountTypes.Asset, NormalBalances.Debit);
        _harness.Repository<LedgerAccount>().Items.Add(account);
        return account;
    }

    private void Book(string source, Guid sourceId, DateOnly date, params (LedgerAccount Account, decimal Debit, decimal Credit)[] lines)
    {
        var entry = new JournalEntry(Guid.NewGuid(), "JE-" + source, date, date, "Entry", JournalTypes.StatutoryLedger, JournalTypes.Standard);
        entry.LinkSource(source, sourceId, null, null, null, null);
        _harness.Repository<JournalEntry>().Items.Add(entry);
        var number = 0;
        foreach (var (account, debit, credit) in lines)
        {
            number++;
            _harness.Repository<JournalLine>().Items.Add(new JournalLine(entry.Id, date, number, account.Id, "Line", debit, credit, "EUR", 1m, null, null));
        }
    }
}
