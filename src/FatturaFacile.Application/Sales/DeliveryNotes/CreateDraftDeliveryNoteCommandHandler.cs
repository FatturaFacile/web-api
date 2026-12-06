// <copyright file="CreateDraftDeliveryNoteCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.DeliveryNotes;

/// <summary>
/// Handles <see cref="CreateDraftDeliveryNoteCommand"/>: the lines (an order line requested twice adds up) go to the
/// order shipper, which numbers the note, checks the open quantities and leaves the note as a draft. Stock effects stay
/// deferred until the warehouses are migrated: dispatching the note does not move any stock yet.
/// </summary>
/// <param name="orders">The order repository.</param>
/// <param name="shipper">The order shipper.</param>
/// <param name="assembler">The DTO assembler.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateDraftDeliveryNoteCommandHandler(
    IRepository<SalesOrder> orders,
    SalesOrderShipper shipper,
    DeliveryNoteAssembler assembler,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateDraftDeliveryNoteCommand, DeliveryNoteDto>
{
    /// <inheritdoc/>
    public Task<DeliveryNoteDto> Handle(CreateDraftDeliveryNoteCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DeliveryNoteDto> HandleCoreAsync(CreateDraftDeliveryNoteCommand command, CancellationToken cancellationToken)
    {
        var orderId = command.SalesOrderId!.Value;
        var order = await orders.GetByIdAsync(orderId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(SalesOrder), orderId);
        var lines = new Dictionary<string, decimal>(StringComparer.Ordinal);
        foreach (var item in command.Items!)
        {
            var key = item.SalesOrderItemId!.Value.ToString();
            lines[key] = lines.GetValueOrDefault(key) + item.Quantity!.Value;
        }

        var note = await shipper.CreateDraftAsync(order, lines, command.Transport, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await assembler.AssembleAsync(note, withContact: false, cancellationToken).ConfigureAwait(false);
    }
}
