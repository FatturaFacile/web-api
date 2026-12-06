// <copyright file="ListPurchaseOrdersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using AutoMapper.QueryableExtensions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Purchases.Orders;

/// <summary>
/// Handles <see cref="ListPurchaseOrdersQuery"/> (Laravel "PurchasesController::orders", which loads the supplier and the
/// lines of every order of the page).
/// </summary>
/// <param name="orders">The order repository.</param>
/// <param name="items">The line repository.</param>
/// <param name="contacts">The contact repository.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListPurchaseOrdersQueryHandler(
    IRepository<PurchaseOrder> orders,
    IRepository<PurchaseOrderItem> items,
    IRepository<Contact> contacts,
    IGridQuery gridQuery,
    IMapper mapper)
    : IRequestHandler<ListPurchaseOrdersQuery, GridResult<PurchaseOrderDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<PurchaseOrderDto>> Handle(ListPurchaseOrdersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<PurchaseOrderDto>> HandleCoreAsync(ListPurchaseOrdersQuery request, CancellationToken cancellationToken)
    {
        var result = await gridQuery.ExecuteAsync(
            orders.Query().OrderByDescending(o => o.Date).ThenByDescending(o => o.CreatedAt).ThenBy(o => o.Id),
            PurchaseOrderListing.Columns,
            request.Grid,
            rows => rows.ProjectTo<PurchaseOrderDto>(mapper.ConfigurationProvider),
            cancellationToken).ConfigureAwait(false);
        if (result.Page is not { } page)
        {
            return result;
        }

        var orderIds = page.Items.Select(o => o.Id).ToList();
        var supplierIds = page.Items.Select(o => o.SupplierId).Distinct().ToList();
        var suppliers = (await contacts.ListAsync(c => supplierIds.Contains(c.Id), cancellationToken).ConfigureAwait(false))
            .ToDictionary(c => c.Id, c => PurchaseSupplierDto.From(c));
        var lines = (await items.ListAsync(i => orderIds.Contains(i.PurchaseOrderId), cancellationToken).ConfigureAwait(false))
            .OrderBy(i => i.Position)
            .ThenBy(i => i.Id)
            .GroupBy(i => i.PurchaseOrderId)
            .ToDictionary(group => group.Key, group => (IReadOnlyList<PurchaseOrderItemDto>)[.. group.Select(mapper.Map<PurchaseOrderItemDto>)]);
        return result.Map(order => order with
        {
            Supplier = suppliers.GetValueOrDefault(order.SupplierId),
            Items = lines.GetValueOrDefault(order.Id, []),
        });
    }
}
