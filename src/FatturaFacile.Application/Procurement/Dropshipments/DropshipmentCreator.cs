// <copyright file="DropshipmentCreator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Procurement.Dropshipments;

/// <summary>
/// Places the supplier order of a dropship sales order (Laravel "DropshipmentService::createFromSalesOrder"): the purchase
/// order is generated line by line from the sales order with the address of the final customer and a dropshipment with its VAT
/// treatment is created. A second request for the same sales order and supplier returns the existing dropshipment, so a retry
/// never orders twice. The changes are saved by the caller.
/// </summary>
/// <param name="salesOrders">The sales orders.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="store">The dropshipments and their orders.</param>
/// <param name="orderWriter">The writer of the supplier order.</param>
/// <param name="vat">The VAT context.</param>
/// <param name="journal">The event log of the purchase orders.</param>
/// <param name="context">The tenant and the calendar.</param>
public sealed class DropshipmentCreator(
    IRepository<SalesOrder> salesOrders,
    IRepository<Contact> contacts,
    DropshipmentStore store,
    DropshipOrderWriter orderWriter,
    DropshipVatContext vat,
    PurchaseOrderJournal journal,
    FulfilmentContext context)
{
    private const string SalesOrderField = "sales_order_id";

    /// <summary>
    /// Creates the order and the dropshipment, or returns the existing dropshipment.
    /// </summary>
    /// <param name="input">The validated request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The dropshipment (added to the repository, not saved).</returns>
    /// <exception cref="Exceptions.RequestValidationException">The sales order is unknown or not a dropship order, the address is incomplete or a line cannot be ordered (422).</exception>
    public Task<PurchaseOrderDropship> CreateAsync(DropshipmentInput input, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(input);
        return CreateCoreAsync(input, cancellationToken);
    }

    private async Task<PurchaseOrderDropship> CreateCoreAsync(DropshipmentInput input, CancellationToken cancellationToken)
    {
        var salesOrder = await salesOrders.GetByIdAsync(input.SalesOrderId!.Value, cancellationToken).ConfigureAwait(false)
            ?? throw ProcurementErrors.RuleViolation(SalesOrderField, "The sales order does not exist in the active company.");
        if (!string.Equals(salesOrder.OrderType, SalesOrder.OrderTypeDropship, StringComparison.Ordinal))
        {
            throw ProcurementErrors.RuleViolation(SalesOrderField, "Only a sales order of type dropship can be fulfilled by a supplier shipment.");
        }

        var existing = await store.FindExistingAsync(salesOrder.Id, input.SupplierId!.Value, cancellationToken).ConfigureAwait(false);
        if (existing is not null)
        {
            return existing;
        }

        var customer = await contacts.GetByIdAsync(salesOrder.ContactId, cancellationToken).ConfigureAwait(false);
        var address = DropshipRecipientResolver.Resolve(input.DeliveryAddress!, customer);
        var today = await context.TodayAsync(cancellationToken).ConfigureAwait(false);
        var order = await orderWriter.WriteAsync(salesOrder, input, address, today, cancellationToken).ConfigureAwait(false);

        var dropship = new PurchaseOrderDropship(order.Id, salesOrder.Id, address["name"], address["street"], address["postal_code"], address["city"], address["country_code"]);
        dropship.AssignTenant(context.TenantId);
        dropship.DescribeRecipient(
            address.GetValueOrDefault("house_number"),
            address.GetValueOrDefault("region"),
            address.GetValueOrDefault("phone"),
            address.GetValueOrDefault("email"),
            address.GetValueOrDefault("delivery_notes"));
        var resolution = await vat.ResolveAsync(order, customer?.Country ?? string.Empty, address["country_code"], cancellationToken).ConfigureAwait(false);
        dropship.ApplyVat(resolution, DropshipVatSchemes.SourceAuto);
        await store.AddAsync(dropship, cancellationToken).ConfigureAwait(false);
        var payload = new Dictionary<string, object?>(StringComparer.Ordinal) { ["sales_order_id"] = salesOrder.Id, ["recipient"] = address["name"], ["vat_scheme"] = dropship.VatScheme };
        await journal.RecordAsync(order.Id, "dropship_created", payload, cancellationToken).ConfigureAwait(false);
        return dropship;
    }
}
