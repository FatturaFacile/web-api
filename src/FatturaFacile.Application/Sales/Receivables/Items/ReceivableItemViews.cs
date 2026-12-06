// <copyright file="ReceivableItemViews.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Receivables.Items;

/// <summary>
/// Builds the detail view of a receivable item: the item and its allocations (live and reversed).
/// </summary>
public static class ReceivableItemViews
{
    /// <summary>
    /// Builds the detail of an item.
    /// </summary>
    /// <param name="settlements">The allocation repository.</param>
    /// <param name="item">The item.</param>
    /// <param name="today">Today in the calendar of the tenant.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The item with its allocations ordered by value date.</returns>
    public static Task<ReceivableItemDto> DetailAsync(IRepository<ReceivableSettlement> settlements, ReceivableOpenItem item, DateOnly today, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(settlements);
        ArgumentNullException.ThrowIfNull(item);
        return DetailCoreAsync(settlements, item, today, cancellationToken);
    }

    private static async Task<ReceivableItemDto> DetailCoreAsync(IRepository<ReceivableSettlement> settlements, ReceivableOpenItem item, DateOnly today, CancellationToken cancellationToken)
    {
        var itemId = item.Id;
        var rows = await settlements.ListAsync(s => s.ReceivableItemId == itemId, cancellationToken).ConfigureAwait(false);
        return ReceivableProjection.ToDto(item, today, rows.OrderBy(s => s.ValueDate).ThenBy(s => s.CreatedAt));
    }
}
