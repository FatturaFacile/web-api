// <copyright file="ProcurementDropshipFixtures.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Dropshipments;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// Seeds dropship sales orders, supplier orders and dropshipments in the procurement harness.
/// </summary>
public static class ProcurementDropshipFixtures
{
    public static Contact AddCustomer(this ProcurementHarness harness, string country = "IT", string name = "Customer SA")
    {
        ArgumentNullException.ThrowIfNull(harness);
        var contact = new Contact(ContactTypes.Customer, country);
        contact.SetLegalProfile(LegalTypes.Company, name, null, null);
        contact.AssignTenant(harness.Tenant);
        harness.Repository<Contact>().Items.Add(contact);
        return contact;
    }

    public static SalesOrder AddDropshipSalesOrder(this ProcurementHarness harness, string customerCountry = "IT", bool dropship = true, params (string Description, decimal Quantity)[] items)
    {
        ArgumentNullException.ThrowIfNull(harness);
        var customer = harness.AddCustomer(customerCountry);
        var order = new SalesOrder(customer.Id, "SO-" + (harness.Repository<SalesOrder>().Items.Count + 1).ToString(System.Globalization.CultureInfo.InvariantCulture), TestDays.Of("2026-12-01"), "EUR");
        order.AssignTenant(harness.Tenant);
        if (dropship)
        {
            order.MarkDropship();
        }

        harness.Repository<SalesOrder>().Items.Add(order);
        var rows = items.Length == 0 ? [("Widget", 5m)] : items;
        for (var index = 0; index < rows.Length; index++)
        {
            var item = new SalesOrderItem(order.Id, rows[index].Description, rows[index].Quantity, 20m, 22m);
            item.AssignTenant(harness.Tenant);
            item.SetPosition(index);
            harness.Repository<SalesOrderItem>().Items.Add(item);
        }

        return order;
    }

    public static DropshipmentInput DropshipInput(this ProcurementHarness harness, SalesOrder salesOrder, Supplier supplier, string country = "ch", decimal unitPrice = 10m)
    {
        ArgumentNullException.ThrowIfNull(harness);
        ArgumentNullException.ThrowIfNull(salesOrder);
        ArgumentNullException.ThrowIfNull(supplier);
        var items = harness.Repository<SalesOrderItem>().Items.Where(i => i.SalesOrderId == salesOrder.Id).ToList();
        return new DropshipmentInput
        {
            SalesOrderId = salesOrder.Id,
            SupplierId = supplier.Id,
            DeliveryAddress = new DropshipAddressInput { Name = " Final Customer ", Street = "Via Roma", HouseNumber = "1", PostalCode = "6900", City = "Lugano", CountryCode = country, Phone = "+41 91", Email = "a@b.ch", DeliveryNotes = "Back door", Region = "TI" },
            Lines = [.. items.Select(item => new DropshipLineInput { SalesOrderItemId = item.Id, UnitPrice = unitPrice })],
            ExchangeRate = 1m,
            Notes = "Ship fast",
            Currency = "chf",
        };
    }

    public static (PurchaseOrderDropship Dropship, PurchaseOrder Order, PurchaseOrderLine Line) AddDropshipment(this ProcurementHarness harness, string status = PurchaseOrderStatus.Sent, string recipientCountry = "IT", bool withSalesOrder = true)
    {
        ArgumentNullException.ThrowIfNull(harness);
        var order = harness.AddFulfilmentOrder(status);
        var line = harness.AddFulfilmentLine(order, 10m, 5m);
        var salesOrder = withSalesOrder ? harness.AddDropshipSalesOrder(recipientCountry) : null;
        var dropship = new PurchaseOrderDropship(order.Id, salesOrder?.Id, "Final Customer", "Via Roma", "00100", "Rome", recipientCountry);
        dropship.AssignTenant(harness.Tenant);
        dropship.ApplyVat(DropshipVatSchemeResolver.Resolve("IT", "CH", recipientCountry, recipientCountry), DropshipVatSchemes.SourceAuto);
        harness.Repository<PurchaseOrderDropship>().Items.Add(dropship);
        return (dropship, order, line);
    }

    public static void GrantVatRole(this ProcurementHarness harness, string role)
    {
        ArgumentNullException.ThrowIfNull(harness);
        harness.Repository<TenantMembership>().Items.Add(new TenantMembership(harness.Tenant, harness.ActingUser, role));
    }
}
