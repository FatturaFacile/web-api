// <copyright file="AffectedBomActivator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionMasterData.Boms;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Plm.ChangeOrders;

/// <summary>Activates the draft bills of materials linked to a change order, with the rules of manufacturing.</summary>
/// <param name="store">The store.</param>
/// <param name="boms">The bills of materials.</param>
/// <param name="explosion">The bill lines.</param>
/// <param name="sender">The sender.</param>
public sealed class AffectedBomActivator(ChangeOrderStore store, IRepository<BillOfMaterials> boms, BomExploder explosion, ISender sender)
{
    /// <summary>Activates the draft bills that have components.</summary>
    /// <param name="orderId">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task ActivateAsync(Guid orderId, CancellationToken cancellationToken)
    {
        foreach (var link in await store.ListBomsAsync(orderId, cancellationToken).ConfigureAwait(false))
        {
            var bom = await boms.GetByIdAsync(link.BomId, cancellationToken).ConfigureAwait(false);
            if (bom is not null
                && string.Equals(bom.Status, ManufacturingVocabulary.Draft, StringComparison.Ordinal)
                && (await explosion.ListLinesAsync(bom.Id, cancellationToken).ConfigureAwait(false)).Count > 0)
            {
                _ = await sender.Send(new ActivateBomCommand(bom.Id), cancellationToken).ConfigureAwait(false);
            }
        }
    }
}
