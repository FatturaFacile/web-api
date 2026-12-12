// <copyright file="PickingWavePreviewLookups.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Wms;
using FluentValidation.Results;

namespace FatturaFacile.Application.Wms.PickingWaveRules;

/// <summary>
/// The checks of the wave preview filters that need the database: every row the filters name must belong to the company.
/// </summary>
/// <param name="warehouses">The warehouses.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="carriers">The shipping carriers.</param>
/// <param name="categories">The stock item categories.</param>
/// <param name="orders">The sales orders.</param>
/// <param name="carts">The picking carts.</param>
public sealed class PickingWavePreviewLookups(
    IRepository<Warehouse> warehouses,
    IRepository<Contact> contacts,
    IRepository<ShippingCarrier> carriers,
    IRepository<StockItemCategory> categories,
    IRepository<SalesOrder> orders,
    IRepository<PickingCart> carts)
{
    /// <summary>Checks the rows the filters name.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="query">The filters.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the checks are done.</returns>
    public Task CheckAsync(ICollection<ValidationFailure> failures, PreviewPickingWaveQuery query, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(query);
        return CheckCoreAsync(failures, query, cancellationToken);
    }

    private static List<Guid> Parse(IReadOnlyList<string>? values) =>
        values is null ? [] : [.. values.Select(v => Guid.TryParse(v, out var id) ? id : Guid.Empty).Where(id => id != Guid.Empty)];

    private static void Invalid(ICollection<ValidationFailure> failures, string field, IReadOnlyList<string>? sent, HashSet<Guid> known)
    {
        for (var index = 0; sent is not null && index < sent.Count; index++)
        {
            if (Guid.TryParse(sent[index], out var id) && !known.Contains(id))
            {
                var path = field + "." + index.ToString(CultureInfo.InvariantCulture);
                ContractRules.Add(failures, path, $"The selected {ContractRules.Label(path)} is invalid.");
            }
        }
    }

    private async Task CheckCoreAsync(ICollection<ValidationFailure> failures, PreviewPickingWaveQuery query, CancellationToken cancellationToken)
    {
        if (query.WarehouseId.Value is { } warehouse && !await warehouses.AnyAsync(w => w.Id == warehouse, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "warehouse_id", "The selected warehouse id is invalid.");
        }

        if (query.CustomerId.Value is { } customer && !await contacts.AnyAsync(c => c.Id == customer, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "customer_id", "The selected customer id is invalid.");
        }

        if (query.ProductCategoryId.Value is { } category && !await categories.AnyAsync(c => c.Id == category, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "product_category_id", "The selected product category id is invalid.");
        }

        if (query.CartId.Value is { } cart && !await carts.AnyAsync(c => c.Id == cart, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "cart_id", "The selected cart id is invalid.");
        }

        var carrierIds = Parse(query.CarrierIds.Value);
        if (carrierIds.Count > 0)
        {
            var known = (await carriers.ListAsync(c => carrierIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).Select(c => c.Id).ToHashSet();
            Invalid(failures, "carrier_ids", query.CarrierIds.Value, known);
        }

        var orderIds = Parse(query.SalesOrderIds.Value);
        if (orderIds.Count > 0)
        {
            var known = (await orders.ListAsync(o => orderIds.Contains(o.Id), cancellationToken).ConfigureAwait(false)).Select(o => o.Id).ToHashSet();
            Invalid(failures, "sales_order_ids", query.SalesOrderIds.Value, known);
        }
    }
}
