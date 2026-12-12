// <copyright file="CreateWeighbridgeVehicleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Weighbridge;

/// <summary>
/// Handles <see cref="CreateWeighbridgeVehicleCommand"/> (the legacy "WeighbridgeController::storeVehicle").
/// </summary>
/// <param name="vehicles">The vehicle cards.</param>
/// <param name="tenants">The active tenant.</param>
public sealed class CreateWeighbridgeVehicleCommandHandler(IRepository<WeighbridgeVehicle> vehicles, ITenantProvider tenants)
    : IRequestHandler<CreateWeighbridgeVehicleCommand, WeighbridgeVehicleDto>
{
    /// <inheritdoc />
    public Task<WeighbridgeVehicleDto> Handle(CreateWeighbridgeVehicleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WeighbridgeVehicleDto> HandleCoreAsync(CreateWeighbridgeVehicleCommand command, CancellationToken cancellationToken)
    {
        var vehicle = new WeighbridgeVehicle(command.LicensePlate.Value!);
        vehicle.AssignTenant(tenants.TenantId);
        vehicle.Describe(command.CardNumber.Value, command.ContactId.Value, command.StoredTareKg.Value, command.TareRecordedOn.Value, command.Notes.Value);
        await vehicles.AddAsync(vehicle, cancellationToken).ConfigureAwait(false);
        return WeighbridgeReader.Vehicle(vehicle);
    }
}
