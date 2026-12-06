// <copyright file="ListSupplierCatalogsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.Catalogs;

/// <summary>
/// Lists the catalogue entries with their prices (Laravel "SupplierCatalogController::index").
/// </summary>
/// <param name="catalogs">The catalogue entries (tenant and company scoped).</param>
/// <param name="prices">The prices of the entries.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListSupplierCatalogsQueryHandler(IRepository<SupplierCatalog> catalogs, IRepository<SupplierPriceList> prices, IGridQuery gridQuery)
    : IRequestHandler<ListSupplierCatalogsQuery, GridResult<SupplierCatalogDto>>
{
    /// <inheritdoc />
    public Task<GridResult<SupplierCatalogDto>> Handle(ListSupplierCatalogsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<SupplierCatalog> Filter(IQueryable<SupplierCatalog> query, ListSupplierCatalogsQuery request)
    {
        if (!string.IsNullOrWhiteSpace(request.SupplierId))
        {
            var supplier = Guid.TryParse(request.SupplierId.Trim(), out var parsed) ? parsed : Guid.Empty;
            query = query.Where(c => c.SupplierId == supplier);
        }

        if (!string.IsNullOrWhiteSpace(request.InternalSku))
        {
            var sku = request.InternalSku.Trim();
            query = query.Where(c => c.InternalSku == sku);
        }

        return query;
    }

    private async Task<GridResult<SupplierCatalogDto>> HandleCoreAsync(ListSupplierCatalogsQuery request, CancellationToken cancellationToken)
    {
        var ordered = Filter(catalogs.Query(), request).OrderBy(c => c.Name).ThenBy(c => c.Id);
        var page = await gridQuery.ExecuteAsync(ordered, SupplierCatalogListing.Columns, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        var ids = page.Page?.Items.Select(c => c.Id).ToList() ?? [];
        var found = ids.Count == 0 ? [] : await prices.ListAsync(p => ids.Contains(p.SupplierCatalogId), cancellationToken).ConfigureAwait(false);
        var byCatalog = found.OrderBy(p => p.CreatedAt).ToLookup(p => p.SupplierCatalogId);
        return page.Map(c => SupplierCatalogPresenter.Map(c, byCatalog[c.Id]));
    }
}
