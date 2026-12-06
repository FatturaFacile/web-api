// <copyright file="PriceListLoopGuard.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Catalog.PriceLists;

/// <summary>
/// Detects parent chains that would loop (Laravel "PriceResolver::wouldLoop").
/// </summary>
/// <param name="priceLists">The price list repository.</param>
public sealed class PriceListLoopGuard(IRepository<PriceList> priceLists)
{
    /// <summary>
    /// Determines whether making a list a child of a parent would create a loop: the parent is the list itself or has
    /// the list among its ancestors.
    /// </summary>
    /// <param name="listId">The list that gets the parent.</param>
    /// <param name="parentId">The new parent.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when the chain would loop.</returns>
    public async Task<bool> WouldLoopAsync(Guid listId, Guid parentId, CancellationToken cancellationToken)
    {
        var visited = new HashSet<Guid>();
        Guid? current = parentId;
        while (current is { } id)
        {
            if (id == listId)
            {
                return true;
            }

            if (!visited.Add(id))
            {
                return false;
            }

            var list = await priceLists.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
            current = list?.ParentPriceListId;
        }

        return false;
    }
}
