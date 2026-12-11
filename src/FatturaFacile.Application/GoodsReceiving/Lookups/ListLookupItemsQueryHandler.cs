// <copyright file="ListLookupItemsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.GoodsReceiving.Lookups;

/// <summary>
/// Handles <see cref="ListLookupItemsQuery"/> (Laravel "GoodsReceivingLookupService::items").
/// </summary>
/// <param name="items">The stock items.</param>
/// <param name="executor">The query executor.</param>
public sealed class ListLookupItemsQueryHandler(IRepository<StockItem> items, IQueryExecutor executor)
    : IRequestHandler<ListLookupItemsQuery, IReadOnlyList<ItemLookupDto>>
{
    /// <summary>The most items an answer carries.</summary>
    public const int Limit = 25;

    /// <inheritdoc/>
    public Task<IReadOnlyList<ItemLookupDto>> Handle(ListLookupItemsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var source = items.Query();
        if (!string.IsNullOrWhiteSpace(request.Query))
        {
            var text = request.Query.Trim();
            var like = text.ToLowerInvariant();
            source = source.Where(i => i.Sku.ToLowerInvariant().Contains(like) || i.Name.ToLowerInvariant().Contains(like) || i.BarcodeEan13 == text || i.BarcodeCustom == text);
        }

        return executor.ToListAsync(
            source.OrderBy(i => i.Sku).Take(Limit).Select(i => new ItemLookupDto(i.Id, i.Sku, i.Name, i.BarcodeEan13 ?? i.BarcodeCustom)),
            cancellationToken);
    }
}
