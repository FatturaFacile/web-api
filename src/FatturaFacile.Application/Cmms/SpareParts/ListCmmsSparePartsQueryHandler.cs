// <copyright file="ListCmmsSparePartsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Cmms;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Cmms.SpareParts;

/// <summary>Handles <see cref="ListCmmsSparePartsQuery"/>.</summary>
/// <param name="spareParts">The spare parts.</param>
/// <param name="products">The catalogue products.</param>
/// <param name="book">The spare part reader.</param>
/// <param name="executor">The query executor.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListCmmsSparePartsQueryHandler(
    IRepository<CmmsSparePart> spareParts,
    IRepository<CatalogProduct> products,
    CmmsSparePartBook book,
    IQueryExecutor executor,
    IGridQuery gridQuery) : IRequestHandler<ListCmmsSparePartsQuery, GridResult<CmmsSparePartDto>>
{
    private static readonly GridColumnMap<CmmsSparePart> Columns = new GridColumnMap<CmmsSparePart>()
        .Add("id", x => x.Id)
        .Add("asset_id", x => x.AssetId)
        .Add("product_id", x => x.ProductId)
        .Add("is_critical", x => x.IsCritical);

    /// <inheritdoc/>
    public Task<GridResult<CmmsSparePartDto>> Handle(ListCmmsSparePartsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    [SuppressMessage("Globalization", "CA1304:Specify CultureInfo", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Usage", "MA0001:StringComparison is missing", Justification = "The expression is translated to SQL by EF Core.")]
    private IQueryable<Guid> Matching(string term) =>
        products.Query().Where(x => x.Sku.ToLower().Contains(term) || x.Name.ToLower().Contains(term)).Select(x => x.Id);

    private IQueryable<CmmsSparePart> Select(CmmsSparePartFilters filters)
    {
        var query = spareParts.Query();
        if (filters.AssetId is { } asset)
        {
            query = query.Where(x => x.AssetId == asset);
        }

        if (filters.IsCritical is { } critical)
        {
            query = query.Where(x => x.IsCritical == critical);
        }

        if (filters.Search is { } search)
        {
            var matching = Matching(search.Trim().ToLowerInvariant());
            query = query.Where(x => matching.Contains(x.ProductId));
        }

        return query.OrderByDescending(x => x.IsCritical).ThenBy(x => x.CreatedAt).ThenBy(x => x.Id);
    }

    private async Task<GridResult<CmmsSparePartDto>> HandleCoreAsync(ListCmmsSparePartsQuery request, CancellationToken cancellationToken)
    {
        var query = Select(request.Filters);
        if (request.Filters.Health is { } health && request.Grid.ValuesColumn is null)
        {
            // The stock state is computed, so it is filtered and paged after the read.
            var all = await executor.ToListAsync(query, cancellationToken).ConfigureAwait(false);
            var matching = (await book.DescribeAsync(all, cancellationToken).ConfigureAwait(false))
                .Where(x => string.Equals(x.Health, health, StringComparison.Ordinal))
                .ToList();
            var page = matching.Skip((request.Grid.Page - 1) * request.Grid.PerPage).Take(request.Grid.PerPage).ToList();
            return GridResult.FromPage(new GridPagedResult<CmmsSparePartDto>(page, matching.Count, request.Grid.Page, request.Grid.PerPage));
        }

        var result = await gridQuery.ExecuteAsync(query, Columns, request.Grid, x => x, cancellationToken).ConfigureAwait(false);
        IReadOnlyList<CmmsSparePart> rows = result.IsValues ? [] : [.. result.Page!.Items];
        var described = (await book.DescribeAsync(rows, cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id);
        return result.Map(x => described[x.Id]);
    }
}
