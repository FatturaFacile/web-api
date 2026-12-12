// <copyright file="SecondWeighingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Weighbridge;

/// <summary>
/// Handles <see cref="SecondWeighingCommand"/> (the legacy "WeighbridgeService::close"): the heavier weight is the gross whatever the
/// direction. A closed ticket cannot be closed again.
/// </summary>
/// <param name="tickets">The tickets.</param>
/// <param name="vehicles">The vehicle cards.</param>
/// <param name="weights">The weight reader.</param>
/// <param name="clock">The clock.</param>
public sealed class SecondWeighingCommandHandler(IRepository<WeighbridgeTicket> tickets, IRepository<WeighbridgeVehicle> vehicles, WeighbridgeWeights weights, IDateTimeProvider clock)
    : IRequestHandler<SecondWeighingCommand, WeighbridgeTicketDto>
{
    /// <inheritdoc />
    public Task<WeighbridgeTicketDto> Handle(SecondWeighingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WeighbridgeTicketDto> HandleCoreAsync(SecondWeighingCommand command, CancellationToken cancellationToken)
    {
        var ticket = await tickets.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(WeighbridgeTicket), command.Id);
        if (!string.Equals(ticket.Status, WeighbridgeTicket.Open, StringComparison.Ordinal))
        {
            throw InventoryWaveErrors.AlreadyClosed();
        }

        var useStoredTare = command.UseStoredTare.Value ?? false;
        decimal second;
        if (useStoredTare)
        {
            var vehicle = await vehicles.GetByIdAsync(ticket.VehicleId, cancellationToken).ConfigureAwait(false);
            second = vehicle?.StoredTareKg ?? throw InventoryWaveErrors.NoTare();
        }
        else
        {
            second = await weights.WeightAsync(command, cancellationToken).ConfigureAwait(false);
        }

        ticket.CloseWith(second, clock.UtcNow, useStoredTare);
        tickets.Update(ticket);
        return WeighbridgeTicketDto.From(ticket);
    }
}
