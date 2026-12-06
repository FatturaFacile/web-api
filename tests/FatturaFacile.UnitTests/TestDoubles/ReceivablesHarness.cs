// <copyright file="ReceivablesHarness.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Application.Sales.Receivables;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// The repositories (in memory), the doubles and the real services of the credit management and receivables tests. It builds
/// on the sales order harness: orders, lines, calendar, clock and unit of work are shared with it.
/// </summary>
public sealed class ReceivablesHarness
{
    public ReceivablesHarness(SalesOrderHarness sales)
    {
        Sales = sales;
        Tenant = new Tenant("Acme", "Acme SA", "CH", "EUR");
        TenantRepository = new InMemoryRepository<Tenant>(Tenant);
        TenantProvider.SetupGet(t => t.TenantId).Returns(Tenant.Id);
        CurrentUser.SetupGet(u => u.UserId).Returns(UserId);
        Settings = new ReceivablesSettings(TenantRepository, TenantProvider.Object);
        Guard = new CreditManagerGuard(Memberships, CurrentUser.Object, TenantProvider.Object);
        Reconciler = new ReceivableReconciler(Items, Settlements, Ledger, Invoices, Applications, sales.UnitOfWork.Object, sales.Clock.Object);
        Scheduler = new InvoiceInstallmentScheduler(Terms, TermInstallments, Installments, sales.Tenants.Object);
        Synchronizer = new ReceivableItemSynchronizer(Invoices, Items, Scheduler, Reconciler);
        LedgerSynchronizer = new CustomerLedgerSynchronizer(Invoices, Payments, Ledger, sales.UnitOfWork.Object, sales.Clock.Object);
        Exposure = new CreditExposureCalculator(Synchronizer, Items, Reconciler, DeliveryNotes, DeliveryNoteItems, sales.Orders, sales.Items);
        Catalog = new CreditLimitCatalog(Limits, Overrides, sales.Calendar.Object);
        Enforcement = new CreditEnforcement(Catalog, Exposure, ProfileRepository, sales.Calendar.Object, sales.Clock.Object);
        Profiles = new CreditProfiles(ProfileRepository, sales.UnitOfWork.Object);
        Figures = new CreditFigures(Invoices, sales.Orders, sales.Items, Ledger, LedgerSynchronizer, sales.Calendar.Object);
        Holds = new OrderHolds(HoldRepository, sales.Orders, sales.UnitOfWork.Object, sales.Clock.Object);
        Evaluator = new CustomerCreditEvaluator(Profiles, Figures, Catalog, Enforcement, Settings, sales.Clock.Object);
        StatusReader = new CreditStatusReader(Catalog, Exposure, Enforcement, Profiles, sales.Calendar.Object, sales.Clock.Object);
    }

    public SalesOrderHarness Sales { get; }

    public Tenant Tenant { get; }

    public Guid UserId { get; } = Guid.NewGuid();

    public Mock<ITenantProvider> TenantProvider { get; } = new();

    public Mock<ICurrentUserService> CurrentUser { get; } = new();

    public InMemoryRepository<Tenant> TenantRepository { get; }

    public InMemoryRepository<TenantMembership> Memberships { get; } = new();

    public InMemoryRepository<Invoice> Invoices { get; } = new();

    public InMemoryRepository<InvoicePayment> Payments { get; } = new();

    public InMemoryRepository<InvoiceCreditApplication> Applications { get; } = new();

    public InMemoryRepository<InvoiceInstallment> Installments { get; } = new();

    public InMemoryRepository<PaymentTerm> Terms { get; } = new();

    public InMemoryRepository<PaymentTermInstallment> TermInstallments { get; } = new();

    public InMemoryRepository<DeliveryNote> DeliveryNotes { get; } = new();

    public InMemoryRepository<DeliveryNoteItem> DeliveryNoteItems { get; } = new();

    public InMemoryRepository<CustomerLedgerEntry> Ledger { get; } = new();

    public InMemoryRepository<ReceivableOpenItem> Items { get; } = new();

    public InMemoryRepository<ReceivableSettlement> Settlements { get; } = new();

    public InMemoryRepository<CreditLimit> Limits { get; } = new();

    public InMemoryRepository<CustomerCreditOverride> Overrides { get; } = new();

    public InMemoryRepository<CustomerCreditProfile> ProfileRepository { get; } = new();

    public InMemoryRepository<SalesOrderHold> HoldRepository { get; } = new();

    public InMemoryRepository<Contact> Contacts => Sales.Contacts;

    public ReceivablesSettings Settings { get; }

    public CreditManagerGuard Guard { get; }

    public ReceivableReconciler Reconciler { get; }

    public InvoiceInstallmentScheduler Scheduler { get; }

    public ReceivableItemSynchronizer Synchronizer { get; }

    public CustomerLedgerSynchronizer LedgerSynchronizer { get; }

    public CreditExposureCalculator Exposure { get; }

    public CreditLimitCatalog Catalog { get; }

    public CreditEnforcement Enforcement { get; }

    public CreditProfiles Profiles { get; }

    public CreditFigures Figures { get; }

    public OrderHolds Holds { get; }

    public CustomerCreditEvaluator Evaluator { get; }

    public CreditStatusReader StatusReader { get; }
}
