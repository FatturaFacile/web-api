// <copyright file="BillWeighbridgeTicketCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Inventory.Weighbridge;

/// <summary>
/// Handles <see cref="BillWeighbridgeTicketCommand"/> (the legacy "WeighbridgeService::bill"): the net weight is converted to the
/// billing unit (kg, tonnes, or cubic metres through the density of the load) and set on the delivery note line.
/// </summary>
/// <param name="tickets">The tickets.</param>
/// <param name="lines">The delivery note lines.</param>
/// <param name="notes">The delivery notes.</param>
public sealed class BillWeighbridgeTicketCommandHandler(IRepository<WeighbridgeTicket> tickets, IRepository<DeliveryNoteItem> lines, IRepository<DeliveryNote> notes)
    : IRequestHandler<BillWeighbridgeTicketCommand, WeighbridgeTicketDto>
{
    private const decimal KgPerTonne = 1000m;

    /// <inheritdoc />
    public Task<WeighbridgeTicketDto> Handle(BillWeighbridgeTicketCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static decimal Convert(decimal netKg, string uom, decimal? density) => uom switch
    {
        "t" => Math.Round(netKg / KgPerTonne, 4, MidpointRounding.AwayFromZero),
        "m3" => density is > 0m ? Math.Round(netKg / density.Value, 4, MidpointRounding.AwayFromZero) : throw InventoryWaveErrors.NoDensity(),
        _ => Math.Round(netKg, 4, MidpointRounding.AwayFromZero),
    };

    private async Task<WeighbridgeTicketDto> HandleCoreAsync(BillWeighbridgeTicketCommand command, CancellationToken cancellationToken)
    {
        var ticket = await tickets.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(WeighbridgeTicket), command.Id);
        if (!string.Equals(ticket.Status, WeighbridgeTicket.Closed, StringComparison.Ordinal))
        {
            throw InventoryWaveErrors.CannotBill();
        }

        var lineId = command.DeliveryNoteItemId.Value!.Value;
        var line = await lines.GetByIdAsync(lineId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(DeliveryNoteItem), lineId);
        var note = await notes.GetByIdAsync(line.DeliveryNoteId, cancellationToken).ConfigureAwait(false);
        if (note is not null && string.Equals(note.Status, DeliveryNoteStatus.Invoiced, StringComparison.Ordinal))
        {
            throw InventoryWaveErrors.InvoicedNote();
        }

        var uom = command.BillingUom.Value!;
        var quantity = Convert(ticket.NetKg ?? 0m, uom, command.DensityKgM3.Value);
        if (quantity <= 0m)
        {
            throw InventoryWaveErrors.CannotBill();
        }

        line.SetWeighed(quantity, uom, ticket.Id);
        lines.Update(line);
        ticket.BillOn(line.Id, uom, command.DensityKgM3.Value, quantity);
        tickets.Update(ticket);
        return WeighbridgeTicketDto.From(ticket);
    }
}
