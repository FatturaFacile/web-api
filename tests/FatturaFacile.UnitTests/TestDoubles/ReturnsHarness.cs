// <copyright file="ReturnsHarness.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Returns;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// The doubles and the real services the sales return tests need, on top of the invoice harness.
/// </summary>
public sealed class ReturnsHarness
{
    public ReturnsHarness()
    {
        Resolver = new SalesReturnLineResolver(Documents.Delivery.NoteItems, Documents.Sales.Items, Documents.InvoiceItems, ReturnItems, Returns, new FakeQueryExecutor());
        Registrar = new SalesReturnRegistrar(Returns, ReturnItems, Documents.Sales.Sequence.Object, Documents.Sales.Events.Object);
        Transitions = new SalesReturnTransitions(Documents.Sales.Clock.Object, Documents.CurrentUser.Object, Documents.Sales.Events.Object);
        Assembler = new SalesReturnAssembler(ReturnItems, Documents.Sales.Contacts, TestMapper.Create());
        CreditNotes = new SalesReturnCreditNoteIssuer(Documents.Invoices, Documents.InvoiceItems, Documents.Issuer, Documents.Sales.Calendar.Object);
    }

    public InvoiceHarness Documents { get; } = new();

    public InMemoryRepository<SalesReturn> Returns { get; } = new();

    public InMemoryRepository<SalesReturnItem> ReturnItems { get; } = new();

    public SalesReturnLineResolver Resolver { get; }

    public SalesReturnRegistrar Registrar { get; }

    public SalesReturnTransitions Transitions { get; }

    public SalesReturnAssembler Assembler { get; }

    public SalesReturnCreditNoteIssuer CreditNotes { get; }

    public ManagerKit Manager { get; } = ManagerKit.Manager();

    public SalesReturn AddReturn(string status = SalesReturnStatus.Requested, Guid? contact = null, Guid? invoice = null, Guid? note = null, string number = "RMA-1", DateOnly? date = null)
    {
        var salesReturn = new SalesReturn(contact ?? Guid.NewGuid(), number, date ?? SalesFixtures.Today, "Broken");
        salesReturn.SetSources(null, note, invoice, null);
        salesReturn.AssignTenant(Documents.Sales.TenantId);
        if (In(status, SalesReturnStatus.Approved, SalesReturnStatus.Received, SalesReturnStatus.Credited))
        {
            salesReturn.Approve(SalesFixtures.Now, by: null);
        }

        if (In(status, SalesReturnStatus.Received, SalesReturnStatus.Credited))
        {
            salesReturn.Receive(SalesFixtures.Now, warehouseId: null);
        }

        if (string.Equals(status, SalesReturnStatus.Credited, StringComparison.Ordinal))
        {
            salesReturn.Credit(SalesFixtures.Now, Guid.NewGuid(), Guid.NewGuid());
        }

        if (string.Equals(status, SalesReturnStatus.Rejected, StringComparison.Ordinal))
        {
            salesReturn.Reject("No");
        }

        if (string.Equals(status, SalesReturnStatus.Cancelled, StringComparison.Ordinal))
        {
            salesReturn.Cancel();
        }

        salesReturn.StampCreated(SalesFixtures.Now, by: null);
        Returns.Items.Add(salesReturn);
        return salesReturn;
    }

    public SalesReturnItem AddReturnItem(SalesReturn salesReturn, decimal quantity = 2m, decimal received = 0m, Guid? noteItem = null, Guid? invoiceItem = null, decimal unitPrice = 10m)
    {
        var item = new SalesReturnItem(salesReturn.Id, "Widget", quantity);
        item.SetSources(noteItem, invoiceItem, null, null);
        item.SetPricing(unitPrice, 22m, 0m);
        item.Receive(received);
        item.AssignTenant(salesReturn.TenantId);
        item.StampCreated(SalesFixtures.Now, by: null);
        ReturnItems.Items.Add(item);
        return item;
    }

    public DeliveryNote IssuedNote(Guid? contact = null) => Documents.Delivery.AddNote(status: DeliveryNoteStatus.Issued, contact: contact);

    public Invoice PostedInvoice(Guid? contact = null, string number = "INV-2026-0001") => Documents.AddInvoice(number, posted: true, contact: contact);

    public CreateSalesReturnCommandHandler CreateHandler() =>
        new(Documents.Delivery.Notes, Documents.Invoices, Resolver, Registrar, Documents.Sales.Calendar.Object, Assembler, Documents.Sales.UnitOfWork.Object);

    public ReceiveSalesReturnCommandHandler ReceiveHandler() =>
        new(Returns, ReturnItems, Documents.Sales.Clock.Object, Documents.Sales.Events.Object, Assembler, Documents.Sales.UnitOfWork.Object);

    public CreditSalesReturnCommandHandler CreditHandler() =>
        new(Returns, ReturnItems, CreditNotes, Documents.Sales.Clock.Object, Documents.Sales.Events.Object, Assembler, Documents.Sales.UnitOfWork.Object);

    public ApproveSalesReturnCommandHandler ApproveHandler(ManagerKit? kit = null) =>
        new(Returns, (kit ?? Manager).Guard, Transitions, Assembler, Documents.Sales.UnitOfWork.Object);

    public RejectSalesReturnCommandHandler RejectHandler(ManagerKit? kit = null) =>
        new(Returns, (kit ?? Manager).Guard, Transitions, Assembler, Documents.Sales.UnitOfWork.Object);

    public CancelSalesReturnCommandHandler CancelHandler() =>
        new(Returns, Transitions, Assembler, Documents.Sales.UnitOfWork.Object);

    private static bool In(string status, params string[] statuses) => statuses.Contains(status, StringComparer.Ordinal);
}
