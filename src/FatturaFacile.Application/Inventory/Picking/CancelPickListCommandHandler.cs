// <copyright file="CancelPickListCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Picking;

/// <summary>
/// Handles <see cref="CancelPickListCommand"/> (the legacy "PickConfirmationService::cancel"): gives back everything still pending on
/// the list. A list that is completed, cancelled or shipped cannot be cancelled.
/// </summary>
/// <param name="lists">The pick lists.</param>
/// <param name="lines">The pick lines.</param>
/// <param name="hold">The stock hold of a line.</param>
/// <param name="dtos">The DTO builder.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CancelPickListCommandHandler(IRepository<StockPickList> lists, IRepository<StockPickLine> lines, PickStockHold hold, StockPickListDtoBuilder dtos, IUnitOfWork unitOfWork)
    : IRequestHandler<CancelPickListCommand, StockPickListDto>
{
    private static readonly string[] ClosedStatuses = [StockPickList.Completed, StockPickList.Cancelled, StockPickList.Shipped];

    /// <inheritdoc/>
    public Task<StockPickListDto> Handle(CancelPickListCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<StockPickListDto> HandleCoreAsync(CancelPickListCommand command, CancellationToken cancellationToken)
    {
        var list = await lists.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(StockPickList), command.Id);
        if (ClosedStatuses.Contains(list.Status, StringComparer.Ordinal))
        {
            throw InventoryErrors.PickListNotCancellable(list.Status);
        }

        var listId = list.Id;
        var pending = await lines.ListAsync(l => l.StockPickListId == listId && l.Status == StockPickLine.Pending, cancellationToken).ConfigureAwait(false);
        foreach (var line in pending.OrderBy(l => l.SequenceNumber))
        {
            if (line.StockReservationId is null)
            {
                _ = await hold.FreeAsync(line, cancellationToken).ConfigureAwait(false);
            }

            line.Cancel();
            lines.Update(line);
        }

        list.Cancel();
        lists.Update(list);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await dtos.BuildAsync([list], cancellationToken).ConfigureAwait(false))[0];
    }
}
