// <copyright file="SalesOrderHarness.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Academy.Missions;
using FatturaFacile.Application.Catalog.PriceLists;
using FatturaFacile.Application.Sales.BlanketAgreements;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Sales.Orders;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// The doubles and the real services every sales order handler test needs.
/// </summary>
public sealed class SalesOrderHarness
{
    private int _sequenceNumber;

    public SalesOrderHarness()
    {
        Tenants.SetupGet(t => t.TenantId).Returns(TenantId);
        Calendar.Setup(c => c.TodayAsync(It.IsAny<CancellationToken>())).ReturnsAsync(SalesFixtures.Today);
        Clock.SetupGet(c => c.UtcNow).Returns(SalesFixtures.Now);
        Products.Setup(p => p.ExistsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);
        Sequence
            .Setup(s => s.NextAsync(DocumentTypes.SalesOrder, It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .Returns((string _, int year, CancellationToken _) =>
            {
                _sequenceNumber++;
                var label = $"SO-{year.ToString(CultureInfo.InvariantCulture)}-{_sequenceNumber.ToString("D4", CultureInfo.InvariantCulture)}";
                return Task.FromResult(new DocumentNumber(label, _sequenceNumber, year));
            });
        Lines = new SalesOrderLineStore(Items, Tenants.Object);
        Registrar = new SalesOrderRegistrar(Orders, Lines, Sequence.Object, Events.Object);
        BlanketBalance = new BlanketAgreementBalance(BlanketAgreements, BlanketAgreementLines, Items, Events.Object);
        Receivables = new ReceivablesHarness(this);
        Transitions = new SalesOrderTransitions(Events.Object, Clock.Object, BlanketBalance, Receivables.Evaluator, Receivables.Holds, Receivables.CurrentUser.Object);
        Assembler = new SalesOrderAssembler(Lines, Contacts, Receivables.HoldRepository, TestMapper.Create());
    }

    public Guid TenantId { get; } = Guid.NewGuid();

    public InMemoryRepository<SalesOrder> Orders { get; } = new();

    public InMemoryRepository<SalesOrderItem> Items { get; } = new();

    public InMemoryRepository<Contact> Contacts { get; } = new();

    public InMemoryRepository<Warehouse> Warehouses { get; } = new();

    public Mock<ITenantProvider> Tenants { get; } = new();

    public Mock<IDocumentSequence> Sequence { get; } = new();

    public Mock<IDocumentEventRecorder> Events { get; } = new();

    /// <summary>Gets the Academy ERP event publisher.</summary>
    public Mock<IAcademyErpEventPublisher> Academy { get; } = new();

    public Mock<ITenantCalendar> Calendar { get; } = new();

    public Mock<IDateTimeProvider> Clock { get; } = new();

    public Mock<IUnitOfWork> UnitOfWork { get; } = new();

    public Mock<IProductLookup> Products { get; } = new();

    public SalesOrderLineStore Lines { get; }

    public SalesOrderRegistrar Registrar { get; }

    public InMemoryRepository<BlanketAgreement> BlanketAgreements { get; } = new();

    public InMemoryRepository<BlanketAgreementLine> BlanketAgreementLines { get; } = new();

    public BlanketAgreementBalance BlanketBalance { get; }

    public ReceivablesHarness Receivables { get; }

    public SalesOrderTransitions Transitions { get; }

    public SalesOrderAssembler Assembler { get; }

    public static SalesOrderLineInput Line(
        decimal quantity = 1m,
        decimal unitPrice = 100m,
        decimal taxRate = 22m,
        decimal? discount = null,
        string description = "Item",
        Guid? product = null) =>
        new(product, description, quantity, unitPrice, taxRate, discount);

    public Contact AddContact(string company)
    {
        var contact = new Contact(ContactTypes.Customer, "CH");
        contact.SetLegalProfile(LegalTypes.Company, company, null, null);
        Contacts.Items.Add(contact);
        return contact;
    }

    public Warehouse AddWarehouse(string name = "Main", bool primary = false, bool active = true)
    {
        var warehouse = new Warehouse(name.ToUpperInvariant(), name, primary);
        warehouse.SetActive(active);
        warehouse.AssignTenant(TenantId);
        Warehouses.Items.Add(warehouse);
        return warehouse;
    }

    public SalesOrder AddOrder(string number = "SO-2026-0001", string status = SalesOrderStatus.Draft, Guid? contact = null, DateOnly? date = null, int ageDays = 0, string currency = "EUR")
    {
        var order = new SalesOrder(contact ?? Guid.NewGuid(), number, date ?? SalesFixtures.Today, currency);
        if (!string.Equals(status, SalesOrderStatus.Draft, StringComparison.Ordinal))
        {
            order.ChangeStatus(status);
        }

        order.AssignTenant(TenantId);
        order.StampCreated(SalesFixtures.Now.AddDays(-ageDays), by: null);
        Orders.Items.Add(order);
        return order;
    }

#pragma warning disable S107
    public SalesOrderItem AddItem(SalesOrder order, string description = "Line", int position = 0, decimal quantity = 1m, decimal unitPrice = 100m, decimal taxRate = 22m, decimal delivered = 0m, decimal reserved = 0m, decimal invoiced = 0m)
    {
        var item = new SalesOrderItem(order.Id, description, quantity, unitPrice, taxRate);
        item.AssignTenant(order.TenantId);
        item.SetPosition(position);
        item.SetAmounts(0m, quantity * unitPrice);
        item.SetFulfillment(delivered, reserved, invoiced);
        Items.Items.Add(item);
        return item;
    }
#pragma warning restore S107

    public SaveSalesOrderCommandHandler SaveHandler() => new(Orders, Lines, Registrar, Events.Object, Transitions, Assembler, UnitOfWork.Object, Academy.Object);

    public QuoteToSalesOrderConverter Converter() => new(Orders, Registrar, Calendar.Object, Events.Object, Transitions, Assembler, UnitOfWork.Object);
}
