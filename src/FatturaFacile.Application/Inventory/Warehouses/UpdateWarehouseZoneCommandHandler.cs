// <copyright file="UpdateWarehouseZoneCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Warehouses;

/// <summary>
/// Handles <see cref="UpdateWarehouseZoneCommand"/>: the fields that are sent replace the stored ones.
/// </summary>
/// <param name="zones">The zones.</param>
/// <param name="reader">The structure reader.</param>
public sealed class UpdateWarehouseZoneCommandHandler(IRepository<WarehouseZone> zones, WarehouseStructureReader reader)
    : IRequestHandler<UpdateWarehouseZoneCommand, WarehouseZoneDto>
{
    /// <inheritdoc/>
    public Task<WarehouseZoneDto> Handle(UpdateWarehouseZoneCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WarehouseZoneDto> HandleCoreAsync(UpdateWarehouseZoneCommand command, CancellationToken cancellationToken)
    {
        var zone = await zones.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(WarehouseZone), command.Id);
        if (command.Name.HasValue)
        {
            zone.Rename(command.Name.Value!);
        }

        if (command.ZoneType.HasValue)
        {
            zone.SetType(command.ZoneType.Value!);
        }

        zones.Update(zone);
        var structure = await reader.ReadAsync([zone.WarehouseId], cancellationToken).ConfigureAwait(false);
        return new WarehouseZoneDto(zone.Id, zone.WarehouseId, zone.Code, zone.Name, zone.ZoneType, structure.BinsOfZone(zone.Id).Count);
    }
}
