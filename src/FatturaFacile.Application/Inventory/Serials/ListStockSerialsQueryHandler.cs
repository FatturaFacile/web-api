// <copyright file="ListStockSerialsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Serials;

/// <summary>
/// Handles <see cref="ListStockSerialsQuery"/> (the legacy "StockSerialController::index").
/// </summary>
/// <param name="serials">The serial numbers.</param>
/// <param name="items">The stock items.</param>
/// <param name="builder">The DTO builder.</param>
/// <param name="gridQuery">The grid query executor.</param>
/// <param name="clock">The clock.</param>
public sealed class ListStockSerialsQueryHandler(IRepository<StockSerialNumber> serials, IRepository<StockItem> items, StockSerialDtoBuilder builder, IGridQuery gridQuery, IDateTimeProvider clock)
    : IRequestHandler<ListStockSerialsQuery, GridResult<StockSerialDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<StockSerialDto>> Handle(ListStockSerialsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<StockSerialDto>> HandleCoreAsync(ListStockSerialsQuery request, CancellationToken cancellationToken)
    {
        var query = serials.Query();
        if (request.ItemFilterRequested)
        {
            var itemId = request.StockItemId ?? Guid.Empty;
            query = query.Where(s => s.StockItemId == itemId);
        }

        if (request.LotFilterRequested)
        {
            var lotId = request.LotId ?? Guid.Empty;
            query = query.Where(s => s.LotId == lotId);
        }

        if (request.Status is { } status)
        {
            query = query.Where(s => s.Status == status);
        }

        if (request.ComplianceStatus is { } compliance)
        {
            query = string.Equals(compliance, StockLot.ComplianceReleased, StringComparison.Ordinal)
                ? query.Where(s => s.ComplianceStatus == null || s.ComplianceStatus == compliance)
                : query.Where(s => s.ComplianceStatus == compliance);
        }

        if (request.WarehouseFilterRequested)
        {
            var warehouseId = request.WarehouseId ?? Guid.Empty;
            query = query.Where(s => s.CurrentWarehouseId == warehouseId);
        }

        if (request.CustomerFilterRequested)
        {
            var customerId = request.CustomerId ?? Guid.Empty;
            query = query.Where(s => s.ContactId == customerId);
        }

        if (request.WarrantyActive is { } active)
        {
            var today = DateOnly.FromDateTime(clock.UtcNow);
            query = active
                ? query.Where(s => s.WarrantyEndDate != null && s.WarrantyEndDate >= today && (s.WarrantyStartDate == null || s.WarrantyStartDate <= today))
                : query.Where(s => s.WarrantyEndDate == null || s.WarrantyEndDate < today || (s.WarrantyStartDate != null && s.WarrantyStartDate > today));
        }

        if (!string.IsNullOrEmpty(request.Search))
        {
            var needle = request.Search.ToUpperInvariant();
            var itemRows = await items.ListAsync(i => i.Sku.ToUpperInvariant().Contains(needle) || i.Name.ToUpperInvariant().Contains(needle), cancellationToken).ConfigureAwait(false);
            var itemIds = itemRows.Select(i => i.Id).ToArray();
            query = query.Where(s => s.SerialNumber.ToUpperInvariant().Contains(needle) || itemIds.Contains(s.StockItemId));
        }

        var ordered = query.OrderByDescending(s => s.CreatedAt).ThenBy(s => s.Id);
        var page = await gridQuery.ExecuteAsync(ordered, StockSerialListing.Columns, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        var rowsOfPage = page.Page is { } found ? found.Items : [];
        var dtos = await builder.BuildAsync([.. rowsOfPage], cancellationToken).ConfigureAwait(false);
        var byId = dtos.ToDictionary(d => d.Id);
        return page.Map(s => byId[s.Id]);
    }
}
