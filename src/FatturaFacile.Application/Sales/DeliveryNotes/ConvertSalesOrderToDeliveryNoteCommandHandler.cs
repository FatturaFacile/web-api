// <copyright file="ConvertSalesOrderToDeliveryNoteCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.DeliveryNotes;

/// <summary>
/// Handles <see cref="ConvertSalesOrderToDeliveryNoteCommand"/>: the order is shipped by <see cref="SalesOrderShipper"/>
/// and the issued note is answered with its lines (Laravel "DeliveryNoteResource" without the contact).
/// </summary>
/// <param name="orders">The order repository.</param>
/// <param name="shipper">The service that ships an order.</param>
/// <param name="assembler">The DTO assembler.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ConvertSalesOrderToDeliveryNoteCommandHandler(
    IRepository<SalesOrder> orders,
    SalesOrderShipper shipper,
    DeliveryNoteAssembler assembler,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ConvertSalesOrderToDeliveryNoteCommand, DeliveryNoteDto>
{
    /// <inheritdoc/>
    public Task<DeliveryNoteDto> Handle(ConvertSalesOrderToDeliveryNoteCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DeliveryNoteDto> HandleCoreAsync(ConvertSalesOrderToDeliveryNoteCommand command, CancellationToken cancellationToken)
    {
        var order = await orders.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(SalesOrder), command.Id);
        var note = await shipper.ShipAsync(order, command.Lines, command.Transport, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await assembler.AssembleAsync(note, withContact: false, cancellationToken).ConfigureAwait(false);
    }
}
