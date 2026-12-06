// <copyright file="DropshipmentLoader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.Dropshipments;

/// <summary>
/// Presents a dropshipment with the virtual stock movements it booked.
/// </summary>
/// <param name="movements">The virtual stock movements.</param>
public sealed class DropshipmentLoader(IRepository<PurchaseOrderVirtualStockMovement> movements)
{
    /// <summary>
    /// Presents a dropshipment with its movements, oldest first.
    /// </summary>
    /// <param name="dropship">The dropshipment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resource, with the movements.</returns>
    public Task<DropshipmentDto> PresentWithMovementsAsync(PurchaseOrderDropship dropship, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(dropship);
        return PresentCoreAsync(dropship, cancellationToken);
    }

    private async Task<DropshipmentDto> PresentCoreAsync(PurchaseOrderDropship dropship, CancellationToken cancellationToken)
    {
        var rows = await movements.ListAsync(m => m.DropshipId == dropship.Id, cancellationToken).ConfigureAwait(false);
        return DropshipmentPresenter.Map(dropship, [.. rows.OrderBy(m => m.MovedAt).ThenBy(m => m.Id)]);
    }
}
