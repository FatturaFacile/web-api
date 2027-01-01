// <copyright file="PassiveInvoicesHarness.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using System.Reflection;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Procurement.Approvals;
using FatturaFacile.Application.Purchases.CostRules;
using FatturaFacile.Application.Purchases.PassiveInvoices;
using FatturaFacile.Application.Purchases.SupplierInvoices;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Sdi.Documents;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sdi;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// The doubles and the real services the received document tests need: repositories, the tenant of the company, the
/// calendar, the timeline, the hash lookup (backed by the stored documents) and the receiver.
/// </summary>
public sealed class PassiveInvoicesHarness
{
    public const string TenantVat = "IT01234567890";

    public const string TenantFiscalCode = "RSSMRA80A01H501U";

    public PassiveInvoicesHarness()
    {
        Tenant.SetFiscalIdentifiers(TenantFiscalCode, TenantVat, null);
        Tenants.Items.Add(Tenant);
        TenantProvider.SetupGet(t => t.TenantId).Returns(Tenant.Id);
        Calendar.Setup(c => c.TodayAsync(It.IsAny<CancellationToken>())).ReturnsAsync(SalesFixtures.Today);
        Hashes
            .Setup(h => h.FindAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .Returns((string hash, CancellationToken _) => Task.FromResult(Invoices.Items.FirstOrDefault(i => string.Equals(i.DocumentHash, hash, StringComparison.Ordinal))));
        PaymentStore
            .Setup(r => r.AddAsync(It.IsAny<SupplierPayment>(), It.IsAny<CancellationToken>()))
            .Returns((SupplierPayment payment, CancellationToken _) =>
            {
                AddedPayments.Add(payment);
                return Task.CompletedTask;
            });
        PaymentStore
            .Setup(r => r.ListAsync(It.IsAny<Expression<Func<SupplierPayment, bool>>?>(), It.IsAny<CancellationToken>()))
            .Returns((Expression<Func<SupplierPayment, bool>>? predicate, CancellationToken _) =>
            {
                IReadOnlyList<SupplierPayment> rows = [.. StoredPayments.AsQueryable().Where(predicate ?? (_ => true))];
                return Task.FromResult(rows);
            });
        Mapper = TestMapper.Create();
        Assembler = new PassiveInvoiceAssembler(Contacts, Mapper);
        Recorder = new SupplierPaymentRecorder(Payments, TenantProvider.Object);
        Receiver = new PassiveInvoiceReceiver(
            new PassiveInvoiceRepositories(Invoices, Lines, Withholdings),
            Contacts,
            Tenants,
            TenantProvider.Object,
            Hashes.Object,
            new SupplierCostRuleApplier(CostRules),
            Events.Object,
            Journal.Object,
            new FpaEnvelopeRecorder(new InMemoryRepository<FpaDocument>(), new InMemorySdiFileStore(), new Mock<IDateTimeProvider>().Object),
            new SupplierInvoiceApprovalFlagger(ApprovalMatrices));
    }

    public Tenant Tenant { get; } = new("Acme", "Acme SA");

    public Guid TenantId => Tenant.Id;

    public InMemoryRepository<Tenant> Tenants { get; } = new();

    public InMemoryRepository<ApprovalMatrix> ApprovalMatrices { get; } = new();

    public InMemoryRepository<PassiveInvoice> Invoices { get; } = new();

    public InMemoryRepository<PassiveInvoiceLine> Lines { get; } = new();

    public InMemoryRepository<PassiveInvoiceWithholding> Withholdings { get; } = new();

    /// <summary>
    /// Gets the payments already saved: like the database, the list ignores the payments added and not saved yet.
    /// </summary>
    public IList<SupplierPayment> StoredPayments { get; } = [];

    public IList<SupplierPayment> AddedPayments { get; } = [];

    public Mock<IRepository<SupplierPayment>> PaymentStore { get; } = new();

    public IRepository<SupplierPayment> Payments => PaymentStore.Object;

    public InMemoryRepository<SupplierCostRule> CostRules { get; } = new();

    public InMemoryRepository<Contact> Contacts { get; } = new();

    public Mock<ITenantProvider> TenantProvider { get; } = new();

    public Mock<ITenantCalendar> Calendar { get; } = new();

    public Mock<IDocumentEventRecorder> Events { get; } = new();

    /// <summary>
    /// Gets the ledger poster double: it books nothing and answers no entry.
    /// </summary>
    public Mock<IPassiveInvoiceJournalPoster> Journal { get; } = new();

    public Mock<ISupplierPaymentJournalPoster> PaymentJournal { get; } = new();

    public Mock<IUnitOfWork> UnitOfWork { get; } = new();

    public Mock<IPassiveInvoiceHashLookup> Hashes { get; } = new();

    public AutoMapper.IMapper Mapper { get; }

    public PassiveInvoiceAssembler Assembler { get; }

    public SupplierPaymentRecorder Recorder { get; }

    public PassiveInvoiceReceiver Receiver { get; }

    /// <summary>
    /// Forces the approval status of a document, which only the (not ported) approval workflow can change.
    /// </summary>
    /// <param name="invoice">The document.</param>
    /// <param name="status">The approval status.</param>
    public static void ForceApprovalStatus(PassiveInvoice invoice, string status)
    {
        var field = typeof(PassiveInvoice).GetField("<ApprovalStatus>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic)!;
        field.SetValue(invoice, status);
    }

    public Contact AddSupplier(string company, string type = ContactTypes.Supplier, string? vat = null, string? fiscalCode = null)
    {
        var contact = new Contact(type, "IT");
        contact.SetLegalProfile(LegalTypes.Company, company, null, null);
        if (vat is not null || fiscalCode is not null)
        {
            contact.SetFiscalIdentifiers(vat, fiscalCode, null, null);
        }

        Contacts.Items.Add(contact);
        return contact;
    }

#pragma warning disable S107
    public PassiveInvoice AddInvoice(
        Guid? supplier = null,
        string number = "F-1",
        decimal total = 122m,
        decimal net = 100m,
        decimal tax = 22m,
        string documentType = PassiveInvoiceStatuses.InvoiceDocumentType,
        decimal withholding = 0m,
        decimal splitTax = 0m,
        DateOnly? date = null,
        string? hash = null)
    {
        var invoice = new PassiveInvoice(supplier ?? Guid.NewGuid(), number, date ?? SalesFixtures.Today);
        invoice.AssignTenant(TenantId);
        invoice.SetKind(documentType, "EUR");
        invoice.SetAmounts(total, net, tax, splitTax, 0m, withholding);
        invoice.SetSource(hash, null, null, null);
        invoice.StampCreated(SalesFixtures.Now, by: null);
        Invoices.Items.Add(invoice);
        return invoice;
    }

#pragma warning restore S107

    public PassiveInvoiceLine AddLine(PassiveInvoice invoice, string description = "Service", int number = 1)
    {
        var line = new PassiveInvoiceLine(invoice.Id, number, description, 100m, 100m, 22m);
        line.AssignTenant(TenantId);
        Lines.Items.Add(line);
        return line;
    }

    public MarkSupplierInvoicePaidCommandHandler MarkPaidHandler() =>
        new(Invoices, Recorder, Calendar.Object, Events.Object, Assembler, UnitOfWork.Object, PaymentJournal.Object);

    public ReceivePassiveInvoiceCommandHandler ReceiveHandler() => new(Receiver, Assembler, UnitOfWork.Object);

    public ImportSdiPassiveInvoiceCommandHandler ImportHandler() => new(Receiver, Contacts, UnitOfWork.Object);

    public ScanQrBillCommandHandler ScanHandler() =>
        new(Invoices, Contacts, Hashes.Object, Calendar.Object, TenantProvider.Object, Journal.Object, UnitOfWork.Object, new SupplierInvoiceApprovalFlagger(ApprovalMatrices));
}
