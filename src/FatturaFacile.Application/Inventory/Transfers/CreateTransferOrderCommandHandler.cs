// <copyright file="CreateTransferOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Inventory.Transfers;

/// <summary>
/// Handles <see cref="CreateTransferOrderCommand"/> (the legacy "TransferOrderService::create"): a draft order with the next "TO-" number
/// of the year and one line per requested item.
/// </summary>
/// <param name="orders">The transfer orders.</param>
/// <param name="lines">The lines.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="sequence">The document numbering.</param>
/// <param name="builder">The builder of the order resources.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class CreateTransferOrderCommandHandler(
    IRepository<TransferOrder> orders,
    IRepository<TransferOrderLine> lines,
    IRepository<Warehouse> warehouses,
    IDocumentSequence sequence,
    TransferOrderDtoBuilder builder,
    IUnitOfWork unitOfWork,
    IDateTimeProvider clock)
    : IRequestHandler<CreateTransferOrderCommand, TransferOrderDto>
{
    /// <inheritdoc/>
    public Task<TransferOrderDto> Handle(CreateTransferOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TransferOrderDto> HandleCoreAsync(CreateTransferOrderCommand command, CancellationToken cancellationToken)
    {
        var sourceId = command.SourceWarehouseId.Value!.Value;
        var destinationId = command.DestinationWarehouseId.Value!.Value;
        var source = await warehouses.GetByIdAsync(sourceId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(Warehouse), sourceId);
        _ = await warehouses.GetByIdAsync(destinationId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(Warehouse), destinationId);
        var number = (await sequence.NextAsync(DocumentTypes.InventoryTransferOrder, clock.UtcNow.Year, cancellationToken).ConfigureAwait(false)).Number;
        var order = new TransferOrder(number, sourceId, destinationId, TransferOrder.InterWarehouse);
        order.AssignCompany(source.CompanyId);
        order.Request(command.RequestedDate.Value, command.Notes.Value, isInterCompany: false);
        await orders.AddAsync(order, cancellationToken).ConfigureAwait(false);
        foreach (var input in command.Lines.Value!)
        {
            var line = new TransferOrderLine(order.Id, input.StockItemId.Value!.Value, input.LotId.Value, InventoryMath.Quantity(input.Quantity.Value!.Value));
            await lines.AddAsync(line, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await builder.BuildAsync([order], cancellationToken).ConfigureAwait(false))[0];
    }
}
