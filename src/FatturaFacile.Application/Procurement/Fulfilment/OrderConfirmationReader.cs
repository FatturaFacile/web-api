// <copyright file="OrderConfirmationReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Loads the lines of supplier confirmations and presents them as confirmation resources: one query for every confirmation.
/// </summary>
/// <param name="lines">The lines of the confirmations.</param>
public sealed class OrderConfirmationReader(IRepository<PurchaseOrderConfirmationLine> lines)
{
    /// <summary>
    /// Presents confirmations with their lines.
    /// </summary>
    /// <param name="confirmations">The confirmations.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resources in the order of the input.</returns>
    public Task<IReadOnlyList<PurchaseOrderConfirmationDto>> PresentAsync(IReadOnlyList<PurchaseOrderConfirmation> confirmations, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(confirmations);
        return PresentCoreAsync(confirmations, cancellationToken);
    }

    private async Task<IReadOnlyList<PurchaseOrderConfirmationDto>> PresentCoreAsync(IReadOnlyList<PurchaseOrderConfirmation> confirmations, CancellationToken cancellationToken)
    {
        if (confirmations.Count == 0)
        {
            return [];
        }

        var ids = confirmations.Select(c => c.Id).ToList();
        var rows = await lines.ListAsync(l => ids.Contains(l.PurchaseOrderConfirmationId), cancellationToken).ConfigureAwait(false);
        var byConfirmation = rows.ToLookup(l => l.PurchaseOrderConfirmationId);
        return [.. confirmations.Select(c => FulfilmentPresenter.MapConfirmation(c, [.. byConfirmation[c.Id].OrderBy(l => l.Id)]))];
    }
}
