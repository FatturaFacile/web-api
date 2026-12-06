// <copyright file="SalesReturnHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Returns;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Returns;

public sealed class SalesReturnHandlersTests
{
    private readonly ReturnsHarness _returns = new();

    [Fact]
    public async Task Create_FromAnIssuedNoteRecordsARequestedReturn()
    {
        var note = _returns.IssuedNote();
        var line = _returns.Documents.Delivery.AddNoteItem(note, "Widget", quantity: 5m, unitPrice: 10m);
        var command = new CreateSalesReturnCommand
        {
            DeliveryNoteId = Set<Guid?>(note.Id),
            Reason = Set<string?>("Broken"),
            Items = Set<IReadOnlyList<SalesReturnLineInput>?>([new SalesReturnLineInput(line.Id, null, 2m, null, null)]),
        };

        var dto = await _returns.CreateHandler().Handle(command, CancellationToken.None);

        Assert.Equal((SalesReturnStatus.Requested, note.Id, SalesFixtures.Today), (dto.Status, dto.DeliveryNoteId, dto.Date));
        Assert.Equal(2m, Assert.Single(dto.Items!).Quantity);
        _returns.Documents.Sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Create_FromAPostedInvoiceWithAGivenDate()
    {
        var invoice = _returns.PostedInvoice();
        var line = _returns.Documents.AddInvoiceItem(invoice, quantity: 3m);
        var command = new CreateSalesReturnCommand
        {
            InvoiceId = Set<Guid?>(invoice.Id),
            Date = Set<DateOnly?>(new DateOnly(2026, 2, 3)),
            Reason = Set<string?>("Broken"),
            Items = Set<IReadOnlyList<SalesReturnLineInput>?>([new SalesReturnLineInput(null, line.Id, 1m, null, null)]),
        };

        var dto = await _returns.CreateHandler().Handle(command, CancellationToken.None);

        Assert.Equal((invoice.Id, new DateOnly(2026, 2, 3)), (dto.InvoiceId, dto.Date));
    }

    [Fact]
    public async Task Create_RefusesSourcesThatCannotBeReturned()
    {
        var draft = _returns.Documents.Delivery.AddNote("DDT-D");
        var unposted = _returns.Documents.AddInvoice("INV-D");
        var creditNote = _returns.Documents.AddInvoice("CN-1", InvoiceTypes.CreditNote, posted: true);
        var note = _returns.IssuedNote();
        var foreign = _returns.PostedInvoice();

        var onDraft = await Assert.ThrowsAsync<RequestValidationException>(() => _returns.CreateHandler().Handle(Create(note: draft.Id), CancellationToken.None));
        var onUnposted = await Assert.ThrowsAsync<RequestValidationException>(() => _returns.CreateHandler().Handle(Create(invoice: unposted.Id), CancellationToken.None));
        var onCreditNote = await Assert.ThrowsAsync<RequestValidationException>(() => _returns.CreateHandler().Handle(Create(invoice: creditNote.Id), CancellationToken.None));
        var mixed = await Assert.ThrowsAsync<RequestValidationException>(() => _returns.CreateHandler().Handle(Create(note: note.Id, invoice: foreign.Id), CancellationToken.None));
        var neither = await Assert.ThrowsAsync<RequestValidationException>(() => _returns.CreateHandler().Handle(Create(), CancellationToken.None));

        Assert.Contains(CreateSalesReturnCommandHandler.NoteField, onDraft.Errors.Keys);
        Assert.Contains(CreateSalesReturnCommandHandler.InvoiceField, onUnposted.Errors.Keys);
        Assert.Contains(CreateSalesReturnCommandHandler.InvoiceField, onCreditNote.Errors.Keys);
        Assert.Contains(CreateSalesReturnCommandHandler.InvoiceField, mixed.Errors.Keys);
        Assert.Contains(CreateSalesReturnCommandHandler.NoteField, neither.Errors.Keys);
    }

    [Fact]
    public async Task Create_OfUnknownDocumentsIsNotFound()
    {
        await Assert.ThrowsAsync<EntityNotFoundException>(() => _returns.CreateHandler().Handle(Create(note: Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => _returns.CreateHandler().Handle(Create(invoice: Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _returns.CreateHandler().Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Approve_AuthorisesARequestedReturnAndIsIdempotent()
    {
        var salesReturn = _returns.AddReturn();

        var first = await _returns.ApproveHandler().Handle(new ApproveSalesReturnCommand(salesReturn.Id), CancellationToken.None);
        var second = await _returns.ApproveHandler().Handle(new ApproveSalesReturnCommand(salesReturn.Id), CancellationToken.None);

        Assert.Equal((SalesReturnStatus.Approved, SalesReturnStatus.Approved), (first.Status, second.Status));
    }

    [Fact]
    public async Task Approve_ChecksExistenceBeforeThePermission()
    {
        var salesReturn = _returns.AddReturn();
        var viewer = ManagerKit.Viewer();

        await Assert.ThrowsAsync<EntityNotFoundException>(() => _returns.ApproveHandler(viewer).Handle(new ApproveSalesReturnCommand(Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<ForbiddenAccessException>(() => _returns.ApproveHandler(viewer).Handle(new ApproveSalesReturnCommand(salesReturn.Id), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _returns.ApproveHandler().Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Reject_RefusesARequestedReturnWithAReason()
    {
        var salesReturn = _returns.AddReturn();

        var dto = await _returns.RejectHandler().Handle(new RejectSalesReturnCommand(salesReturn.Id, "Out of policy"), CancellationToken.None);

        Assert.Equal((SalesReturnStatus.Rejected, "Out of policy"), (dto.Status, dto.RejectionReason));
    }

    [Fact]
    public async Task Reject_IsGuardedAndChecksExistence()
    {
        var salesReturn = _returns.AddReturn();
        var viewer = ManagerKit.Viewer();

        await Assert.ThrowsAsync<EntityNotFoundException>(() => _returns.RejectHandler().Handle(new RejectSalesReturnCommand(Guid.NewGuid(), "x"), CancellationToken.None));
        await Assert.ThrowsAsync<ForbiddenAccessException>(() => _returns.RejectHandler(viewer).Handle(new RejectSalesReturnCommand(salesReturn.Id, "x"), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _returns.RejectHandler().Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Cancel_CancelsARequestedReturn()
    {
        var salesReturn = _returns.AddReturn();

        var dto = await _returns.CancelHandler().Handle(new CancelSalesReturnCommand(salesReturn.Id), CancellationToken.None);

        Assert.Equal(SalesReturnStatus.Cancelled, dto.Status);
        await Assert.ThrowsAsync<EntityNotFoundException>(() => _returns.CancelHandler().Handle(new CancelSalesReturnCommand(Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _returns.CancelHandler().Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Receive_TakesEveryLineInFullByDefault()
    {
        var salesReturn = _returns.AddReturn(SalesReturnStatus.Approved);
        var first = _returns.AddReturnItem(salesReturn, quantity: 2m);
        var second = _returns.AddReturnItem(salesReturn, quantity: 3m);

        var dto = await _returns.ReceiveHandler().Handle(new ReceiveSalesReturnCommand(salesReturn.Id), CancellationToken.None);

        Assert.Equal(SalesReturnStatus.Received, dto.Status);
        Assert.Equal((2m, 3m), (first.QuantityReceived, second.QuantityReceived));
        Assert.NotNull(dto.ReceivedAt);
    }

    [Fact]
    public async Task Receive_AppliesThePartialQuantityAndTheHandlingOfTheRequest()
    {
        var salesReturn = _returns.AddReturn(SalesReturnStatus.Approved);
        var item = _returns.AddReturnItem(salesReturn, quantity: 4m);
        var untouched = _returns.AddReturnItem(salesReturn, quantity: 1m);
        var command = new ReceiveSalesReturnCommand(salesReturn.Id)
        {
            Items = Set<IReadOnlyList<ReceiveLineInput>?>([new ReceiveLineInput(item.Id, 3m, SalesReturnConditions.Damaged, false)]),
        };

        await _returns.ReceiveHandler().Handle(command, CancellationToken.None);

        Assert.Equal((3m, SalesReturnConditions.Damaged, false), (item.QuantityReceived, item.Condition, item.Restock));
        Assert.Equal(1m, untouched.QuantityReceived);
    }

    [Fact]
    public async Task Receive_RefusesAForeignLineOrAnExcessQuantity()
    {
        var salesReturn = _returns.AddReturn(SalesReturnStatus.Approved);
        var item = _returns.AddReturnItem(salesReturn, quantity: 2m);
        var foreign = new ReceiveSalesReturnCommand(salesReturn.Id) { Items = Set<IReadOnlyList<ReceiveLineInput>?>([new ReceiveLineInput(Guid.NewGuid(), 1m, null, null)]) };
        var excess = new ReceiveSalesReturnCommand(salesReturn.Id) { Items = Set<IReadOnlyList<ReceiveLineInput>?>([new ReceiveLineInput(item.Id, 5m, null, null)]) };

        var foreignError = await Assert.ThrowsAsync<RequestValidationException>(() => _returns.ReceiveHandler().Handle(foreign, CancellationToken.None));
        var excessError = await Assert.ThrowsAsync<RequestValidationException>(() => _returns.ReceiveHandler().Handle(excess, CancellationToken.None));

        Assert.Contains("items.0.id", foreignError.Errors.Keys);
        Assert.Contains("items", excessError.Errors.Keys);
    }

    [Fact]
    public async Task Receive_IsIdempotentAndRefusedBeforeApproval()
    {
        var received = _returns.AddReturn(SalesReturnStatus.Received);
        var requested = _returns.AddReturn();

        var again = await _returns.ReceiveHandler().Handle(new ReceiveSalesReturnCommand(received.Id), CancellationToken.None);

        Assert.Equal(SalesReturnStatus.Received, again.Status);
        await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _returns.ReceiveHandler().Handle(new ReceiveSalesReturnCommand(requested.Id), CancellationToken.None));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => _returns.ReceiveHandler().Handle(new ReceiveSalesReturnCommand(Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _returns.ReceiveHandler().Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Credit_IssuesACreditNoteOnTheInvoiceOfTheReturn()
    {
        var invoice = _returns.PostedInvoice();
        var salesReturn = _returns.AddReturn(SalesReturnStatus.Received, contact: invoice.ContactId, invoice: invoice.Id);
        _returns.AddReturnItem(salesReturn, quantity: 2m, received: 2m, unitPrice: 10m);
        _returns.AddReturnItem(salesReturn, quantity: 1m, received: 0m);

        var dto = await _returns.CreditHandler().Handle(new CreditSalesReturnCommand(salesReturn.Id), CancellationToken.None);

        Assert.Equal((SalesReturnStatus.Credited, invoice.Id), (dto.Status, dto.InvoiceId));
        var creditNote = Assert.Single(_returns.Documents.Invoices.Items, i => i.Id == dto.CreditNoteId);
        Assert.Equal((InvoiceTypes.CreditNote, invoice.Id, invoice.Currency), (creditNote.InvoiceType, creditNote.RelatedInvoiceId, creditNote.Currency));
    }

    [Fact]
    public async Task Credit_FindsTheInvoiceThatBilledTheDeliveryNoteLines()
    {
        var contact = Guid.NewGuid();
        var note = _returns.IssuedNote(contact);
        var noteLine = _returns.Documents.Delivery.AddNoteItem(note, quantity: 2m);
        var invoice = _returns.PostedInvoice(contact);
        var invoiceLine = _returns.Documents.AddInvoiceItem(invoice, quantity: 2m);
        invoiceLine.SetSources(null, noteLine.Id, null);
        var salesReturn = _returns.AddReturn(SalesReturnStatus.Received, contact: contact, note: note.Id);
        _returns.AddReturnItem(salesReturn, quantity: 2m, received: 2m, noteItem: noteLine.Id);

        var dto = await _returns.CreditHandler().Handle(new CreditSalesReturnCommand(salesReturn.Id), CancellationToken.None);

        Assert.Equal((SalesReturnStatus.Credited, invoice.Id), (dto.Status, dto.InvoiceId));
    }

    [Fact]
    public async Task Credit_RefusesWhenNoSingleInvoiceCanBeFound()
    {
        var contact = Guid.NewGuid();
        var note = _returns.IssuedNote(contact);
        var noteLine = _returns.Documents.Delivery.AddNoteItem(note, quantity: 2m);
        var none = _returns.AddReturn(SalesReturnStatus.Received, note: note.Id);
        _returns.AddReturnItem(none, received: 1m, noteItem: noteLine.Id);

        var missing = await Assert.ThrowsAsync<RequestValidationException>(() => _returns.CreditHandler().Handle(new CreditSalesReturnCommand(none.Id), CancellationToken.None));

        foreach (var number in new[] { "INV-A", "INV-B" })
        {
            var invoice = _returns.PostedInvoice(contact, number);
            _returns.Documents.AddInvoiceItem(invoice).SetSources(null, noteLine.Id, null);
        }

        var several = await Assert.ThrowsAsync<RequestValidationException>(() => _returns.CreditHandler().Handle(new CreditSalesReturnCommand(none.Id), CancellationToken.None));

        Assert.Contains(SalesReturnCreditNoteIssuer.InvoiceField, missing.Errors.Keys);
        Assert.Contains(SalesReturnCreditNoteIssuer.InvoiceField, several.Errors.Keys);
    }

    [Fact]
    public async Task Credit_RefusesNothingReceivedAndAnOriginalThatCannotBeCredited()
    {
        var invoice = _returns.PostedInvoice();
        var empty = _returns.AddReturn(SalesReturnStatus.Received, invoice: invoice.Id);
        _returns.AddReturnItem(empty, quantity: 1m, received: 0m);
        var draft = _returns.Documents.AddInvoice("INV-DRAFT");
        var onDraft = _returns.AddReturn(SalesReturnStatus.Received, invoice: draft.Id, number: "RMA-2");
        _returns.AddReturnItem(onDraft, quantity: 1m, received: 1m);
        var gone = _returns.AddReturn(SalesReturnStatus.Received, invoice: Guid.NewGuid(), number: "RMA-3");
        _returns.AddReturnItem(gone, quantity: 1m, received: 1m);

        var nothing = await Assert.ThrowsAsync<RequestValidationException>(() => _returns.CreditHandler().Handle(new CreditSalesReturnCommand(empty.Id), CancellationToken.None));
        var original = await Assert.ThrowsAsync<RequestValidationException>(() => _returns.CreditHandler().Handle(new CreditSalesReturnCommand(onDraft.Id), CancellationToken.None));

        Assert.Contains(SalesReturnCreditNoteIssuer.ItemsField, nothing.Errors.Keys);
        Assert.Contains(SalesReturnCreditNoteIssuer.OriginalField, original.Errors.Keys);
        await Assert.ThrowsAsync<EntityNotFoundException>(() => _returns.CreditHandler().Handle(new CreditSalesReturnCommand(gone.Id), CancellationToken.None));
    }

    [Fact]
    public async Task Credit_IsIdempotentAndRefusedBeforeReceipt()
    {
        var credited = _returns.AddReturn(SalesReturnStatus.Credited);
        var approved = _returns.AddReturn(SalesReturnStatus.Approved);

        var again = await _returns.CreditHandler().Handle(new CreditSalesReturnCommand(credited.Id), CancellationToken.None);

        Assert.Equal(SalesReturnStatus.Credited, again.Status);
        await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _returns.CreditHandler().Handle(new CreditSalesReturnCommand(approved.Id), CancellationToken.None));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => _returns.CreditHandler().Handle(new CreditSalesReturnCommand(Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _returns.CreditHandler().Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task CreditNoteIssuer_RequiresItsArguments()
    {
        var salesReturn = _returns.AddReturn();

        await Assert.ThrowsAsync<ArgumentNullException>(() => _returns.CreditNotes.IssueAsync(null!, [], CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _returns.CreditNotes.IssueAsync(salesReturn, null!, CancellationToken.None));
    }

    [Fact]
    public async Task Get_ReturnsTheReturnOrIsNotFound()
    {
        var salesReturn = _returns.AddReturn();
        var handler = new GetSalesReturnQueryHandler(_returns.Returns, _returns.Assembler);

        var dto = await handler.Handle(new GetSalesReturnQuery(salesReturn.Id), CancellationToken.None);

        Assert.Equal(salesReturn.Id, dto.Id);
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetSalesReturnQuery(Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task List_FiltersByStatusAndCustomerNewestFirstWithTheCustomerName()
    {
        var acme = _returns.Documents.Sales.AddContact("Acme");
        var older = _returns.AddReturn(contact: acme.Id, number: "RMA-1", date: new DateOnly(2026, 1, 1));
        var newer = _returns.AddReturn(contact: acme.Id, number: "RMA-2", date: new DateOnly(2026, 2, 1));
        var other = _returns.AddReturn(SalesReturnStatus.Approved, number: "RMA-3");
        var handler = new ListSalesReturnsQueryHandler(_returns.Returns, _returns.Documents.Sales.Contacts, new GridQuery(new FakeQueryExecutor()), TestMapper.Create());

        var all = await handler.Handle(new ListSalesReturnsQuery(GridRequest.Default), CancellationToken.None);
        var byStatus = await handler.Handle(new ListSalesReturnsQuery(GridRequest.Default, " approved "), CancellationToken.None);
        var byContact = await handler.Handle(new ListSalesReturnsQuery(GridRequest.Default, ContactId: acme.Id), CancellationToken.None);
        var blank = await handler.Handle(new ListSalesReturnsQuery(GridRequest.Default, " "), CancellationToken.None);

        Assert.Equal([other.Id, newer.Id, older.Id], all.Page!.Items.Select(r => r.Id));
        Assert.Equal([other.Id], byStatus.Page!.Items.Select(r => r.Id));
        Assert.Equal([newer.Id, older.Id], byContact.Page!.Items.Select(r => r.Id));
        Assert.Equal("Acme", byContact.Page.Items[0].Contact!.Name);
        Assert.Equal(3, blank.Page!.Total);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task List_AnswersTheColumnValuesWithoutPaging()
    {
        _returns.AddReturn();
        var handler = new ListSalesReturnsQueryHandler(_returns.Returns, _returns.Documents.Sales.Contacts, new GridQuery(new FakeQueryExecutor()), TestMapper.Create());

        var result = await handler.Handle(new ListSalesReturnsQuery(GridRequest.Parse([new("grid_values", ["status"])])), CancellationToken.None);

        Assert.Null(result.Page);
    }

    private static Optional<T> Set<T>(T value) => new(value);

    private static CreateSalesReturnCommand Create(Guid? note = null, Guid? invoice = null) => new()
    {
        DeliveryNoteId = Set<Guid?>(note),
        InvoiceId = Set<Guid?>(invoice),
        Reason = Set<string?>("Broken"),
        Items = Set<IReadOnlyList<SalesReturnLineInput>?>([new SalesReturnLineInput(Guid.NewGuid(), null, 1m, null, null)]),
    };
}
