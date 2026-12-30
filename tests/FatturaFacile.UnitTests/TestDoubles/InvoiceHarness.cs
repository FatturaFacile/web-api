// <copyright file="InvoiceHarness.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Academy.Missions;
using FatturaFacile.Application.Sales.DeclarationsOfIntent;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Application.Sales.Tax;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Sales.Fiscal;
using FatturaFacile.Domain.Settings;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// The doubles and the real services every invoice test needs, on top of the order and delivery note harnesses.
/// </summary>
public sealed class InvoiceHarness
{
    private int _invoiceNumber;
    private int _proformaNumber;
    private int _creditNoteNumber;

    public InvoiceHarness()
    {
        Sales.Calendar.Setup(c => c.NowAsync(It.IsAny<CancellationToken>())).ReturnsAsync(DeliveryNoteHarness.LocalNow);
        CurrentUser.SetupGet(u => u.UserId).Returns(UserId);
        Sales.Sequence
            .Setup(s => s.NextAsync(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .Returns((string type, int year, CancellationToken _) =>
            {
                var (prefix, next) = type switch
                {
                    DocumentTypes.Proforma => ("PRO", ++_proformaNumber),
                    DocumentTypes.CreditNote => ("CN", ++_creditNoteNumber),
                    _ => ("INV", ++_invoiceNumber),
                };
                var label = $"{prefix}-{year.ToString(CultureInfo.InvariantCulture)}-{next.ToString("D4", CultureInfo.InvariantCulture)}";
                return Task.FromResult(new DocumentNumber(label, next, year));
            });
        Lines = new InvoiceLineStore(InvoiceItems, Sales.Tenants.Object);
        Assembler = new InvoiceAssembler(Lines, Sales.Contacts, TestMapper.Create());
        Rates = new InvoiceExchangeRateFreezer(Tenants, Sales.Tenants.Object, ExchangeRates);
        Declarations = new DeclarationOfIntentConsumer(DeclarationRepository);
        Installments = new InvoiceInstallmentScheduler(PaymentTerms, PaymentTermInstallments, InvoiceInstallments, Sales.Tenants.Object);
        Emission = new InvoiceEmission(Rates, Declarations, Installments, Journal.Object, new WaitingInvoicePayments(Payments, PaymentJournal.Object, Sales.UnitOfWork.Object), Sales.Calendar.Object, CurrentUser.Object);
        Enasarco = new EnasarcoYearService(EnasarcoLimits, EnasarcoParameters, Invoices, Tenants, Sales.Tenants.Object);
        Fiscal = new InvoiceFiscalApplier(Invoices, Tenants, Sales.Tenants.Object, Enasarco);
        Issuer = new InvoiceIssuer(Invoices, Lines, Sales.Sequence.Object, Sales.Calendar.Object, Emission, Fiscal, Journal.Object);
        Billing = new InvoiceBilling(Sales.Orders, Sales.Items, Invoices, InvoiceItems);
        Completion = new InvoiceCompletion(Sales.Events.Object, Assembler, Sales.UnitOfWork.Object);
        OrderInvoicer = new SalesOrderInvoicer(Sales.Orders, Sales.Lines, Invoices, Billing, Issuer, Completion, BillingPlans);
        NoteInvoicer = new DeliveryNoteInvoicer(Delivery.Notes, Delivery.NoteItems, Sales.Orders, Sales.Items, Billing, Issuer, Completion);
        Deferred = new DeferredInvoicer(Delivery.Notes, Delivery.NoteItems, Sales.Orders, Sales.Items, Billing, Issuer, Completion);
        var runUnitOfWork = new Mock<IUnitOfWork>();
        _ = runUnitOfWork.Setup(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>())).ReturnsAsync(Mock.Of<IUnitOfWorkTransaction>());
        DeferredRun = new DeferredInvoicingRun(Delivery.Notes, Delivery.NoteItems, Sales.Orders, Billing, Deferred, runUnitOfWork.Object);
    }

    /// <summary>Gets the Academy ERP event publisher.</summary>
    public Mock<IAcademyErpEventPublisher> Academy { get; } = new();

    public Guid UserId { get; } = Guid.NewGuid();

    public DeliveryNoteHarness Delivery { get; } = new();

    public SalesOrderHarness Sales => Delivery.Sales;

    public InMemoryRepository<Invoice> Invoices { get; } = new();

    /// <summary>
    /// Gets the ENASARCO limits.
    /// </summary>
    public InMemoryRepository<EnasarcoAnnualLimit> EnasarcoLimits { get; } = new();

    /// <summary>
    /// Gets the ENASARCO parameters.
    /// </summary>
    public InMemoryRepository<EnasarcoParameter> EnasarcoParameters { get; } = new();

    /// <summary>
    /// Gets the ENASARCO service.
    /// </summary>
    public EnasarcoYearService Enasarco { get; }

    /// <summary>
    /// Gets the service that derives stamp duty and ENASARCO.
    /// </summary>
    public InvoiceFiscalApplier Fiscal { get; }

    public InMemoryRepository<InvoiceItem> InvoiceItems { get; } = new();

    public InMemoryRepository<InvoicePayment> Payments { get; } = new();

    public Mock<ICurrentUserService> CurrentUser { get; } = new();

    /// <summary>
    /// Gets the ledger poster double of the issue: it books nothing and answers no entry.
    /// </summary>
    public Mock<IInvoiceJournalPoster> Journal { get; } = new();

    /// <summary>
    /// Gets the ledger poster double of the receipts: it books nothing and answers no entry.
    /// </summary>
    public Mock<IInvoicePaymentJournalPoster> PaymentJournal { get; } = new();

    public InMemoryRepository<BillingSchedule> BillingPlans { get; } = new();

    public InMemoryRepository<Tenant> Tenants { get; } = new();

    public InMemoryRepository<ExchangeRate> ExchangeRates { get; } = new();

    public InMemoryRepository<DeclarationOfIntent> DeclarationRepository { get; } = new();

    public InMemoryRepository<PaymentTerm> PaymentTerms { get; } = new();

    public InMemoryRepository<PaymentTermInstallment> PaymentTermInstallments { get; } = new();

    public InMemoryRepository<InvoiceInstallment> InvoiceInstallments { get; } = new();

    public InvoiceExchangeRateFreezer Rates { get; }

    public DeclarationOfIntentConsumer Declarations { get; }

    public InvoiceInstallmentScheduler Installments { get; }

    public InvoiceEmission Emission { get; }

    public InvoiceLineStore Lines { get; }

    public InvoiceAssembler Assembler { get; }

    public InvoiceIssuer Issuer { get; }

    public InvoiceBilling Billing { get; }

    public InvoiceCompletion Completion { get; }

    public SalesOrderInvoicer OrderInvoicer { get; }

    public DeliveryNoteInvoicer NoteInvoicer { get; }

    /// <summary>
    /// Gets the invoicer of several delivery notes.
    /// </summary>
    public DeferredInvoicer Deferred { get; }

    /// <summary>
    /// Gets the periodic run that groups the dispatched delivery notes and invoices each group.
    /// </summary>
    public DeferredInvoicingRun DeferredRun { get; }

    public static InvoiceLineInput Line(
        decimal quantity = 1m,
        decimal unitPrice = 100m,
        decimal taxRate = 22m,
        decimal? discount = null,
        string description = "Item",
        Guid? product = null) =>
        new(product, description, quantity, unitPrice, taxRate, discount);

    public Invoice AddInvoice(
        string number = "INV-2026-0001",
        string type = InvoiceTypes.Standard,
        bool posted = false,
        Guid? contact = null,
        decimal gross = 122m,
        decimal tax = 22m,
        DateOnly? date = null)
    {
        var invoice = new Invoice(contact ?? Guid.NewGuid(), number, type, date ?? SalesFixtures.Today, "EUR");
        invoice.AssignTenant(Sales.TenantId);
        invoice.SetTotals(gross - tax, 0m, gross - tax, tax, gross);
        if (posted)
        {
            invoice.Issue(SalesFixtures.Now, by: null);
        }

        invoice.StampCreated(SalesFixtures.Now, by: null);
        Invoices.Items.Add(invoice);
        return invoice;
    }

    public InvoiceItem AddInvoiceItem(Invoice invoice, string description = "Line", int position = 0, decimal quantity = 1m, decimal unitPrice = 100m, decimal taxRate = 22m)
    {
        var item = new InvoiceItem(invoice.Id, description, quantity, unitPrice, taxRate);
        item.AssignTenant(invoice.TenantId);
        item.SetPosition(position);
        item.SetAmounts(0m, quantity * unitPrice);
        InvoiceItems.Items.Add(item);
        return item;
    }

    /// <summary>
    /// Adds a declaration of intent received from a customer, valid for the whole of 2026.
    /// </summary>
    /// <param name="contact">The customer.</param>
    /// <param name="plafond">The ceiling.</param>
    /// <param name="direction">The direction of the declaration.</param>
    /// <returns>The declaration.</returns>
    public DeclarationOfIntent AddDeclaration(Guid contact, decimal plafond = 1000m, string direction = DeclarationDirections.Received)
    {
        var declaration = new DeclarationOfIntent(new DeclarationTerms(
            contact,
            direction,
            "12345678901234567-000001",
            new DateOnly(2026, 1, 10),
            2026,
            plafond,
            new DateOnly(2026, 1, 1),
            new DateOnly(2026, 12, 31)));
        declaration.AssignTenant(Sales.TenantId);
        DeclarationRepository.Items.Add(declaration);
        return declaration;
    }

    /// <summary>
    /// Adds an exchange rate.
    /// </summary>
    /// <param name="source">The source currency.</param>
    /// <param name="target">The target currency.</param>
    /// <param name="date">The effective date.</param>
    /// <param name="rate">The rate.</param>
    /// <returns>The exchange rate.</returns>
    public ExchangeRate AddRate(string source, string target, DateOnly date, decimal rate)
    {
        var exchangeRate = new ExchangeRate(source, target, date, rate);
        exchangeRate.AssignTenant(Sales.TenantId);
        ExchangeRates.Items.Add(exchangeRate);
        return exchangeRate;
    }

    /// <summary>
    /// Adds a payment term with its installments.
    /// </summary>
    /// <param name="days">The days of the term (used when there are no installments).</param>
    /// <param name="endOfMonth">Whether the due dates move to the end of the month.</param>
    /// <param name="parts">The installments: percentage of the amount and days from the document date.</param>
    /// <returns>The payment term.</returns>
    public PaymentTerm AddPaymentTerm(int days, bool endOfMonth, params (decimal Percent, int Days)[] parts)
    {
        var term = new PaymentTerm("T" + (PaymentTerms.Items.Count + 1).ToString(CultureInfo.InvariantCulture), "Term");
        term.ChangeDays(days);
        term.SetEndOfMonth(endOfMonth);
        PaymentTerms.Items.Add(term);
        for (var index = 0; index < parts.Length; index++)
        {
            PaymentTermInstallments.Items.Add(new PaymentTermInstallment(term.Id, Sales.TenantId, index + 1, parts[index].Percent, parts[index].Days));
        }

        return term;
    }

    /// <summary>
    /// Adds a dispatched delivery note of a customer with one line (10 at 22% VAT), linked to an order when given.
    /// </summary>
    /// <param name="contact">The customer.</param>
    /// <param name="order">The order of the note, or <see langword="null"/>.</param>
    /// <param name="number">The number of the note.</param>
    /// <param name="date">The date of the note.</param>
    /// <returns>The delivery note.</returns>
    public DeliveryNote AddIssuedNote(Guid contact, Guid? order = null, string number = "DDT-2026-0001", DateOnly? date = null)
    {
        var note = Delivery.AddNote(number, DeliveryNoteStatus.Issued, contact, order, date);
        _ = Delivery.AddNoteItem(note, "Shipped", 0, quantity: 1m, unitPrice: 10m, taxRate: 22m);
        return note;
    }

    public CreateInvoiceCommandHandler CreateHandler() => new(Sales.Contacts, Issuer, Assembler, Sales.UnitOfWork.Object, Academy.Object);

    /// <summary>
    /// Creates the handler that approves an invoice.
    /// </summary>
    /// <returns>The handler.</returns>
    public ApproveInvoiceCommandHandler ApproveHandler() => new(Invoices, Sales.Events.Object, Assembler, Sales.UnitOfWork.Object, CurrentUser.Object);

    /// <summary>
    /// Creates the handler that posts an invoice.
    /// </summary>
    /// <returns>The handler.</returns>
    public PostInvoiceCommandHandler PostHandler() =>
        new(Invoices, Emission, Sales.Events.Object, Assembler, Sales.UnitOfWork.Object, Lines, Fiscal, Journal.Object, Academy.Object, Sales.Sequence.Object);

    public ConvertProformaCommandHandler ConvertProformaHandler() => new(Invoices, Lines, Issuer, Sales.Calendar.Object, Completion);
}
