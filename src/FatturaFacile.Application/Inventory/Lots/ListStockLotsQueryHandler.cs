// <copyright file="ListStockLotsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Lots;

/// <summary>
/// Handles <see cref="ListStockLotsQuery"/> (the legacy "StockLotController@index").
/// </summary>
/// <param name="lots">The stock lots.</param>
/// <param name="items">The stock items.</param>
/// <param name="gridQuery">The grid executor.</param>
/// <param name="builder">The DTO builder.</param>
/// <param name="clock">The clock.</param>
public sealed class ListStockLotsQueryHandler(IRepository<StockLot> lots, IRepository<StockItem> items, IGridQuery gridQuery, StockLotDtoBuilder builder, IDateTimeProvider clock)
    : IRequestHandler<ListStockLotsQuery, GridResult<StockLotDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<StockLotDto>> Handle(ListStockLotsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<StockLotDto>> HandleCoreAsync(ListStockLotsQuery request, CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(clock.UtcNow);
        var query = lots.Query();
        if (request.StockItemRequested)
        {
            var itemId = request.StockItemId ?? Guid.Empty;
            query = query.Where(l => l.StockItemId == itemId);
        }

        if (request.SupplierRequested)
        {
            var supplierId = request.SupplierId ?? Guid.Empty;
            query = query.Where(l => l.SupplierId == supplierId);
        }

        if (!string.IsNullOrEmpty(request.LotLevel))
        {
            var level = request.LotLevel;
            query = query.Where(l => l.LotLevel == level);
        }

        if (request.IsQuarantined is { } quarantined)
        {
            query = query.Where(l => l.IsQuarantined == quarantined);
        }

        if (!string.IsNullOrEmpty(request.ComplianceStatus))
        {
            var status = request.ComplianceStatus;
            query = string.Equals(status, StockLot.ComplianceExpired, StringComparison.Ordinal)
                ? query.Where(l => l.ComplianceStatus == StockLot.ComplianceExpired
                    || (l.ComplianceStatus == StockLot.ComplianceReleased && l.ExpirationDate != null && l.ExpirationDate < today))
                : query.Where(l => l.ComplianceStatus == status);
        }

        if (request.ExpiringWithinDays is { } days)
        {
            var limit = today.AddDays(days);
            query = query.Where(l => l.ExpirationDate != null && l.ExpirationDate <= limit);
        }

        if (!string.IsNullOrEmpty(request.Search))
        {
            var needle = request.Search.ToUpperInvariant();
            var itemRows = await items.ListAsync(i => i.Sku.ToUpperInvariant().Contains(needle) || i.Name.ToUpperInvariant().Contains(needle), cancellationToken).ConfigureAwait(false);
            var itemIds = itemRows.Select(i => i.Id).ToArray();
            query = query.Where(l => l.LotNumber.ToUpperInvariant().Contains(needle)
                || l.SupplierLotNumber!.ToUpperInvariant().Contains(needle)
                || l.CoaReference!.ToUpperInvariant().Contains(needle)
                || itemIds.Contains(l.StockItemId));
        }

        var ordered = query.OrderBy(l => l.ExpirationDate == null).ThenBy(l => l.ExpirationDate).ThenBy(l => l.Id);
        var page = await gridQuery.ExecuteAsync(ordered, StockLotListing.Columns, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        var rowsOfPage = page.Page is { } found ? found.Items : [];
        var dtos = await builder.BuildAsync([.. rowsOfPage], includeSerials: false, cancellationToken).ConfigureAwait(false);
        var byId = dtos.ToDictionary(d => d.Id);
        return page.Map(l => byId[l.Id]);
    }
}
