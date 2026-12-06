// <copyright file="SupplierCatalogItemResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// The <see cref="ICatalogItemResolver"/> of the requisitions (Laravel "CatalogItemResolverAdapter"): a supplier catalogue
/// entry of the tenant resolves first, with its supplier, description, unit and the lowest valid price of today; any other
/// identifier falls back to <see cref="ProductCatalogItemResolver"/>.
/// </summary>
/// <param name="catalogs">The supplier catalogue entries.</param>
/// <param name="prices">The supplier price lists.</param>
/// <param name="products">The resolver of the inventory products.</param>
/// <param name="clock">The clock.</param>
public sealed class SupplierCatalogItemResolver(
    IRepository<SupplierCatalog> catalogs,
    IRepository<SupplierPriceList> prices,
    ProductCatalogItemResolver products,
    IDateTimeProvider clock) : ICatalogItemResolver
{
    /// <inheritdoc/>
    public Task<ResolvedCatalogItem?> ResolveAsync(Guid catalogItemId, CancellationToken cancellationToken) =>
        ResolveCoreAsync(catalogItemId, cancellationToken);

    private async Task<ResolvedCatalogItem?> ResolveCoreAsync(Guid catalogItemId, CancellationToken cancellationToken)
    {
        var entry = await catalogs.GetByIdAsync(catalogItemId, cancellationToken).ConfigureAwait(false);
        if (entry is null)
        {
            return await products.ResolveAsync(catalogItemId, cancellationToken).ConfigureAwait(false);
        }

        var today = DateOnly.FromDateTime(clock.UtcNow);
        var listed = await prices.ListAsync(p => p.SupplierCatalogId == entry.Id, cancellationToken).ConfigureAwait(false);
        var price = listed.Where(p => p.IsValidOn(today)).OrderBy(p => p.MinQuantity).FirstOrDefault()?.UnitPrice ?? 0m;
        return new ResolvedCatalogItem(
            entry.Id,
            entry.SupplierId,
            string.IsNullOrWhiteSpace(entry.Description) ? entry.Name : entry.Description,
            string.IsNullOrWhiteSpace(entry.Uom) ? "PCS" : entry.Uom,
            price);
    }
}
