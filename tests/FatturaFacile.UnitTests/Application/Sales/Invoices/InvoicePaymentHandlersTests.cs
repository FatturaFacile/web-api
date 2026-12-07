// <copyright file="InvoicePaymentHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Invoices;

public sealed class InvoicePaymentHandlersTests
{
    private readonly InvoiceHarness _invoices = new();
    private readonly InMemoryRepository<InvoiceCreditApplication> _creditApplications = new();

    [Fact]
    public async Task Record_AddsThePaymentAndMovesTheInvoiceToPartiallyPaid()
    {
        var invoice = _invoices.AddInvoice();

        var dto = await RecordHandler().Handle(
            new RecordInvoicePaymentCommand(invoice.Id)
            {
                Amount = Set<decimal?>(50.005m),
                PaidAt = Set<DateOnly?>(SalesFixtures.Today),
                PaymentMethod = Set<string?>("MP05"),
                Reference = Set<string?>("ref"),
                Notes = Set<string?>("notes"),
            },
            CancellationToken.None);

        var payment = Assert.Single(_invoices.Payments.Added);
        Assert.Equal(dto.Id, payment.Id);
        Assert.Equal((50.01m, "MP05", "ref", "notes"), (dto.Amount, dto.PaymentMethod, dto.Reference, dto.Notes));
        Assert.Equal((50.01m, InvoiceStatuses.PartiallyPaid), (invoice.TotalPaid, invoice.PaymentStatus));
        Assert.Equal(invoice.TenantId, payment.TenantId);
        _invoices.Sales.Events.Verify(e => e.RecordAsync(DocumentTypes.Invoice, invoice.Id, "payment_recorded", It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()), Times.Once);
        _invoices.Sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Record_AddsToWhatWasAlreadyCollectedAndSettlesTheInvoice()
    {
        var invoice = _invoices.AddInvoice();
        _invoices.Payments.Items.Add(new InvoicePayment(invoice.Id, 22m, SalesFixtures.Today));
        invoice.ApplyCollected(22m);

        _ = await RecordHandler().Handle(Payment(invoice.Id, 100m), CancellationToken.None);

        Assert.Equal((122m, InvoiceStatuses.Paid), (invoice.TotalPaid, invoice.PaymentStatus));
    }

    [Fact]
    public async Task Record_CountsTheCreditAppliedToTheInvoiceAsCollected()
    {
        var invoice = _invoices.AddInvoice();
        _creditApplications.Items.Add(new InvoiceCreditApplication(Guid.NewGuid(), invoice.Id, 30m, SalesFixtures.Today));
        _creditApplications.Items.Add(new InvoiceCreditApplication(Guid.NewGuid(), Guid.NewGuid(), 99m, SalesFixtures.Today));

        _ = await RecordHandler().Handle(Payment(invoice.Id, 20m), CancellationToken.None);

        Assert.Equal((50m, InvoiceStatuses.PartiallyPaid), (invoice.TotalPaid, invoice.PaymentStatus));
    }

    [Fact]
    public async Task Record_MoreThanTheOutstandingBalanceIsRejected()
    {
        var invoice = _invoices.AddInvoice();

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => RecordHandler().Handle(Payment(invoice.Id, 123m), CancellationToken.None));

        Assert.Contains("amount", error.Errors.Keys);
        Assert.Empty(_invoices.Payments.Added);
    }

    [Fact]
    public async Task Record_OnAProformaIsRejected()
    {
        var invoice = _invoices.AddInvoice(type: InvoiceTypes.Proforma);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => RecordHandler().Handle(Payment(invoice.Id, 10m), CancellationToken.None));

        Assert.Contains("invoice", error.Errors.Keys);
    }

    [Fact]
    public async Task Record_UnknownInvoice_IsNotFound() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => RecordHandler().Handle(Payment(Guid.NewGuid(), 10m), CancellationToken.None));

    [Fact]
    public async Task Record_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => RecordHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task List_ReturnsThePaymentsOfTheInvoiceOldestFirst()
    {
        var invoice = _invoices.AddInvoice();
        _invoices.Payments.Items.Add(new InvoicePayment(invoice.Id, 20m, SalesFixtures.Today.AddDays(2)));
        _invoices.Payments.Items.Add(new InvoicePayment(invoice.Id, 10m, SalesFixtures.Today));
        _invoices.Payments.Items.Add(new InvoicePayment(Guid.NewGuid(), 99m, SalesFixtures.Today));

        var payments = await ListHandler().Handle(new ListInvoicePaymentsQuery(invoice.Id), CancellationToken.None);

        Assert.Equal([10m, 20m], payments.Select(p => p.Amount));
    }

    [Fact]
    public async Task List_UnknownInvoice_IsNotFound() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => ListHandler().Handle(new ListInvoicePaymentsQuery(Guid.NewGuid()), CancellationToken.None));

    [Fact]
    public async Task List_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => ListHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Record_BooksTheReceiptInTheLedgerWhenTheBankAccountIsNamed()
    {
        var invoice = _invoices.AddInvoice();
        var bank = Guid.NewGuid();
        var entry = Guid.NewGuid();
        _invoices.PaymentJournal
            .Setup(j => j.PostAsync(invoice, It.IsAny<InvoicePayment>(), bank, It.IsAny<CancellationToken>()))
            .ReturnsAsync(entry);

        _ = await RecordHandler().Handle(Payment(invoice.Id, 50m) with { BankAccountId = Set<Guid?>(bank) }, CancellationToken.None);

        var payment = Assert.Single(_invoices.Payments.Added);
        Assert.Equal((bank, entry), (payment.BankAccountId, payment.JournalEntryId));
    }

    [Fact]
    public async Task Record_WithoutABankAccountAsksTheLedgerWithoutOne()
    {
        var invoice = _invoices.AddInvoice();

        _ = await RecordHandler().Handle(Payment(invoice.Id, 50m), CancellationToken.None);

        Assert.Null(Assert.Single(_invoices.Payments.Added).JournalEntryId);
        _invoices.PaymentJournal.Verify(j => j.PostAsync(invoice, It.IsAny<InvoicePayment>(), null, It.IsAny<CancellationToken>()), Times.Once);
    }

    private static RecordInvoicePaymentCommand Payment(Guid invoice, decimal amount) =>
        new(invoice) { Amount = Set<decimal?>(amount), PaidAt = Set<DateOnly?>(SalesFixtures.Today) };

    private static Optional<T> Set<T>(T value) => new(value);

    private RecordInvoicePaymentCommandHandler RecordHandler() =>
        new(_invoices.Invoices, _invoices.Payments, _creditApplications, _invoices.Sales.Events.Object, _invoices.PaymentJournal.Object, TestMapper.Create(), _invoices.Sales.UnitOfWork.Object);

    private ListInvoicePaymentsQueryHandler ListHandler() => new(_invoices.Invoices, _invoices.Payments, TestMapper.Create());
}
