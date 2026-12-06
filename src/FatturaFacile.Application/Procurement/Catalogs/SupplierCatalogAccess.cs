// <copyright file="SupplierCatalogAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.Catalogs;

/// <summary>
/// Loads the catalogue entries the handlers work on (a missing or foreign entry does not exist) together with their prices.
/// </summary>
/// <param name="catalogs">The catalogue entries (tenant and company scoped).</param>
/// <param name="prices">The prices of the entries.</param>
public sealed class SupplierCatalogAccess(IRepository<SupplierCatalog> catalogs, IRepository<SupplierPriceList> prices)
{
    /// <summary>
    /// Loads a catalogue entry for change.
    /// </summary>
    /// <param name="id">The entry.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked entry.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The entry does not exist.</exception>
    public Task<SupplierCatalog> RequireAsync(Guid id, CancellationToken cancellationToken) => RequireCoreAsync(id, cancellationToken);

    /// <summary>
    /// Loads the prices of an entry, oldest first.
    /// </summary>
    /// <param name="catalogId">The entry.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The prices.</returns>
    public Task<IReadOnlyList<SupplierPriceList>> PricesOfAsync(Guid catalogId, CancellationToken cancellationToken) => PricesOfCoreAsync(catalogId, cancellationToken);

    /// <summary>
    /// Maps an entry with its prices to the response contract.
    /// </summary>
    /// <param name="catalog">The entry.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response record.</returns>
    public Task<SupplierCatalogDto> PresentAsync(SupplierCatalog catalog, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        return PresentCoreAsync(catalog, cancellationToken);
    }

    private async Task<SupplierCatalog> RequireCoreAsync(Guid id, CancellationToken cancellationToken) =>
        await catalogs.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw ProcurementErrors.CatalogMissing();

    private async Task<IReadOnlyList<SupplierPriceList>> PricesOfCoreAsync(Guid catalogId, CancellationToken cancellationToken)
    {
        var rows = await prices.ListAsync(p => p.SupplierCatalogId == catalogId, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(p => p.CreatedAt)];
    }

    private async Task<SupplierCatalogDto> PresentCoreAsync(SupplierCatalog catalog, CancellationToken cancellationToken) =>
        SupplierCatalogPresenter.Map(catalog, await PricesOfCoreAsync(catalog.Id, cancellationToken).ConfigureAwait(false));
}
