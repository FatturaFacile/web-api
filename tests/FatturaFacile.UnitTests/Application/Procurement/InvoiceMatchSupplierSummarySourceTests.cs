// <copyright file="InvoiceMatchSupplierSummarySourceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.InvoiceMatching;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class InvoiceMatchSupplierSummarySourceTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();
    private readonly InvoiceMatchFixtures _data;

    public InvoiceMatchSupplierSummarySourceTests()
    {
        _data = new InvoiceMatchFixtures(_harness);
    }

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Summarize_CountsTheRunsAndTheBlockedOnes()
    {
        var (supplier, order, line) = _data.AddOrder();
        _ = _data.AddReceipt(order, line, 10m);
        var (good, _) = _data.AddInvoice(supplier);
        var (bad, _) = _data.AddInvoice(supplier, unitPrice: 9m);
        _ = await _harness.Send(new RunInvoiceMatchCommand(good.Id, order.Id));
        _ = await _harness.Send(new RunInvoiceMatchCommand(bad.Id, order.Id));

        // The save interceptor stamps the creation time in production; the in-memory repositories do not.
        foreach (var run in _harness.Repository<InvoiceMatchingRun>().Items)
        {
            ProcurementHarness.SetProperty(run, nameof(InvoiceMatchingRun.CreatedAt), _harness.Now);
        }

        var source = _harness.Service<InvoiceMatchSupplierSummarySource>();

        var summary = await source.SummarizeAsync(supplier, new ProcurementPeriod(new DateOnly(2000, 1, 1), new DateOnly(2100, 1, 1)), CancellationToken.None);

        Assert.Equal(2, summary.Total);
        Assert.Equal(1, summary.Blocked);
    }

    [Fact]
    public async Task Summarize_OfASupplierWithoutRunsIsEmpty()
    {
        var source = _harness.Service<InvoiceMatchSupplierSummarySource>();

        var summary = await source.SummarizeAsync(Guid.NewGuid(), new ProcurementPeriod(new DateOnly(2000, 1, 1), new DateOnly(2100, 1, 1)), CancellationToken.None);

        Assert.Equal(0, summary.Total);
    }

    [Fact]
    public async Task Summarize_RejectsANullPeriod() =>
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Service<InvoiceMatchSupplierSummarySource>().SummarizeAsync(Guid.NewGuid(), null!, CancellationToken.None));
}
