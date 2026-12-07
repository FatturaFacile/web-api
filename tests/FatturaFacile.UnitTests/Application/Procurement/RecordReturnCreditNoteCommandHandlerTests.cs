// <copyright file="RecordReturnCreditNoteCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class RecordReturnCreditNoteCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_LinksTheCreditNoteDocumentAndCreditsTheReturn()
    {
        var (order, line) = Goods();
        var purchaseReturn = _harness.AddPurchaseReturn(order, line);
        var document = _harness.AddSupplierDocument(order.SupplierId);

        var dto = await Record(purchaseReturn.Id, new CreditNoteInput { PassiveInvoiceId = document.Id });

        Assert.Equal((PurchaseReturnStatuses.Credited, (Guid?)document.Id, "CN-100"), (dto.Status, purchaseReturn.CreditNotePassiveInvoiceId, purchaseReturn.CreditNoteReference));
        _ = Assert.Single(dto.Lines!);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_AReferenceAloneCreditsTheReturn()
    {
        var (order, line) = Goods();
        var purchaseReturn = _harness.AddPurchaseReturn(order, line);

        var dto = await Record(purchaseReturn.Id, new CreditNoteInput { CreditNoteReference = " CN-ABC " });

        Assert.Equal((PurchaseReturnStatuses.Credited, null, "CN-ABC"), (dto.Status, purchaseReturn.CreditNotePassiveInvoiceId, purchaseReturn.CreditNoteReference));
    }

    [Fact]
    public async Task Handle_AnExplicitReferenceWinsOverTheNumberOfTheDocument()
    {
        var (order, line) = Goods();
        var purchaseReturn = _harness.AddPurchaseReturn(order, line);
        var document = _harness.AddSupplierDocument(order.SupplierId);

        _ = await Record(purchaseReturn.Id, new CreditNoteInput { PassiveInvoiceId = document.Id, CreditNoteReference = "MY-REF" });

        Assert.Equal("MY-REF", purchaseReturn.CreditNoteReference);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Handle_NeedsTheDocumentOrTheReference(string? reference)
    {
        var (order, line) = Goods();
        var purchaseReturn = _harness.AddPurchaseReturn(order, line);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Record(purchaseReturn.Id, new CreditNoteInput { CreditNoteReference = reference }));

        Assert.Equal(["passive_invoice_id"], error.Errors.Keys);
        Assert.Equal(PurchaseReturnStatuses.CreditRequested, purchaseReturn.Status);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Handle_RefusesAReturnThatDoesNotWaitForCredit(bool alreadyCredited)
    {
        var (order, line) = Goods();
        var purchaseReturn = _harness.AddPurchaseReturn(order, line, credit: alreadyCredited);
        if (alreadyCredited)
        {
            purchaseReturn.RecordCreditNote(null, "CN-OLD");
        }

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Record(purchaseReturn.Id, new CreditNoteInput { CreditNoteReference = "CN-1" }));

        Assert.Equal(["status"], error.Errors.Keys);
        Assert.Contains(purchaseReturn.Status, error.Errors["status"][0], StringComparison.Ordinal);
    }

    [Fact]
    public async Task Handle_RefusesADocumentThatIsNotACreditNote()
    {
        var (order, line) = Goods();
        var purchaseReturn = _harness.AddPurchaseReturn(order, line);
        var invoice = _harness.AddSupplierDocument(order.SupplierId, "TD01", "INV-1");

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Record(purchaseReturn.Id, new CreditNoteInput { PassiveInvoiceId = invoice.Id }));

        Assert.Equal(["passive_invoice_id"], error.Errors.Keys);
        Assert.Equal(PurchaseReturnStatuses.CreditRequested, purchaseReturn.Status);
    }

    [Fact]
    public async Task Handle_RefusesACreditNoteOfAnotherSupplier()
    {
        var (order, line) = Goods();
        var purchaseReturn = _harness.AddPurchaseReturn(order, line);
        var foreign = _harness.AddSupplierDocument(Guid.NewGuid());

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Record(purchaseReturn.Id, new CreditNoteInput { PassiveInvoiceId = foreign.Id }));

        Assert.Equal(["passive_invoice_id"], error.Errors.Keys);
    }

    [Fact]
    public async Task Handle_RefusesAnUnknownDocument()
    {
        var (order, line) = Goods();
        var purchaseReturn = _harness.AddPurchaseReturn(order, line);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Record(purchaseReturn.Id, new CreditNoteInput { PassiveInvoiceId = Guid.NewGuid() }));

        Assert.Equal(["passive_invoice_id"], error.Errors.Keys);
    }

    [Fact]
    public async Task Handle_AnUnknownReturnIsNotFound()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => Record(Guid.NewGuid(), new CreditNoteInput { CreditNoteReference = "CN-1" }));

        Assert.Equal("purchase_return_not_found", error.Code);
    }

    [Fact]
    public async Task Handle_RefusesANullRequest() =>
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Handler<RecordReturnCreditNoteCommand, PurchaseReturnDto>().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_BooksTheCreditInTheLedgerAndKeepsTheEntry()
    {
        var (order, line) = Goods();
        var purchaseReturn = _harness.AddPurchaseReturn(order, line);
        var document = _harness.AddSupplierDocument(order.SupplierId);
        var entry = Guid.NewGuid();
        _harness.PurchaseReturnJournal.Setup(j => j.PostAsync(purchaseReturn, document, It.IsAny<CancellationToken>())).ReturnsAsync(entry);

        _ = await Record(purchaseReturn.Id, new CreditNoteInput { PassiveInvoiceId = document.Id });

        Assert.Equal(entry, purchaseReturn.JournalEntryId);
    }

    private (PurchaseOrder Order, PurchaseOrderLine Line) Goods()
    {
        var order = _harness.AddFulfilmentOrder();
        return (order, _harness.AddFulfilmentLine(order));
    }

    private Task<PurchaseReturnDto> Record(Guid id, CreditNoteInput input) => _harness.Send(new RecordReturnCreditNoteCommand(id, input));
}
