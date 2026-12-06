// <copyright file="ClearedInvoiceReaderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.InvoiceMatching;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class ClearedInvoiceReaderTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();
    private readonly InvoiceMatchFixtures _data;
    private readonly Guid _supplier;
    private readonly PurchaseOrder _order;
    private readonly PurchaseOrderLine _line;
    private readonly PassiveInvoice _current;

    public ClearedInvoiceReaderTests()
    {
        _data = new InvoiceMatchFixtures(_harness);
        (_supplier, _order, _line) = _data.AddOrder();
        (_current, _) = _data.AddInvoice(_supplier);
    }

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Read_SumsTheQuantitiesAlreadyBilledByOtherClearedInvoices()
    {
        AddCleared(InvoiceMatchStatuses.Matched, 3m);
        AddCleared(InvoiceMatchStatuses.WithinTolerance, 1.25m);
        AddCleared(InvoiceMatchStatuses.OverrideApproved, 2m);
        AddCleared(InvoiceMatchStatuses.Resolved, 0.5m);

        var (quantities, header) = await Reader().ReadAsync(_order.Id, _current.Id, CancellationToken.None);

        Assert.Equal(6.75m, quantities[_line.Id]);
        Assert.Equal(0m, header);
    }

    [Fact]
    public async Task Read_IgnoresTheInvoiceBeingMatchedBlockedRunsSupersededRunsAndOtherOrders()
    {
        _ = _harness.AddMatchLine(_harness.AddMatchRun(_current, _order), _line, 9m);
        AddCleared(InvoiceMatchStatuses.BlockedDiscrepancy, 8m);
        AddCleared(InvoiceMatchStatuses.PendingCreditNote, 7m);
        AddCleared(InvoiceMatchStatuses.Matched, 6m, current: false);
        var (_, otherOrder, otherLine) = _data.AddOrder();
        var (otherInvoice, _) = _data.AddInvoice(_supplier);
        _ = _harness.AddMatchLine(_harness.AddMatchRun(otherInvoice, otherOrder), otherLine, 5m);

        var (quantities, header) = await Reader().ReadAsync(_order.Id, _current.Id, CancellationToken.None);

        Assert.Empty(quantities);
        Assert.Equal(0m, header);
    }

    [Fact]
    public async Task Read_TheValueOfTheLinesBilledOnTheHeaderIsSummedWithTwoDecimals()
    {
        var (invoice, _) = _data.AddInvoice(_supplier);
        var run = _harness.AddMatchRun(invoice, _order);
        AddHeaderLine(run, 2m, 3.333m);
        AddHeaderLine(run, 1m, 0.5m);

        var (quantities, header) = await Reader().ReadAsync(_order.Id, _current.Id, CancellationToken.None);

        Assert.Empty(quantities);
        Assert.Equal(7.17m, header);
    }

    private void AddCleared(string status, decimal quantity, bool current = true)
    {
        var (invoice, _) = _data.AddInvoice(_supplier);
        var run = _harness.AddMatchRun(invoice, _order, status, current);
        _ = _harness.AddMatchLine(run, _line, quantity);
    }

    private void AddHeaderLine(InvoiceMatchingRun run, decimal quantity, decimal unitPrice)
    {
        var line = new InvoiceMatchLine(run.Id, 1, InvoiceMatchLineStatuses.Matched);
        line.AssignTenant(_harness.Tenant);
        line.Link(null, null, "Header");
        line.Record(new InvoiceMatchLineFigures(false, 0m, 0m, 0m, quantity, 0m, unitPrice, 0m, 0m, 0m, 0m, 0m, 0m, 0m), null, null);
        _harness.Repository<InvoiceMatchLine>().Items.Add(line);
    }

    private ClearedInvoiceReader Reader() => _harness.Service<ClearedInvoiceReader>();
}
