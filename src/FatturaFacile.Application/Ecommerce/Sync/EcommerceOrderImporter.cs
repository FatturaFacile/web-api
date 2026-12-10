// <copyright file="EcommerceOrderImporter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ecommerce.Common;
using FatturaFacile.Domain.Ecommerce;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ecommerce.Sync;

/// <summary>
/// Imports one shop order as a sales order, exactly once. The order is recorded in "ecommerce_mappings", so importing
/// it again only synchronises a changed status.
/// </summary>
/// <param name="mappings">The mappings.</param>
/// <param name="creator">The creator of the sales orders.</param>
/// <param name="synchroniser">The synchroniser of the statuses.</param>
public sealed class EcommerceOrderImporter(
    IRepository<EcommerceMapping> mappings,
    EcommerceOrderCreator creator,
    EcommerceOrderSynchroniser synchroniser)
{
    /// <summary>Imports a shop order.</summary>
    /// <param name="channel">The channel the order comes from.</param>
    /// <param name="remote">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>What happened to the order.</returns>
    public Task<EcommerceImportResult> ImportAsync(EcommerceChannel channel, RemoteOrder remote, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(channel);
        ArgumentNullException.ThrowIfNull(remote);
        return ImportCoreAsync(channel, remote, cancellationToken);
    }

    private async Task<EcommerceImportResult> ImportCoreAsync(EcommerceChannel channel, RemoteOrder remote, CancellationToken cancellationToken)
    {
        var mapping = (await mappings.ListAsync(
            m => m.ChannelId == channel.Id && m.EntityType == EcommerceEntityTypes.Order && m.RemoteId == remote.RemoteId,
            cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        return mapping is null
            ? await creator.CreateAsync(channel, remote, cancellationToken).ConfigureAwait(false)
            : await synchroniser.SynchroniseAsync(channel, mapping, remote, cancellationToken).ConfigureAwait(false);
    }
}
