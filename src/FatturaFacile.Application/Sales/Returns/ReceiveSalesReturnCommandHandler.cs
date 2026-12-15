// <copyright file="ReceiveSalesReturnCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Returns;

/// <summary>
/// Handles <see cref="ReceiveSalesReturnCommand"/> (Laravel "SalesReturnService::receive"): an authorised return is received,
/// every line in full unless the request says otherwise; asking again for a received return changes nothing. The goods of
/// resellable lines marked for restock go back into stock through the inventory module, which is not ported yet: the
/// quantities are recorded on the lines and no stock movement is made.
/// </summary>
/// <param name="returns">The return repository.</param>
/// <param name="returnItems">The return line repository.</param>
/// <param name="clock">The clock.</param>
/// <param name="events">The document timeline.</param>
/// <param name="assembler">The DTO assembler.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ReceiveSalesReturnCommandHandler(
    IRepository<SalesReturn> returns,
    IRepository<SalesReturnItem> returnItems,
    IDateTimeProvider clock,
    IDocumentEventRecorder events,
    SalesReturnAssembler assembler,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ReceiveSalesReturnCommand, SalesReturnDto>
{
    /// <inheritdoc/>
    public Task<SalesReturnDto> Handle(ReceiveSalesReturnCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SalesReturnDto> HandleCoreAsync(ReceiveSalesReturnCommand command, CancellationToken cancellationToken)
    {
        var salesReturn = await returns.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(SalesReturn), command.Id);
        if (string.Equals(salesReturn.Status, SalesReturnStatus.Received, StringComparison.Ordinal))
        {
            return await assembler.AssembleAsync(salesReturn, cancellationToken).ConfigureAwait(false);
        }

        var items = await returnItems.ListAsync(i => i.SalesReturnId == salesReturn.Id, cancellationToken).ConfigureAwait(false);
        var byId = (command.Items.Value ?? []).GroupBy(line => line.Id!.Value).ToDictionary(group => group.Key, group => group.First());
        var position = 0;
        foreach (var id in byId.Keys)
        {
            if (items.All(i => i.Id != id))
            {
                throw RequestValidationException.ForField("items." + position.ToString(CultureInfo.InvariantCulture) + ".id", "This line does not belong to the return.");
            }

            position++;
        }

        foreach (var item in items)
        {
            var requested = byId.GetValueOrDefault(item.Id)?.QuantityReceived ?? item.Quantity;
            if (requested < 0 || requested > item.Quantity)
            {
                throw RequestValidationException.ForField("items", $"The received quantity of '{item.Description}' exceeds the returned quantity.");
            }
        }

        salesReturn.ChangeStatus(SalesReturnStatus.Received);
        foreach (var item in items)
        {
            var line = byId.GetValueOrDefault(item.Id);
            item.Receive(line?.QuantityReceived ?? item.Quantity);
            if (line is not null)
            {
                item.SetHandling(line.Condition, line.Restock);
            }

            returnItems.Update(item);
        }

        salesReturn.Receive(clock.UtcNow, command.WarehouseId.Value);
        returns.Update(salesReturn);
        await events.RecordAsync(DocumentTypes.SalesReturn, salesReturn.Id, "received", payload: null, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await assembler.AssembleAsync(salesReturn, cancellationToken).ConfigureAwait(false);
    }
}
