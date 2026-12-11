// <copyright file="ShipSupplierReturnCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Application.Returns.Rmas;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;
using MediatR;

namespace FatturaFacile.Application.Returns.SupplierReturns;

/// <summary>
/// Handles <see cref="ShipSupplierReturnCommand"/> (Laravel "SupplierReturnService::ship"): a draft with lines ships from the
/// warehouse named, the one of the return or the primary one; every line takes its goods out through the stock ledger (a product
/// that does not track the inventory, or has no stock item, moves nothing).
/// </summary>
/// <param name="reader">The return reader.</param>
/// <param name="returns">The supplier returns.</param>
/// <param name="returnLines">The lines of the supplier returns.</param>
/// <param name="booker">The stock bookings of the returns.</param>
/// <param name="clock">The clock.</param>
/// <param name="events">The document events.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ShipSupplierReturnCommandHandler(
    SupplierReturnReader reader,
    IRepository<SupplierReturn> returns,
    IRepository<SupplierReturnLine> returnLines,
    RmaStockBooker booker,
    IDateTimeProvider clock,
    IDocumentEventRecorder events,
    IUnitOfWork unitOfWork) : IRequestHandler<ShipSupplierReturnCommand, SupplierReturnDto>
{
    /// <summary>The type of document the stock movements of a shipment are booked for.</summary>
    public const string OriginType = "returns_supplier_return";

    /// <inheritdoc/>
    public Task<SupplierReturnDto> Handle(ShipSupplierReturnCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SupplierReturnDto> HandleCoreAsync(ShipSupplierReturnCommand command, CancellationToken cancellationToken)
    {
        var supplierReturn = await reader.RequireAsync(command.Id, cancellationToken).ConfigureAwait(false);
        if (!SupplierReturnStatuses.CanMove(supplierReturn.Status, SupplierReturnStatuses.Shipped))
        {
            throw ReturnsErrors.Transition(supplierReturn.Status, SupplierReturnStatuses.Shipped);
        }

        var lines = await returnLines.ListAsync(l => l.SupplierReturnId == supplierReturn.Id, cancellationToken).ConfigureAwait(false);
        if (lines.Count == 0)
        {
            throw ReturnsErrors.SupplierReturnEmpty();
        }

        var warehouseId = await booker.WarehouseAsync(command.WarehouseId.Value ?? supplierReturn.WarehouseId, cancellationToken).ConfigureAwait(false);
        foreach (var line in lines.OrderBy(l => l.CreatedAt).ThenBy(l => l.Id))
        {
            var movementId = await booker.IssueForAsync(line.ProductId, line.Quantity, warehouseId, OriginType, supplierReturn.Id, "Return to supplier " + supplierReturn.ReturnNumber, cancellationToken).ConfigureAwait(false);
            line.RecordShipment(movementId);
            returnLines.Update(line);
        }

        supplierReturn.SetTransport(command.Carrier.Value ?? supplierReturn.Carrier, command.TrackingNumber.Value ?? supplierReturn.TrackingNumber);
        supplierReturn.Ship(clock.UtcNow, warehouseId);
        returns.Update(supplierReturn);
        await events.RecordAsync(SupplierReturnWriter.EventType, supplierReturn.Id, "supplier_return_shipped", new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = supplierReturn.Status }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.ShowAsync(supplierReturn, cancellationToken).ConfigureAwait(false);
    }
}
