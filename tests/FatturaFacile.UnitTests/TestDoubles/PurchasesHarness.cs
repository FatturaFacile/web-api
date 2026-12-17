// <copyright file="PurchasesHarness.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Academy.Missions;
using FatturaFacile.Application.Budgeting.SpendControl;
using FatturaFacile.Application.Catalog.PriceLists;
using FatturaFacile.Application.Purchases.CostRules;
using FatturaFacile.Application.Purchases.GoodsReceipts;
using FatturaFacile.Application.Purchases.Orders;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// The doubles and the real services the purchase order, goods receipt, request and cost rule tests need.
/// </summary>
public sealed class PurchasesHarness
{
    private int _sequenceNumber;

    public PurchasesHarness()
    {
        Tenants.SetupGet(t => t.TenantId).Returns(TenantId);
        Calendar.Setup(c => c.TodayAsync(It.IsAny<CancellationToken>())).ReturnsAsync(SalesFixtures.Today);
        Products.Setup(p => p.ExistsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);
        Accounts.Setup(a => a.ExistsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);
        Sequence
            .Setup(s => s.NextAsync(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .Returns((string type, int year, CancellationToken _) =>
            {
                _sequenceNumber++;
                var label = $"{type}-{year.ToString(CultureInfo.InvariantCulture)}-{_sequenceNumber.ToString("D4", CultureInfo.InvariantCulture)}";
                return Task.FromResult(new DocumentNumber(label, _sequenceNumber, year));
            });
        Lines = new PurchaseOrderLineStore(OrderItems, Tenants.Object);
        OrderAssembler = new PurchaseOrderAssembler(Lines, Contacts, TestMapper.Create());
        ReceiptAssembler = new GoodsReceiptAssembler(ReceiptItems, TestMapper.Create());
    }

    public Guid TenantId { get; } = Guid.NewGuid();

    public InMemoryRepository<PurchaseOrder> Orders { get; } = new();

    public InMemoryRepository<PurchaseOrderItem> OrderItems { get; } = new();

    public InMemoryRepository<GoodsReceipt> Receipts { get; } = new();

    public InMemoryRepository<GoodsReceiptItem> ReceiptItems { get; } = new();

    public InMemoryRepository<PurchaseRequest> Requests { get; } = new();

    public InMemoryRepository<SupplierCostRule> Rules { get; } = new();

    public InMemoryRepository<Contact> Contacts { get; } = new();

    public Mock<ITenantProvider> Tenants { get; } = new();

    public Mock<IDocumentSequence> Sequence { get; } = new();

    public Mock<IDocumentEventRecorder> Events { get; } = new();

    /// <summary>Gets the Academy ERP event publisher.</summary>
    public Mock<IAcademyErpEventPublisher> Academy { get; } = new();

    public Mock<ITenantCalendar> Calendar { get; } = new();

    public Mock<IUnitOfWork> UnitOfWork { get; } = new();

    public Mock<IProductLookup> Products { get; } = new();

    public Mock<IChartAccountLookup> Accounts { get; } = new();

    public PurchaseOrderLineStore Lines { get; }

    public PurchaseOrderAssembler OrderAssembler { get; }

    public GoodsReceiptAssembler ReceiptAssembler { get; }

    public static PurchaseOrderLineInput Line(decimal quantity = 1m, decimal unitPrice = 100m, decimal taxRate = 22m, string description = "Item", Guid? product = null) =>
        new(product, description, quantity, unitPrice, taxRate);

    public Contact AddSupplier(string company, string type = ContactTypes.Supplier)
    {
        var contact = new Contact(type, "CH");
        contact.SetLegalProfile(LegalTypes.Company, company, null, null);
        Contacts.Items.Add(contact);
        return contact;
    }

    public PurchaseOrder AddOrder(string number = "PO-2026-0001", string status = PurchaseOrderStatus.Draft, Guid? supplier = null, DateOnly? date = null, int ageDays = 0)
    {
        var order = new PurchaseOrder(supplier ?? Guid.NewGuid(), number, date ?? SalesFixtures.Today, "EUR");
        if (!string.Equals(status, PurchaseOrderStatus.Draft, StringComparison.Ordinal))
        {
            if (!PurchaseOrderStatus.Machine.Allows(PurchaseOrderStatus.Draft, status))
            {
                order.ChangeStatus(PurchaseOrderStatus.Approved);
            }

            order.ChangeStatus(status);
        }

        order.AssignTenant(TenantId);
        order.StampCreated(SalesFixtures.Now.AddDays(-ageDays), by: null);
        Orders.Items.Add(order);
        return order;
    }

    public PurchaseOrderItem AddItem(PurchaseOrder order, string description = "Line", int position = 0, decimal quantity = 1m, decimal unitPrice = 100m, decimal received = 0m)
    {
        var item = new PurchaseOrderItem(order.Id, description, quantity, unitPrice, 22m);
        item.AssignTenant(order.TenantId);
        item.SetPosition(position);
        item.SetLineTotal(quantity * unitPrice);
        if (received > 0m)
        {
            item.Receive(received);
        }

        OrderItems.Items.Add(item);
        return item;
    }

    public GoodsReceipt AddReceipt(string number = "GR-2026-0001", Guid? supplier = null, DateOnly? date = null, int ageDays = 0)
    {
        var receipt = new GoodsReceipt(supplier ?? Guid.NewGuid(), number, date ?? SalesFixtures.Today);
        receipt.AssignTenant(TenantId);
        receipt.StampCreated(SalesFixtures.Now.AddDays(-ageDays), by: null);
        Receipts.Items.Add(receipt);
        return receipt;
    }

    public GoodsReceiptItem AddReceiptItem(GoodsReceipt receipt, string description = "Line", int ageMinutes = 0)
    {
        var item = new GoodsReceiptItem(receipt.Id, description, 1m, 10m);
        item.AssignTenant(receipt.TenantId);
        item.StampCreated(SalesFixtures.Now.AddMinutes(ageMinutes), by: null);
        ReceiptItems.Items.Add(item);
        return item;
    }

    public SupplierCostRule AddRule(Guid supplier, string? keyword, Guid? account = null)
    {
        var rule = new SupplierCostRule(supplier, keyword, account ?? Guid.NewGuid());
        rule.AssignTenant(TenantId);
        Rules.Items.Add(rule);
        return rule;
    }

    public SavePurchaseOrderCommandHandler SaveHandler() => new(Orders, Lines, Sequence.Object, Events.Object, OrderAssembler, Mock.Of<IPurchaseBudgetControl>(), UnitOfWork.Object);

    public ConfirmPurchaseOrderCommandHandler ConfirmHandler() => new(Orders, Events.Object, OrderAssembler, Mock.Of<IPurchaseBudgetControl>(), UnitOfWork.Object);

    public ReceiveGoodsCommandHandler ReceiveHandler() =>
        new(Orders, OrderItems, Receipts, ReceiptItems, Sequence.Object, Calendar.Object, Events.Object, Tenants.Object, ReceiptAssembler, UnitOfWork.Object, Academy.Object, StockBooker(), Mock.Of<IPurchaseBudgetControl>());

    /// <summary>No product is tracked here: the stock ledger is never reached (PurchaseOrderReceiptStockTests covers it).</summary>
    private PurchaseOrderStockBooker StockBooker() =>
        new(new InMemoryRepository<CatalogProduct>(), null!, null!, null!, null!, Mock.Of<ICurrentUserService>(), UnitOfWork.Object);
}
