// <copyright file="ListInventoryBookExportsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Book;

/// <summary>
/// Handles <see cref="ListInventoryBookExportsQuery"/>.
/// </summary>
/// <param name="exports">The stored exports.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListInventoryBookExportsQueryHandler(IRepository<InventoryBookExport> exports, IGridQuery gridQuery)
    : IRequestHandler<ListInventoryBookExportsQuery, GridResult<InventoryBookExportDto>>
{
    private static readonly GridColumnMap<InventoryBookExport> Columns = new GridColumnMap<InventoryBookExport>()
        .Add("id", e => e.Id)
        .Add("year", e => e.Year)
        .Add("as_of", e => e.AsOf)
        .Add("warehouse_id", e => e.WarehouseId)
        .Add("status", e => e.Status)
        .Add("rows_count", e => e.RowsCount)
        .Add("generated_by", e => e.GeneratedBy)
        .Add("generated_at", e => e.GeneratedAt);

    /// <inheritdoc/>
    public Task<GridResult<InventoryBookExportDto>> Handle(ListInventoryBookExportsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<InventoryBookExportDto>> HandleCoreAsync(ListInventoryBookExportsQuery request, CancellationToken cancellationToken)
    {
        var query = exports.Query();
        if (request.Year is { } year)
        {
            query = query.Where(e => e.Year == year);
        }

        var ordered = query.OrderByDescending(e => e.GeneratedAt).ThenBy(e => e.Id);
        var page = await gridQuery.ExecuteAsync(ordered, Columns, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        return page.Map(InventoryBookExportDto.From);
    }
}
