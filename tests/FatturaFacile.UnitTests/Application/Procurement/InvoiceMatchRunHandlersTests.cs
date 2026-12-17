// <copyright file="InvoiceMatchRunHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.InvoiceMatching;
using FatturaFacile.Domain.Procurement;

using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class InvoiceMatchRunHandlersTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();
    private readonly InvoiceMatchFixtures _data;

    public InvoiceMatchRunHandlersTests()
    {
        _data = new InvoiceMatchFixtures(_harness);
    }

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Run_WithTheOrderedGoodsReceived_IsMatchedAndSaved()
    {
        var (supplier, order, line) = _data.AddOrder();
        _ = _data.AddReceipt(order, line, 10m);
        var (invoice, _) = _data.AddInvoice(supplier);

        var run = await _harness.Send(new RunInvoiceMatchCommand(invoice.Id, order.Id));

        Assert.Equal(InvoiceMatchStatuses.Matched, run.Status);
        Assert.False(run.IsBlocking);
        Assert.True(run.IsCurrent);
        Assert.Equal(order.Id, run.PurchaseOrderId);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.AtLeastOnce);
    }

    [Fact]
    public async Task Run_WithAHigherPrice_IsBlocked()
    {
        var (supplier, order, line) = _data.AddOrder();
        _ = _data.AddReceipt(order, line, 10m);
        var (invoice, _) = _data.AddInvoice(supplier, unitPrice: 9m);

        var run = await _harness.Send(new RunInvoiceMatchCommand(invoice.Id, order.Id));

        Assert.Equal(InvoiceMatchStatuses.BlockedDiscrepancy, run.Status);
        Assert.True(run.IsBlocking);
        Assert.True(run.DiscrepancyCount > 0);
    }

    [Fact]
    public async Task Run_Again_ReplacesTheCurrentRun()
    {
        var (supplier, order, line) = _data.AddOrder();
        _ = _data.AddReceipt(order, line, 10m);
        var (invoice, _) = _data.AddInvoice(supplier);

        var first = await _harness.Send(new RunInvoiceMatchCommand(invoice.Id, order.Id));
        var second = await _harness.Send(new RunInvoiceMatchCommand(invoice.Id, order.Id));

        var runs = _harness.Repository<InvoiceMatchingRun>().Items;
        Assert.Equal(2, runs.Count);
        Assert.Single(runs, r => r.IsCurrent);
        Assert.NotEqual(first.Id, second.Id);
    }

    [Fact]
    public async Task Run_OfACreditNote_IsRefused()
    {
        var (supplier, order, _) = _data.AddOrder();
        var (invoice, _) = _data.AddInvoice(supplier, documentType: "TD04");

        _ = await Assert.ThrowsAnyAsync<Exception>(() => _harness.Send(new RunInvoiceMatchCommand(invoice.Id, order.Id)));
    }

    [Fact]
    public async Task Run_WithAnOrderOfAnotherSupplier_IsRefused()
    {
        var (_, order, _) = _data.AddOrder();
        var (otherSupplier, _, _) = _data.AddOrder();
        var (invoice, _) = _data.AddInvoice(otherSupplier);

        _ = await Assert.ThrowsAnyAsync<Exception>(() => _harness.Send(new RunInvoiceMatchCommand(invoice.Id, order.Id)));
    }

    [Fact]
    public async Task Run_WithoutAnOrderOrAReference_IsEvaluatedWithoutOrder()
    {
        var supplier = _harness.AddSupplier("NO-ORDER").Id;
        var (invoice, _) = _data.AddInvoice(supplier);

        var run = await _harness.Send(new RunInvoiceMatchCommand(invoice.Id, null));

        Assert.Null(run.PurchaseOrderId);
        Assert.NotEmpty(run.Status);
    }

    [Fact]
    public async Task Batch_MatchesTheInvoicesWithoutARunOnce()
    {
        var (supplier, order, line) = _data.AddOrder();
        _ = _data.AddReceipt(order, line, 10m);
        _ = _data.AddInvoice(supplier);

        var first = await _harness.Send(new RunInvoiceMatchBatchCommand(supplier, 10, true));
        var second = await _harness.Send(new RunInvoiceMatchBatchCommand(null, null, null));

        Assert.Equal(1, first.Processed);
        Assert.Equal(first.Processed, first.RunIds.Count);
        Assert.Equal(0, second.Processed);
    }

    [Fact]
    public async Task Handlers_RejectNullRequests()
    {
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Handler<RunInvoiceMatchCommand, InvoiceMatchRunDto>().Handle(null!, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Handler<RunInvoiceMatchBatchCommand, InvoiceMatchBatchSummary>().Handle(null!, CancellationToken.None));
    }
}
