// <copyright file="StoreWeighbridgeReadingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Weighbridge;

/// <summary>
/// Handles <see cref="StoreWeighbridgeReadingCommand"/> (the legacy "WeighbridgeController::storeReading").
/// </summary>
/// <param name="readings">The readings.</param>
/// <param name="tenants">The active tenant.</param>
/// <param name="clock">The clock.</param>
public sealed class StoreWeighbridgeReadingCommandHandler(IRepository<WeighbridgeReading> readings, ITenantProvider tenants, IDateTimeProvider clock)
    : IRequestHandler<StoreWeighbridgeReadingCommand, WeighbridgeReadingDto>
{
    /// <inheritdoc />
    public Task<WeighbridgeReadingDto> Handle(StoreWeighbridgeReadingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WeighbridgeReadingDto> HandleCoreAsync(StoreWeighbridgeReadingCommand command, CancellationToken cancellationToken)
    {
        var reading = new WeighbridgeReading(
            command.DeviceCode.Value!,
            Math.Round(command.WeightKg.Value!.Value, 3, MidpointRounding.AwayFromZero),
            command.IsStable.Value ?? true,
            command.ReadAt.Value ?? clock.UtcNow);
        reading.AssignTenant(tenants.TenantId);
        await readings.AddAsync(reading, cancellationToken).ConfigureAwait(false);
        return WeighbridgeReader.Reading(reading);
    }
}
