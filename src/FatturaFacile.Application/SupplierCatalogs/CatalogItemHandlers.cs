// <copyright file="CatalogItemHandlers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierCatalogs;
using MediatR;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>The article search and the promotion.</summary>
/// <param name="items">The articles.</param>
/// <param name="search">Builds the queries.</param>
/// <param name="promoter">Creates the products.</param>
/// <param name="suppliers">The suppliers.</param>
/// <param name="paging">Paging.</param>
/// <param name="executor">Runs the queries.</param>
public sealed class CatalogItemHandlers(
    IRepository<ExternalCatalogItem> items,
    CatalogItemSearch search,
    CatalogPromoter promoter,
    CatalogSuppliers suppliers,
    CatalogPaging paging,
    IQueryExecutor executor)
    : IRequestHandler<ListCatalogItemsQuery, GridPagedResult<CatalogItemDto>>,
    IRequestHandler<GetCatalogItemFacetsQuery, CatalogFacetsDto>,
    IRequestHandler<GetCatalogItemQuery, CatalogItemDetailDto>,
    IRequestHandler<PromoteCatalogItemCommand, CatalogPromotionDto>
{
    private const int FacetLimit = 50;

    /// <inheritdoc/>
    public Task<GridPagedResult<CatalogItemDto>> Handle(ListCatalogItemsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return paging.PageAsync<ExternalCatalogItem, CatalogItemDto>(
            search.Filtered(request.Filter).OrderBy(i => i.SupplierSku).ThenBy(i => i.Id),
            request.Page,
            request.PerPage,
            rows => MapAsync(rows, cancellationToken),
            cancellationToken);
    }

    /// <inheritdoc/>
    public Task<CatalogFacetsDto> Handle(GetCatalogItemFacetsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return FacetsAsync(request.Filter, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<CatalogItemDetailDto> Handle(GetCatalogItemQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return DetailAsync(request.Id, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<CatalogPromotionDto> Handle(PromoteCatalogItemCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return PromoteAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<CatalogItemDto>> MapAsync(IReadOnlyList<ExternalCatalogItem> rows, CancellationToken cancellationToken)
    {
        var names = await suppliers.NamesAsync(rows.Select(r => r.SupplierId), cancellationToken).ConfigureAwait(false);
        return [.. rows.Select(r => CatalogItemViews.Map(r, names.GetValueOrDefault(r.SupplierId)))];
    }

    private async Task<CatalogFacetsDto> FacetsAsync(CatalogItemFilter filter, CancellationToken cancellationToken)
    {
        var etim = await executor.ToListAsync(
            search.Filtered(filter with { EtimClass = null }).Where(i => i.EtimClassCode != null)
                .GroupBy(i => i.EtimClassCode!).Select(g => new { Code = g.Key, Count = g.Count() }),
            cancellationToken).ConfigureAwait(false);
        var groups = await executor.ToListAsync(
            search.Filtered(filter with { MerchandiseGroup = null }).Where(i => i.MerchandiseGroupCode != null)
                .GroupBy(i => i.MerchandiseGroupCode!).Select(g => new { Code = g.Key, Count = g.Count() }),
            cancellationToken).ConfigureAwait(false);
        var perSupplier = await executor.ToListAsync(
            search.Filtered(filter with { SupplierIds = [] }).GroupBy(i => i.SupplierId).Select(g => new { Id = g.Key, Count = g.Count() }),
            cancellationToken).ConfigureAwait(false);
        var names = await suppliers.NamesAsync(perSupplier.Select(s => s.Id), cancellationToken).ConfigureAwait(false);
        return new CatalogFacetsDto(
            [.. etim.OrderByDescending(f => f.Count).Take(FacetLimit).Select(f => new CatalogFacetDto(f.Code, Name: null, f.Count))],
            [.. groups.OrderByDescending(f => f.Count).Take(FacetLimit).Select(f => new CatalogFacetDto(f.Code, Name: null, f.Count))],
            [.. perSupplier.OrderByDescending(f => f.Count).Take(FacetLimit * 2).Select(f => new CatalogFacetDto(f.Id.ToString(), names.GetValueOrDefault(f.Id), f.Count))]);
    }

    private async Task<ExternalCatalogItem> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await items.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw CatalogErrors.Missing("item");

    private async Task<CatalogItemDetailDto> DetailAsync(Guid id, CancellationToken cancellationToken)
    {
        var item = await RequireAsync(id, cancellationToken).ConfigureAwait(false);
        var variants = Gtin.Variants(item.EanGtin).ToList();
        var key = item.ManufacturerKey ?? "-";
        var others = await items.ListAsync(i => i.Id != id && ((i.EanGtin != null && variants.Contains(i.EanGtin)) || i.ManufacturerKey == key), cancellationToken).ConfigureAwait(false);
        var views = await MapAsync([item, .. others.OrderBy(o => o.NetPrice).Take(100)], cancellationToken).ConfigureAwait(false);
        return new CatalogItemDetailDto(views[0], item.ImportId, item.LongDescription, item.EtimVersion, item.IsNetPrice, item.VatRate, item.ValidFrom, [.. views.Skip(1)]);
    }

    private async Task<CatalogPromotionDto> PromoteAsync(PromoteCatalogItemCommand command, CancellationToken cancellationToken)
    {
        var item = await RequireAsync(command.Id, cancellationToken).ConfigureAwait(false);
        return await promoter.PromoteAsync(item, command.Input.MarkupPercent, command.Input.SalePrice, cancellationToken).ConfigureAwait(false);
    }
}
