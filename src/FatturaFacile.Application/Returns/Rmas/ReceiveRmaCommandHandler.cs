// <copyright file="ReceiveRmaCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Application.Returns.CustomerReturns;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;
using MediatR;

namespace FatturaFacile.Application.Returns.Rmas;

/// <summary>
/// Handles <see cref="ReceiveRmaCommand"/> (Laravel "RmaService::receive"): an approved return receives its goods; a line left out of
/// the body is received in full, and at least one line must arrive.
/// </summary>
/// <param name="reader">The return reader.</param>
/// <param name="rmas">The return authorisations.</param>
/// <param name="rmaLines">The lines of the return authorisations.</param>
/// <param name="booker">The stock bookings of the returns.</param>
/// <param name="clock">The clock.</param>
/// <param name="events">The document events.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ReceiveRmaCommandHandler(
    RmaReader reader,
    IRepository<Rma> rmas,
    IRepository<RmaLine> rmaLines,
    RmaStockBooker booker,
    IDateTimeProvider clock,
    IDocumentEventRecorder events,
    IUnitOfWork unitOfWork) : IRequestHandler<ReceiveRmaCommand, RmaDto>
{
    /// <inheritdoc/>
    public Task<RmaDto> Handle(ReceiveRmaCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static Dictionary<Guid, decimal> ReadQuantities(IReadOnlyList<ReceiveRmaLineInput> inputs, IReadOnlyList<RmaLine> lines)
    {
        var result = new Dictionary<Guid, decimal>();
        for (var index = 0; index < inputs.Count; index++)
        {
            var id = inputs[index].Id.Value!.Value;
            if (!lines.Any(l => l.Id == id))
            {
                throw ReturnsErrors.LineOutsideReturn(index);
            }

            result[id] = inputs[index].QuantityReceived.Value!.Value;
        }

        return result;
    }

    private async Task<RmaDto> HandleCoreAsync(ReceiveRmaCommand command, CancellationToken cancellationToken)
    {
        var rma = await reader.RequireAsync(command.Id, cancellationToken).ConfigureAwait(false);
        if (!RmaStatuses.CanMove(rma.Status, RmaStatuses.Received))
        {
            throw ReturnsErrors.Transition(rma.Status, RmaStatuses.Received);
        }

        var lines = await rmaLines.ListAsync(l => l.RmaId == rma.Id, cancellationToken).ConfigureAwait(false);
        var received = ReadQuantities(command.Lines.Value ?? [], lines);
        var any = false;
        foreach (var line in lines)
        {
            var quantity = received.TryGetValue(line.Id, out var asked) ? ReturnEligibilityCalculator.Fourth(asked) : line.Quantity;
            if (quantity < 0 || quantity > line.Quantity)
            {
                throw ReturnsErrors.ReceivedTooMuch(line.Description);
            }

            any = any || quantity > 0;
            line.RecordReceipt(quantity);
            rmaLines.Update(line);
        }

        if (!any)
        {
            throw ReturnsErrors.NothingArrived();
        }

        var warehouseId = await booker.WarehouseAsync(command.WarehouseId.Value ?? rma.WarehouseId, cancellationToken).ConfigureAwait(false);
        rma.Receive(clock.UtcNow, warehouseId);
        rmas.Update(rma);
        await events.RecordAsync(CreateRmaCommandHandler.EventType, rma.Id, "rma_received", payload: null, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.ShowAsync(rma, cancellationToken).ConfigureAwait(false);
    }
}
