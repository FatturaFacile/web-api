// <copyright file="OpenWeighbridgeTicketCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Weighbridge;

/// <summary>
/// Handles <see cref="OpenWeighbridgeTicketCommand"/> (the legacy "WeighbridgeService::open"): the ticket "WB-yyyyMMdd-XXXXXX" starts
/// with the first weight; the customer defaults to the owner of the vehicle.
/// </summary>
/// <param name="tickets">The tickets.</param>
/// <param name="vehicles">The vehicle cards.</param>
/// <param name="weights">The weight reader.</param>
/// <param name="tenants">The active tenant.</param>
/// <param name="clock">The clock.</param>
public sealed class OpenWeighbridgeTicketCommandHandler(IRepository<WeighbridgeTicket> tickets, IRepository<WeighbridgeVehicle> vehicles, WeighbridgeWeights weights, ITenantProvider tenants, IDateTimeProvider clock)
    : IRequestHandler<OpenWeighbridgeTicketCommand, WeighbridgeTicketDto>
{
    private const int RandomLength = 6;

    /// <inheritdoc />
    public Task<WeighbridgeTicketDto> Handle(OpenWeighbridgeTicketCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WeighbridgeTicketDto> HandleCoreAsync(OpenWeighbridgeTicketCommand command, CancellationToken cancellationToken)
    {
        var vehicleId = command.WeighbridgeVehicleId.Value!.Value;
        var vehicle = await vehicles.GetByIdAsync(vehicleId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(WeighbridgeVehicle), vehicleId);
        var weight = await weights.WeightAsync(command, cancellationToken).ConfigureAwait(false);
        var now = clock.UtcNow;
        var number = string.Create(CultureInfo.InvariantCulture, $"WB-{now:yyyyMMdd}-") + Guid.NewGuid().ToString("N")[..RandomLength].ToUpperInvariant();
        var ticket = new WeighbridgeTicket(number, vehicle.Id, command.Direction.Value!, weight, now);
        ticket.AssignTenant(tenants.TenantId);
        ticket.Describe(command.ContactId.Value ?? vehicle.ContactId, command.StockItemId.Value);
        await tickets.AddAsync(ticket, cancellationToken).ConfigureAwait(false);
        return WeighbridgeTicketDto.From(ticket);
    }
}
