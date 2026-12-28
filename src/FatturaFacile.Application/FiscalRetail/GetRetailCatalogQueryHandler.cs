// <copyright file="GetRetailCatalogQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.PointOfSale;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FiscalRetail;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Handles <see cref="GetRetailCatalogQuery"/>: same price as the till, same VAT, running promotions and sellable stock.</summary>
/// <param name="terminals">The tills.</param>
/// <param name="products">The products.</param>
/// <param name="categories">The categories.</param>
/// <param name="prices">The price book of the till.</param>
/// <param name="promotions">The promotions.</param>
/// <param name="stock">The stock.</param>
/// <param name="executor">The query executor.</param>
/// <param name="clock">The clock.</param>
public sealed class GetRetailCatalogQueryHandler(
    IRepository<PosTerminal> terminals,
    IRepository<CatalogProduct> products,
    IRepository<ProductCategory> categories,
    PosPriceBook prices,
    RetailPromotionReader promotions,
    RetailStockReader stock,
    IQueryExecutor executor,
    IDateTimeProvider clock) : IRequestHandler<GetRetailCatalogQuery, RetailCatalogDto>
{
    private const int DefaultLimit = 200;

    /// <inheritdoc/>
    public Task<RetailCatalogDto> Handle(GetRetailCatalogQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static RetailCatalogProductDto Row(CatalogProduct product, decimal unitPrice, decimal sellable, IReadOnlyList<RetailPromotion> running) =>
        new(
            product.Id,
            product.Sku,
            product.Barcode,
            product.Name,
            product.CategoryId,
            unitPrice,
            product.TaxRate,
            product.TrackInventory,
            product.TrackInventory ? sellable : null,
            [.. running.Where(r => r.ProductId is null || r.ProductId == product.Id).Select(r => new RetailCatalogPromotionDto(r.Code, r.Name, r.Type))],
            product.UpdatedAt ?? product.CreatedAt);

    [SuppressMessage("Globalization", "CA1304:Specify CultureInfo", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Globalization", "CA1862:Use the StringComparison method overloads to perform case-insensitive string comparisons", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    private IQueryable<CatalogProduct> Filtered(GetRetailCatalogQuery request)
    {
        var source = products.Query().Where(p => p.IsActive);
        if (request.CategoryId is { } category)
        {
            source = source.Where(p => p.CategoryId == category);
        }

        if (request.UpdatedSince is { } since)
        {
            var from = since.UtcDateTime;
            source = source.Where(p => (p.UpdatedAt ?? p.CreatedAt) >= from);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
#pragma warning disable MA0011 // Translated to SQL LOWER()
            var needle = request.Search.Trim().ToLowerInvariant();
            source = source.Where(p => p.Sku.ToLower().Contains(needle)
                || (p.Barcode != null && p.Barcode.ToLower().Contains(needle))
                || p.Name.ToLower().Contains(needle));
#pragma warning restore MA0011
        }

        return source.OrderBy(p => p.Name).ThenBy(p => p.Id);
    }

    private async Task<RetailCatalogDto> HandleCoreAsync(GetRetailCatalogQuery request, CancellationToken cancellationToken)
    {
        PosTerminal? terminal = null;
        if (request.PosTerminalId is { } id)
        {
            terminal = await terminals.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
                ?? throw EntityNotFoundException.For(nameof(PosTerminal), id);
        }

        var priceListId = request.PriceListId ?? terminal?.PriceListId;
        var warehouseId = request.WarehouseId ?? terminal?.WarehouseId;
        var found = await executor.ToListAsync(Filtered(request).Take(request.Limit ?? DefaultLimit), cancellationToken).ConfigureAwait(false);
        var ids = found.Select(p => p.Id).ToArray();
        var price = await prices.LoadAsync(priceListId, ids, cancellationToken).ConfigureAwait(false);
        var sellable = await stock.SellableAsync(warehouseId, ids, cancellationToken).ConfigureAwait(false);
        var running = await promotions.RunningAsync(cancellationToken).ConfigureAwait(false);
        var rows = found.Select(p => Row(p, price(p, 1m), sellable[p.Id], running)).ToList();
        var categoryIds = found.Select(p => p.CategoryId).OfType<Guid>().Distinct().ToArray();
        var named = await categories.ListAsync(c => categoryIds.Contains(c.Id), cancellationToken).ConfigureAwait(false);
        return new RetailCatalogDto(
            rows,
            [.. named.OrderBy(c => c.Name, StringComparer.OrdinalIgnoreCase).Select(c => new RetailCatalogCategoryDto(c.Id, c.Name))],
            priceListId,
            warehouseId,
            clock.UtcNow);
    }
}
