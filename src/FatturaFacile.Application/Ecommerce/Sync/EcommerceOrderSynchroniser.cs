// <copyright file="EcommerceOrderSynchroniser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ecommerce.Channels;
using FatturaFacile.Application.Ecommerce.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Ecommerce;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Ecommerce.Sync;

/// <summary>
/// Synchronises the status of a sales order with a shop order that was imported before. An order whose status did not
/// change is a duplicate.
/// </summary>
/// <param name="orders">The sales orders.</param>
/// <param name="mappings">The mappings.</param>
/// <param name="events">The recorder of the document events.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class EcommerceOrderSynchroniser(
    IRepository<SalesOrder> orders,
    IRepository<EcommerceMapping> mappings,
    IDocumentEventRecorder events,
    IUnitOfWork unitOfWork)
{
    /// <summary>Synchronises the status of an imported order.</summary>
    /// <param name="channel">The channel the order comes from.</param>
    /// <param name="mapping">The mapping of the imported order.</param>
    /// <param name="remote">The shop order as it is now.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome.</returns>
    public Task<EcommerceImportResult> SynchroniseAsync(EcommerceChannel channel, EcommerceMapping mapping, RemoteOrder remote, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(channel);
        ArgumentNullException.ThrowIfNull(mapping);
        ArgumentNullException.ThrowIfNull(remote);
        return SynchroniseCoreAsync(channel, mapping, remote, cancellationToken);
    }

    private async Task<EcommerceImportResult> SynchroniseCoreAsync(EcommerceChannel channel, EcommerceMapping mapping, RemoteOrder remote, CancellationToken cancellationToken)
    {
        var order = await orders.GetByIdAsync(mapping.LocalId, cancellationToken).ConfigureAwait(false);
        var previous = EcommerceOrderExtra.Read(mapping, "canonical_status");
        var unchanged = string.Equals(previous, remote.CanonicalStatus, StringComparison.Ordinal)
            && string.Equals(EcommerceOrderExtra.Read(mapping, "status"), remote.Status, StringComparison.Ordinal);
        if (order is null || unchanged)
        {
            return new EcommerceImportResult(EcommerceImportStatuses.Duplicate, order?.Id);
        }

        order.ChangeStatus(EcommerceOrderStatusMap.LocalStatus(EcommerceChannelSecrets.ReadSettings(channel), remote));
        orders.Update(order);
        mapping.ExtraDataJson = EcommerceOrderExtra.Write(mapping, remote, unresolved: 0);
        mappings.Update(mapping);
        await events.RecordAsync(
            DocumentTypes.SalesOrder,
            order.Id,
            "ecommerce_status_changed",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["from"] = previous, ["to"] = remote.CanonicalStatus },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new EcommerceImportResult(EcommerceImportStatuses.Updated, order.Id);
    }
}
