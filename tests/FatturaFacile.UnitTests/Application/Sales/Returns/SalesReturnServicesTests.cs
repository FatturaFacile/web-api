// <copyright file="SalesReturnServicesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.Returns;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Returns;

public sealed class SalesReturnServicesTests
{
    private readonly ReturnsHarness _returns = new();

    [Fact]
    public async Task Resolver_PricesANoteLineAsItWasSoldAndDefaultsTheHandling()
    {
        var order = _returns.Documents.Sales.AddOrder("SO-1", SalesOrderStatus.Confirmed);
        var orderLine = _returns.Documents.Sales.AddItem(order, quantity: 5m);
        orderLine.SetAmounts(10m, 450m);
        var note = _returns.IssuedNote();
        var noteLine = _returns.Documents.Delivery.AddNoteItem(note, "Widget", quantity: 5m, unitPrice: 10m, taxRate: 22m, orderItem: orderLine.Id);

        var lines = await _returns.Resolver.ResolveAsync([new SalesReturnLineInput(noteLine.Id, null, 2.00004m, null, null)], note, null, CancellationToken.None);

        var line = Assert.Single(lines);
        Assert.Equal((noteLine.Id, orderLine.Id, "Widget", 2m, 10m, 22m), (line.DeliveryNoteItemId, line.SalesOrderItemId, line.Description, line.Quantity, line.UnitPrice, line.TaxRate));
        Assert.Equal((10m, SalesReturnConditions.Resellable, true), (line.DiscountPercentage, line.Condition, line.Restock));
    }

    [Fact]
    public async Task Resolver_TakesTheHandlingOfTheRequest()
    {
        var note = _returns.IssuedNote();
        var noteLine = _returns.Documents.Delivery.AddNoteItem(note, quantity: 5m);

        var lines = await _returns.Resolver.ResolveAsync([new SalesReturnLineInput(noteLine.Id, null, 1m, SalesReturnConditions.Damaged, false)], note, null, CancellationToken.None);

        Assert.Equal((SalesReturnConditions.Damaged, false, 0m), (lines[0].Condition, lines[0].Restock, lines[0].DiscountPercentage));
    }

    [Fact]
    public async Task Resolver_PricesAnInvoiceLine()
    {
        var invoice = _returns.PostedInvoice();
        var invoiceLine = _returns.Documents.AddInvoiceItem(invoice, "Service", quantity: 3m, unitPrice: 50m, taxRate: 8.1m);

        var lines = await _returns.Resolver.ResolveAsync([new SalesReturnLineInput(null, invoiceLine.Id, 3m, null, null)], null, invoice, CancellationToken.None);

        var line = Assert.Single(lines);
        Assert.Equal((invoiceLine.Id, "Service", 3m, 50m, 8.1m), (line.InvoiceItemId, line.Description, line.Quantity, line.UnitPrice, line.TaxRate));
    }

    [Fact]
    public async Task Resolver_RefusesALineThatIsNotOfTheSourceDocument()
    {
        var note = _returns.IssuedNote();
        var invoice = _returns.PostedInvoice();
        var other = _returns.Documents.Delivery.AddNoteItem(_returns.IssuedNote(), quantity: 5m);

        var noNote = await Assert.ThrowsAsync<RequestValidationException>(() => _returns.Resolver.ResolveAsync([new SalesReturnLineInput(other.Id, null, 1m, null, null)], null, null, CancellationToken.None));
        var foreignNote = await Assert.ThrowsAsync<RequestValidationException>(() => _returns.Resolver.ResolveAsync([new SalesReturnLineInput(other.Id, null, 1m, null, null)], note, null, CancellationToken.None));
        var noInvoice = await Assert.ThrowsAsync<RequestValidationException>(() => _returns.Resolver.ResolveAsync([new SalesReturnLineInput(null, Guid.NewGuid(), 1m, null, null)], null, null, CancellationToken.None));
        var foreignInvoice = await Assert.ThrowsAsync<RequestValidationException>(() => _returns.Resolver.ResolveAsync([new SalesReturnLineInput(null, Guid.NewGuid(), 1m, null, null)], null, invoice, CancellationToken.None));
        var noInvoiceLine = await Assert.ThrowsAsync<RequestValidationException>(() => _returns.Resolver.ResolveAsync([new SalesReturnLineInput(null, null, 1m, null, null)], null, invoice, CancellationToken.None));

        Assert.Contains("items.0.delivery_note_item_id", noNote.Errors.Keys);
        Assert.Contains("items.0.delivery_note_item_id", foreignNote.Errors.Keys);
        Assert.Contains("items.0.invoice_item_id", noInvoice.Errors.Keys);
        Assert.Contains("items.0.invoice_item_id", foreignInvoice.Errors.Keys);
        Assert.Contains("items.0.invoice_item_id", noInvoiceLine.Errors.Keys);
    }

    [Fact]
    public async Task Resolver_RefusesWhatExceedsTheSourceQuantityAcrossLinesAndOpenReturns()
    {
        var note = _returns.IssuedNote();
        var noteLine = _returns.Documents.Delivery.AddNoteItem(note, quantity: 5m);
        var earlier = _returns.AddReturn(SalesReturnStatus.Approved);
        _returns.AddReturnItem(earlier, quantity: 2m, noteItem: noteLine.Id);
        var cancelled = _returns.AddReturn(SalesReturnStatus.Cancelled);
        _returns.AddReturnItem(cancelled, quantity: 100m, noteItem: noteLine.Id);

        var fits = await _returns.Resolver.ResolveAsync([new SalesReturnLineInput(noteLine.Id, null, 3m, null, null)], note, null, CancellationToken.None);
        var split = await Assert.ThrowsAsync<RequestValidationException>(() => _returns.Resolver.ResolveAsync(
            [new SalesReturnLineInput(noteLine.Id, null, 2m, null, null), new SalesReturnLineInput(noteLine.Id, null, 2m, null, null)],
            note,
            null,
            CancellationToken.None));
        var zero = await Assert.ThrowsAsync<RequestValidationException>(() => _returns.Resolver.ResolveAsync([new SalesReturnLineInput(noteLine.Id, null, 0.00001m, null, null)], note, null, CancellationToken.None));

        Assert.Single(fits);
        Assert.Contains("items", split.Errors.Keys);
        Assert.Contains("items", zero.Errors.Keys);
    }

    [Fact]
    public Task Resolver_RequiresTheLines() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => _returns.Resolver.ResolveAsync(null!, null, null, CancellationToken.None));

    [Fact]
    public async Task Registrar_CreatesTheReturnWithItsLinesAndATimelineEntry()
    {
        var note = _returns.IssuedNote();
        var order = Guid.NewGuid();
        note.LinkOrder(order);
        ResolvedReturnLine[] lines = [new(Guid.NewGuid(), null, null, Guid.NewGuid(), "Widget", 2m, 10m, 22m, 5m, SalesReturnConditions.Damaged, false)];

        var created = await _returns.Registrar.RegisterAsync(note, null, SalesFixtures.Today, "Broken", "Please", lines, CancellationToken.None);

        Assert.Equal((note.ContactId, note.Id, order, SalesReturnStatus.Requested, "Please"), (created.ContactId, created.DeliveryNoteId, created.SalesOrderId, created.Status, created.Notes));
        var item = Assert.Single(_returns.ReturnItems.Added);
        Assert.Equal((created.Id, 2m, 10m, SalesReturnConditions.Damaged, false), (item.SalesReturnId, item.Quantity, item.UnitPrice, item.Condition, item.Restock));
        _returns.Documents.Sales.Events.Verify(e => e.RecordAsync(DocumentTypes.SalesReturn, created.Id, "created", null, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Registrar_TakesTheCustomerFromTheInvoiceWhenThereIsNoNote()
    {
        var invoice = _returns.PostedInvoice();

        var created = await _returns.Registrar.RegisterAsync(null, invoice, SalesFixtures.Today, "Broken", null, [], CancellationToken.None);

        Assert.Equal((invoice.ContactId, invoice.Id, null), (created.ContactId, created.InvoiceId, created.DeliveryNoteId));
    }

    [Fact]
    public async Task Registrar_RequiresAReasonAndLines()
    {
        await Assert.ThrowsAsync<ArgumentException>(() => _returns.Registrar.RegisterAsync(null, null, SalesFixtures.Today, " ", null, [], CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _returns.Registrar.RegisterAsync(null, null, SalesFixtures.Today, "Why", null, null!, CancellationToken.None));
    }

    [Fact]
    public async Task Transitions_ApproveRejectAndCancelRecordTheirMove()
    {
        var approved = _returns.AddReturn();
        var rejected = _returns.AddReturn();
        var cancelled = _returns.AddReturn();

        await _returns.Transitions.ApproveAsync(approved, CancellationToken.None);
        await _returns.Transitions.RejectAsync(rejected, "Too late", CancellationToken.None);
        await _returns.Transitions.CancelAsync(cancelled, CancellationToken.None);

        Assert.Equal((SalesReturnStatus.Approved, SalesReturnStatus.Rejected, SalesReturnStatus.Cancelled), (approved.Status, rejected.Status, cancelled.Status));
        Assert.Equal(_returns.Documents.UserId, approved.ApprovedBy);
        _returns.Documents.Sales.Events.Verify(e => e.RecordAsync(DocumentTypes.SalesReturn, It.IsAny<Guid>(), It.IsAny<string>(), null, It.IsAny<CancellationToken>()), Times.Exactly(3));
    }

    [Fact]
    public async Task Transitions_AskingForTheCurrentStatusChangesAndRecordsNothing()
    {
        var approved = _returns.AddReturn(SalesReturnStatus.Approved);
        var rejected = _returns.AddReturn(SalesReturnStatus.Rejected);
        var cancelled = _returns.AddReturn(SalesReturnStatus.Cancelled);

        await _returns.Transitions.ApproveAsync(approved, CancellationToken.None);
        await _returns.Transitions.RejectAsync(rejected, "Again", CancellationToken.None);
        await _returns.Transitions.CancelAsync(cancelled, CancellationToken.None);

        Assert.Equal("No", rejected.RejectionReason);
        _returns.Documents.Sales.Events.Verify(e => e.RecordAsync(It.IsAny<string>(), It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Transitions_RefuseAMoveTheLifecycleDoesNotAllow()
    {
        var received = _returns.AddReturn(SalesReturnStatus.Received);

        await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _returns.Transitions.CancelAsync(received, CancellationToken.None));
        await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _returns.Transitions.ApproveAsync(_returns.AddReturn(SalesReturnStatus.Rejected), CancellationToken.None));
    }

    [Fact]
    public async Task Transitions_RequireTheirArguments()
    {
        var salesReturn = _returns.AddReturn();

        await Assert.ThrowsAsync<ArgumentNullException>(() => _returns.Transitions.ApproveAsync(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _returns.Transitions.RejectAsync(null!, "Why", CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentException>(() => _returns.Transitions.RejectAsync(salesReturn, " ", CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _returns.Transitions.CancelAsync(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Assembler_AddsTheCustomerAndTheLines()
    {
        var customer = _returns.Documents.Sales.AddContact("Acme");
        var salesReturn = _returns.AddReturn(contact: customer.Id);
        _returns.AddReturnItem(salesReturn, quantity: 2m);

        var dto = await _returns.Assembler.AssembleAsync(salesReturn, CancellationToken.None);

        Assert.Equal(customer.Id, dto.Contact!.Id);
        Assert.Equal(2m, Assert.Single(dto.Items!).Quantity);
    }

    [Fact]
    public async Task Assembler_LeavesTheCustomerEmptyWhenItIsNotVisible()
    {
        var dto = await _returns.Assembler.AssembleAsync(_returns.AddReturn(), CancellationToken.None);

        Assert.Null(dto.Contact);
        Assert.Empty(dto.Items!);
    }

    [Fact]
    public async Task Assembler_RequiresAReturn() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _returns.Assembler.AssembleAsync(null!, CancellationToken.None));
}
