// <copyright file="ReceiveCustomerReturnCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;
using MediatR;

namespace FatturaFacile.Application.Returns.CustomerReturns;

/// <summary>
/// Handles <see cref="ReceiveCustomerReturnCommand"/> (Laravel "CustomerReturnService::receive"): a requested or approved return
/// receives its goods; a line left out of the body is received in full.
/// </summary>
/// <param name="reader">The customer return reader.</param>
/// <param name="customerReturns">The customer returns.</param>
/// <param name="returnLines">The lines of the customer returns.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="clock">The clock.</param>
/// <param name="events">The document events.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ReceiveCustomerReturnCommandHandler(
    CustomerReturnReader reader,
    IRepository<CustomerReturn> customerReturns,
    IRepository<CustomerReturnLine> returnLines,
    IRepository<Warehouse> warehouses,
    IDateTimeProvider clock,
    IDocumentEventRecorder events,
    IUnitOfWork unitOfWork) : IRequestHandler<ReceiveCustomerReturnCommand, CustomerReturnDto>
{
    /// <inheritdoc/>
    public Task<CustomerReturnDto> Handle(ReceiveCustomerReturnCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static Dictionary<Guid, decimal> ReadQuantities(IReadOnlyList<ReceiveLineInput> inputs, IReadOnlyList<CustomerReturnLine> lines)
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

    private async Task<CustomerReturnDto> HandleCoreAsync(ReceiveCustomerReturnCommand command, CancellationToken cancellationToken)
    {
        var customerReturn = await reader.RequireAsync(command.Id, cancellationToken).ConfigureAwait(false);
        if (customerReturn.Status is not (CustomerReturnStatuses.Requested or CustomerReturnStatuses.Approved))
        {
            throw ReturnsErrors.Transition(customerReturn.Status, CustomerReturnStatuses.Received);
        }

        var warehouseId = await ResolveWarehouseAsync(command.WarehouseId.Value ?? customerReturn.WarehouseId, cancellationToken).ConfigureAwait(false);
        var lines = await returnLines.ListAsync(l => l.CustomerReturnId == customerReturn.Id, cancellationToken).ConfigureAwait(false);
        var received = ReadQuantities(command.Lines.Value ?? [], lines);
        foreach (var line in lines)
        {
            var quantity = received.TryGetValue(line.Id, out var asked) ? ReturnEligibilityCalculator.Fourth(asked) : line.Quantity;
            if (quantity < 0 || quantity > line.Quantity)
            {
                throw ReturnsErrors.ReceivedTooMuch(line.Description);
            }

            line.RecordReceipt(quantity);
            returnLines.Update(line);
        }

        customerReturn.Receive(clock.UtcNow, warehouseId);
        customerReturns.Update(customerReturn);
        await events.RecordAsync(CreateCustomerReturnCommandHandler.EventType, customerReturn.Id, "customer_return_received", payload: null, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.ShowAsync(customerReturn, cancellationToken).ConfigureAwait(false);
    }

    private async Task<Guid> ResolveWarehouseAsync(Guid? requested, CancellationToken cancellationToken)
    {
        if (requested is { } id)
        {
            return await warehouses.AnyAsync(w => w.Id == id, cancellationToken).ConfigureAwait(false) ? id : throw ReturnsErrors.NoWarehouse();
        }

        var primary = (await warehouses.ListAsync(w => w.IsPrimary, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        return primary?.Id ?? throw ReturnsErrors.NoWarehouse();
    }
}
