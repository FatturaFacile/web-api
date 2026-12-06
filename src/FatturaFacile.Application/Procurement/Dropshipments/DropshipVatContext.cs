// <copyright file="DropshipVatContext.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Procurement.Dropshipments;

/// <summary>
/// Gathers the countries involved in a dropshipment and resolves its VAT treatment: our company (the buyer, Italy when the
/// tenant has none), the supplier (its contact, else the buyer country) and the customer (else the delivery country).
/// </summary>
/// <param name="tenantRecords">The tenants.</param>
/// <param name="suppliers">The suppliers.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="salesOrders">The sales orders.</param>
/// <param name="tenants">The tenant of the request.</param>
public sealed class DropshipVatContext(
    IRepository<Tenant> tenantRecords,
    IRepository<Supplier> suppliers,
    IRepository<Contact> contacts,
    IRepository<SalesOrder> salesOrders,
    ITenantProvider tenants)
{
    private const string DefaultBuyerCountry = "IT";

    /// <summary>
    /// Finds the country of the customer of a sales order.
    /// </summary>
    /// <param name="salesOrderId">The sales order, or <see langword="null"/>.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The country code, or an empty text when the sales order is unknown.</returns>
    public Task<string> CustomerCountryAsync(Guid? salesOrderId, CancellationToken cancellationToken) => CustomerCountryCoreAsync(salesOrderId, cancellationToken);

    /// <summary>
    /// Resolves the VAT treatment of the supplier order for a delivery country.
    /// </summary>
    /// <param name="order">The supplier order.</param>
    /// <param name="customerCountry">The country of the customer, or an empty text.</param>
    /// <param name="deliveryCountry">The country the supplier delivers to.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resolution.</returns>
    public Task<DropshipVatResolution> ResolveAsync(PurchaseOrder order, string customerCountry, string deliveryCountry, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        return ResolveCoreAsync(order, customerCountry, deliveryCountry, cancellationToken);
    }

    private async Task<string> CustomerCountryCoreAsync(Guid? salesOrderId, CancellationToken cancellationToken)
    {
        var salesOrder = salesOrderId is { } id ? await salesOrders.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        var contact = salesOrder is null ? null : await contacts.GetByIdAsync(salesOrder.ContactId, cancellationToken).ConfigureAwait(false);
        return contact?.Country ?? string.Empty;
    }

    private async Task<DropshipVatResolution> ResolveCoreAsync(PurchaseOrder order, string customerCountry, string deliveryCountry, CancellationToken cancellationToken)
    {
        var tenant = tenants.TenantId is { } tenantId ? await tenantRecords.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false) : null;
        var buyer = string.IsNullOrWhiteSpace(tenant?.Country) ? DefaultBuyerCountry : tenant.Country;
        var supplier = await suppliers.GetByIdAsync(order.SupplierId, cancellationToken).ConfigureAwait(false);
        var contact = supplier?.ContactId is { } contactId ? await contacts.GetByIdAsync(contactId, cancellationToken).ConfigureAwait(false) : null;
        var supplierCountry = string.IsNullOrWhiteSpace(contact?.Country) ? buyer : contact.Country;
        var customer = string.IsNullOrWhiteSpace(customerCountry) ? deliveryCountry : customerCountry;
        return DropshipVatSchemeResolver.Resolve(buyer, supplierCountry, customer, deliveryCountry);
    }
}
