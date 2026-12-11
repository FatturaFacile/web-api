// <copyright file="LotReferenceReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Traceability;

/// <summary>
/// Reads the items and suppliers a traceability view refers to, once each per request.
/// </summary>
/// <param name="items">The stock items.</param>
/// <param name="contacts">The contacts (suppliers).</param>
public sealed class LotReferenceReader(IRepository<StockItem> items, IRepository<Contact> contacts)
{
    private readonly Dictionary<Guid, StockItem?> _items = [];
    private readonly Dictionary<Guid, Contact?> _suppliers = [];

    /// <summary>
    /// Reads a stock item.
    /// </summary>
    /// <param name="id">The item.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The item, or <see langword="null"/> when it does not exist.</returns>
    public async Task<StockItem?> ItemAsync(Guid id, CancellationToken cancellationToken)
    {
        if (!_items.TryGetValue(id, out var item))
        {
            item = await items.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
            _items[id] = item;
        }

        return item;
    }

    /// <summary>
    /// Reads a supplier.
    /// </summary>
    /// <param name="id">The supplier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The supplier, or <see langword="null"/> when it does not exist.</returns>
    public async Task<Contact?> SupplierAsync(Guid id, CancellationToken cancellationToken)
    {
        if (!_suppliers.TryGetValue(id, out var supplier))
        {
            supplier = await contacts.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
            _suppliers[id] = supplier;
        }

        return supplier;
    }
}
