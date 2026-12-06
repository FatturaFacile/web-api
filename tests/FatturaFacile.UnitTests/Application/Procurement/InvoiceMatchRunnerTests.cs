// <copyright file="InvoiceMatchRunnerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.InvoiceMatching;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class InvoiceMatchRunnerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();
    private readonly InvoiceMatchFixtures _data;

    public InvoiceMatchRunnerTests()
    {
        _data = new InvoiceMatchFixtures(_harness);
    }

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Run_MatchesAnInvoiceAgainstTheNamedOrder()
    {
        var (supplier, order, line) = _data.AddOrder();
        _ = _data.AddReceipt(order, line, 10m);
        var (invoice, _) = _data.AddInvoice(supplier);

        var run = await Runner().RunAsync(invoice.Id, order.Id, MatchTriggers.Manual, _harness.ActingUser, CancellationToken.None);

        Assert.Equal((InvoiceMatchStatuses.Matched, order.Id, "explicit", _harness.ActingUser), (run.Status, run.PurchaseOrderId, run.ReferenceSource, run.EvaluatedBy));
        Assert.Equal(run, await Runner().CurrentRunAsync(invoice.Id, CancellationToken.None));
    }

    [Fact]
    public async Task Run_BlocksAnInvoiceThatBillsMoreThanWasOrdered()
    {
        var (supplier, order, line) = _data.AddOrder();
        _ = _data.AddReceipt(order, line, 10m);
        var (invoice, _) = _data.AddInvoice(supplier, unitPrice: 9m);

        var run = await Runner().RunAsync(invoice.Id, order.Id, MatchTriggers.Auto, null, CancellationToken.None);

        Assert.True(run.IsBlocking);
        Assert.Equal(InvoiceMatchStatuses.BlockedDiscrepancy, run.Status);
        Assert.NotEmpty(_harness.Repository<InvoiceMatchLine>().Items);
    }

    [Fact]
    public async Task Run_WithoutAnOrderTheInvoiceIsBlockedAsUnmatched()
    {
        var (supplier, _, _) = _data.AddOrder(1m, 1m);
        var (invoice, _) = _data.AddInvoice(supplier, 3m, 77m);

        var run = await Runner().RunAsync(invoice.Id, null, MatchTriggers.Auto, null, CancellationToken.None);

        Assert.Null(run.PurchaseOrderId);
        Assert.Equal(PurchaseOrderResolution.NoSource, run.ReferenceSource);
        Assert.True(run.IsBlocking);
    }

    [Theory]
    [InlineData(InvoiceMatchStatuses.OverrideApproved)]
    [InlineData(InvoiceMatchStatuses.Resolved)]
    public async Task Run_AnUnattendedTriggerKeepsADecidedRunButAManualOneReplacesIt(string decided)
    {
        var (supplier, order, line) = _data.AddOrder();
        _ = _data.AddReceipt(order, line, 10m);
        var (invoice, _) = _data.AddInvoice(supplier);
        var existing = _harness.AddMatchRun(invoice, order, decided);

        var kept = await Runner().RunAsync(invoice.Id, order.Id, MatchTriggers.Batch, null, CancellationToken.None);
        var replaced = await Runner().RunAsync(invoice.Id, order.Id, MatchTriggers.Manual, null, CancellationToken.None);

        Assert.Same(existing, kept);
        Assert.NotSame(existing, replaced);
        Assert.False(existing.IsCurrent);
    }

    [Fact]
    public async Task Run_AnUnknownInvoiceIsARuleViolation()
    {
        var exception = await Assert.ThrowsAsync<RequestValidationException>(() => Runner().RunAsync(Guid.NewGuid(), null, MatchTriggers.Manual, null, CancellationToken.None));

        Assert.Contains("passive_invoice_id", exception.Errors.Keys);
    }

    [Fact]
    public async Task Run_ACreditNoteIsARuleViolation()
    {
        var (supplier, _, _) = _data.AddOrder();
        var (credit, _) = _data.AddInvoice(supplier, documentType: "TD04");

        var exception = await Assert.ThrowsAsync<RequestValidationException>(() => Runner().RunAsync(credit.Id, null, MatchTriggers.Manual, null, CancellationToken.None));

        Assert.Contains("passive_invoice_id", exception.Errors.Keys);
    }

    [Fact]
    public async Task Run_AnOrderOfAnotherSupplierIsARuleViolation()
    {
        var (_, foreignOrder, _) = _data.AddOrder();
        var (supplier, _, _) = _data.AddOrder();
        var (invoice, _) = _data.AddInvoice(supplier);

        var exception = await Assert.ThrowsAsync<RequestValidationException>(() => Runner().RunAsync(invoice.Id, foreignOrder.Id, MatchTriggers.Manual, null, CancellationToken.None));

        Assert.Contains("purchase_order_id", exception.Errors.Keys);
    }

    [Fact]
    public async Task CurrentRun_IsTheLatestCurrentOneOrNone()
    {
        var (supplier, order, _) = _data.AddOrder();
        var (invoice, _) = _data.AddInvoice(supplier);
        Assert.Null(await Runner().CurrentRunAsync(invoice.Id, CancellationToken.None));
        _ = _harness.AddMatchRun(invoice, order, current: false, at: _harness.Now.AddHours(-2));
        var older = _harness.AddMatchRun(invoice, order, at: _harness.Now.AddHours(-1));
        var newer = _harness.AddMatchRun(invoice, order, at: _harness.Now);

        var current = await Runner().CurrentRunAsync(invoice.Id, CancellationToken.None);

        Assert.Same(newer, current);
        Assert.NotSame(older, current);
    }

    [Fact]
    public Task Run_RejectsAMissingTrigger() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Runner().RunAsync(Guid.NewGuid(), null, null!, null, CancellationToken.None));

    private InvoiceMatchRunner Runner() => _harness.Service<InvoiceMatchRunner>();
}
