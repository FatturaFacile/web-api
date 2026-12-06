// <copyright file="InvoiceMatchResolverTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.InvoiceMatching;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Procurement;

using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class InvoiceMatchResolverTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();
    private readonly InvoiceMatchFixtures _data;

    public InvoiceMatchResolverTests()
    {
        _data = new InvoiceMatchFixtures(_harness);
    }

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task RequestCreditNote_KeepsTheRunBlockingAndRecordsTheResolution()
    {
        var run = await BlockedAsync();

        var result = await _harness.Send(new RequestInvoiceMatchCreditNoteCommand(run.Id, "Wrong price", 40m));

        Assert.Equal(InvoiceMatchStatuses.PendingCreditNote, result.Status);
        Assert.True(result.IsBlocking);
        Assert.Single(result.Resolutions!);
    }

    [Fact]
    public async Task Rematch_CreatesANewCurrentRun()
    {
        var run = await BlockedAsync();

        var result = await _harness.Send(new RematchInvoiceMatchCommand(run.Id, "Order fixed"));

        Assert.NotEqual(run.Id, result.Id);
        Assert.True(result.IsCurrent);
    }

    [Fact]
    public async Task PartialResolution_RecordsTheChosenLines()
    {
        var run = await BlockedAsync();
        var line = run.Lines!.First(l => l.IsBlocking).Id;

        var result = await _harness.Send(new ResolveInvoiceMatchPartiallyCommand(run.Id, "Accept", [line.ToString()]));

        Assert.Equal(run.Id, result.Id);
        Assert.Single(result.Resolutions!);
    }

    [Fact]
    public async Task PartialResolution_WithAForeignLineIsRefused()
    {
        var run = await BlockedAsync();

        _ = await Assert.ThrowsAnyAsync<Exception>(() => _harness.Send(new ResolveInvoiceMatchPartiallyCommand(run.Id, "Accept", [Guid.NewGuid().ToString()])));
    }

    [Fact]
    public async Task Override_ReleasesTheRun()
    {
        var run = await BlockedAsync();

        var result = await _harness.Send(new OverrideInvoiceMatchCommand(run.Id, "Approved by the buyer"));

        Assert.Equal(InvoiceMatchStatuses.OverrideApproved, result.Status);
        Assert.False(result.IsBlocking);
        Assert.NotNull(result.ReleasedAt);
    }

    [Fact]
    public async Task Resolutions_OfAMatchedRunAreRefused()
    {
        var (supplier, order, line) = _data.AddOrder();
        _ = _data.AddReceipt(order, line, 10m);
        var (invoice, _) = _data.AddInvoice(supplier);
        var run = await _harness.Send(new RunInvoiceMatchCommand(invoice.Id, order.Id));

        _ = await Assert.ThrowsAnyAsync<Exception>(() => _harness.Send(new OverrideInvoiceMatchCommand(run.Id, "Nothing to release")));
        _ = await Assert.ThrowsAnyAsync<Exception>(() => _harness.Send(new RequestInvoiceMatchCreditNoteCommand(run.Id, "Nothing wrong", null)));
    }

    [Fact]
    public async Task Resolutions_OfUnknownRunsAreNotFound()
    {
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new OverrideInvoiceMatchCommand(Guid.NewGuid(), "Approved by the buyer")));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new RematchInvoiceMatchCommand(Guid.NewGuid(), "Again")));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new RequestInvoiceMatchCreditNoteCommand(Guid.NewGuid(), "Wrong", null)));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new ResolveInvoiceMatchPartiallyCommand(Guid.NewGuid(), "Accept", [Guid.NewGuid().ToString()])));
    }

    private async Task<InvoiceMatchRunDto> BlockedAsync()
    {
        var (supplier, order, line) = _data.AddOrder();
        _ = _data.AddReceipt(order, line, 10m);
        var (invoice, _) = _data.AddInvoice(supplier, unitPrice: 9m);
        return await _harness.Send(new RunInvoiceMatchCommand(invoice.Id, order.Id));
    }
}
