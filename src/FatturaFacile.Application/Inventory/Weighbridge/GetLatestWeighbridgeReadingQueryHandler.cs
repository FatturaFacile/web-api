// <copyright file="GetLatestWeighbridgeReadingQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Weighbridge;

/// <summary>
/// Handles <see cref="GetLatestWeighbridgeReadingQuery"/> (the legacy "WeighbridgeController::latestReading"): a device that never
/// read anything is a 404.
/// </summary>
/// <param name="readings">The readings.</param>
public sealed class GetLatestWeighbridgeReadingQueryHandler(IRepository<WeighbridgeReading> readings)
    : IRequestHandler<GetLatestWeighbridgeReadingQuery, WeighbridgeReadingDto>
{
    /// <inheritdoc />
    public Task<WeighbridgeReadingDto> Handle(GetLatestWeighbridgeReadingQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WeighbridgeReadingDto> HandleCoreAsync(GetLatestWeighbridgeReadingQuery query, CancellationToken cancellationToken)
    {
        var device = query.DeviceCode!;
        var latest = (await readings.ListAsync(r => r.DeviceCode == device, cancellationToken).ConfigureAwait(false))
            .OrderByDescending(r => r.ReadAt)
            .ThenByDescending(r => r.Id)
            .FirstOrDefault() ?? throw EntityNotFoundException.For(nameof(WeighbridgeReading), device);
        return WeighbridgeReader.Reading(latest);
    }
}
