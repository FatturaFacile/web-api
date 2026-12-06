// <copyright file="ListSalesOrdersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using AutoMapper.QueryableExtensions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Orders;

/// <summary>
/// Handles <see cref="ListSalesOrdersQuery"/>: the rows carry the contact summary and the number of lines, but no
/// lines.
/// </summary>
/// <param name="orders">The order repository.</param>
/// <param name="items">The line repository.</param>
/// <param name="contacts">The contact repository.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListSalesOrdersQueryHandler(
    IRepository<SalesOrder> orders,
    IRepository<SalesOrderItem> items,
    IRepository<Contact> contacts,
    IGridQuery gridQuery,
    IMapper mapper)
    : IRequestHandler<ListSalesOrdersQuery, GridResult<SalesOrderDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<SalesOrderDto>> Handle(ListSalesOrdersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<SalesOrderDto>> HandleCoreAsync(ListSalesOrdersQuery request, CancellationToken cancellationToken)
    {
        var query = orders.Query();
        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            var status = request.Status.Trim();
            query = query.Where(o => o.Status == status);
        }

        var result = await gridQuery.ExecuteAsync(
            query.OrderByDescending(o => o.Date).ThenByDescending(o => o.CreatedAt).ThenBy(o => o.Id),
            SalesOrderListing.Columns,
            request.Grid,
            rows => rows.ProjectTo<SalesOrderDto>(mapper.ConfigurationProvider),
            cancellationToken).ConfigureAwait(false);
        if (result.Page is not { } page)
        {
            return result;
        }

        var orderIds = page.Items.Select(o => o.Id).ToList();
        var contactIds = page.Items.Select(o => o.ContactId).Distinct().ToList();
        var names = (await contacts.ListAsync(c => contactIds.Contains(c.Id), cancellationToken).ConfigureAwait(false))
            .ToDictionary(c => c.Id, SalesOrderAssembler.Summarize);
        var counts = (await items.ListAsync(i => orderIds.Contains(i.SalesOrderId), cancellationToken).ConfigureAwait(false))
            .GroupBy(i => i.SalesOrderId)
            .ToDictionary(group => group.Key, group => group.Count());
        return result.Map(order => order with
        {
            Contact = names.GetValueOrDefault(order.ContactId),
            ItemsCount = counts.GetValueOrDefault(order.Id),
        });
    }
}
