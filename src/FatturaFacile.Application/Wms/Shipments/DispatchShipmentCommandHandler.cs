// <copyright file="DispatchShipmentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Wms.LoadUnits;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.Shipments;

/// <summary>
/// Books the content of the shipment out of the staging bins and marks the units shipped.
/// </summary>
/// <param name="shipments">The shipments.</param>
/// <param name="packages">The shipment load units.</param>
/// <param name="units">The load units.</param>
/// <param name="family">The nested units.</param>
/// <param name="issuer">The goods issue.</param>
/// <param name="reader">The reader.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DispatchShipmentCommandHandler(
    IRepository<WmsShipment> shipments,
    IRepository<WmsShipmentLoadUnit> packages,
    IRepository<LoadUnit> units,
    LoadUnitFamily family,
    ShipmentGoodsIssuer issuer,
    ShipmentReader reader,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DispatchShipmentCommand, ShipmentDto>
{
    /// <inheritdoc />
    public Task<ShipmentDto> Handle(DispatchShipmentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ShipmentDto> HandleCoreAsync(DispatchShipmentCommand command, CancellationToken cancellationToken)
    {
        var shipment = await shipments.GetByIdAsync(command.ShipmentId, cancellationToken).ConfigureAwait(false) ?? throw ShipmentErrors.NotFound();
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
        return await reader.PresentOneAsync(shipment, cancellationToken).ConfigureAwait(false);
    }
}
