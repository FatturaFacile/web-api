// <copyright file="ShipmentDispatcher.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Wms.LoadUnits;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.Shipments;

/// <summary>
/// Books the content of a shipment out of the staging bins and marks the units and the shipment shipped.
/// </summary>
/// <param name="shipments">The shipments.</param>
/// <param name="packages">The shipment load units.</param>
/// <param name="units">The load units.</param>
/// <param name="family">The nested units.</param>
/// <param name="issuer">The goods issue.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ShipmentDispatcher(
    IRepository<WmsShipment> shipments,
    IRepository<WmsShipmentLoadUnit> packages,
    IRepository<LoadUnit> units,
    LoadUnitFamily family,
    ShipmentGoodsIssuer issuer,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
{
    /// <summary>Dispatches a labelled or manifested shipment.</summary>
    /// <param name="shipment">The shipment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task DispatchAsync(WmsShipment shipment, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(shipment);
        return DispatchCoreAsync(shipment, cancellationToken);
    }

    private async Task DispatchCoreAsync(WmsShipment shipment, CancellationToken cancellationToken)
    {
        if (!string.Equals(shipment.Status, WmsShipmentStatuses.Labelled, StringComparison.Ordinal)
            && !string.Equals(shipment.Status, WmsShipmentStatuses.Manifested, StringComparison.Ordinal))
        {
            throw ShipmentErrors.Status(shipment.Status);
        }

        var shipmentId = shipment.Id;
        var rows = await packages.ListAsync(p => p.ShipmentId == shipmentId, cancellationToken).ConfigureAwait(false);
        var loads = new List<(LoadUnit Root, IReadOnlyList<Guid> Family)>(rows.Count);
        foreach (var package in rows)
        {
            var root = await units.GetByIdAsync(package.LoadUnitId, cancellationToken).ConfigureAwait(false) ?? throw ShipmentErrors.UnitUnknown();
            if (root.BinId is null || !string.Equals(root.Status, WmsLoadUnitStatuses.Staged, StringComparison.Ordinal))
            {
                throw ShipmentErrors.UnitNotStaged(root.Lpn);
            }

            loads.Add((root, await family.IdsAsync(root.Id, cancellationToken).ConfigureAwait(false)));
        }

        await issuer.IssueAsync(shipment, loads.ConvertAll(l => (l.Root.BinId!.Value, l.Family)), cancellationToken).ConfigureAwait(false);

        var now = clock.UtcNow;
        foreach (var memberId in loads.SelectMany(l => l.Family))
        {
            var member = await units.GetByIdAsync(memberId, cancellationToken).ConfigureAwait(false) ?? throw ShipmentErrors.UnitUnknown();
            member.Ship(now);
            units.Update(member);
        }

        shipment.Dispatch(now);
        shipments.Update(shipment);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
