// <copyright file="ProcurementOrderFixtures.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Primitives;
using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// Builders shared by the purchase order tests: suppliers that pass the order eligibility check and the order inputs.
/// </summary>
public static class ProcurementOrderFixtures
{
    public static Supplier AddOrderableSupplier(this ProcurementHarness harness, string code = "SUP-1", Action<Supplier>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(harness);
        var supplier = harness.AddSupplier(code, "Acme " + code, configure);
        harness.LinkContact(supplier);
        return supplier;
    }

    public static void LinkContact(this ProcurementHarness harness, Supplier supplier)
    {
        ArgumentNullException.ThrowIfNull(harness);
        ArgumentNullException.ThrowIfNull(supplier);
        var contact = harness.Repository<Contact>().Items.First(c => c.Id == supplier.ContactId);
        typeof(BaseEnterpriseEntity).GetProperty(nameof(BaseEnterpriseEntity.Id))!.SetValue(contact, supplier.Id);
    }

    /// <summary>
    /// Removes the contact record of a supplier, leaving a supplier no order can be issued to.
    /// </summary>
    /// <param name="harness">The harness.</param>
    /// <param name="supplier">The supplier to detach from its contact.</param>
    public static void UnlinkContact(this ProcurementHarness harness, Supplier supplier)
    {
        ArgumentNullException.ThrowIfNull(harness);
        ArgumentNullException.ThrowIfNull(supplier);
        var contacts = harness.Repository<Contact>().Items;
        foreach (var contact in contacts.Where(c => c.Id == supplier.Id).ToList())
        {
            _ = contacts.Remove(contact);
        }
    }

    public static PurchaseOrderLineInput Line(decimal quantity, decimal? unitPrice = null) =>
        new() { Description = "Bolts", QuantityOrdered = quantity, UnitPrice = unitPrice };

    public static PurchaseOrderInput NewOrder(Guid supplierId, params PurchaseOrderLineInput[] lines) => new()
    {
        SupplierId = ProcurementOpt.G(supplierId),
        OrderDate = ProcurementOpt.Day("2026-12-01"),
        Lines = new Optional<IReadOnlyList<PurchaseOrderLineInput>?>(lines),
    };

    public static Optional<string?> Text(string? value) => new(value);
}
