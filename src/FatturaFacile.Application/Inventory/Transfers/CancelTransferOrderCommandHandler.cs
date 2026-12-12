// <copyright file="CancelTransferOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Transfers;

/// <summary>
/// Handles <see cref="CancelTransferOrderCommand"/> (the legacy "TransferOrderService::cancel").
/// </summary>
/// <param name="loader">The loader of the order.</param>
/// <param name="builder">The builder of the order resources.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CancelTransferOrderCommandHandler(TransferOrderLoader loader, TransferOrderDtoBuilder builder, IUnitOfWork unitOfWork)
    : IRequestHandler<CancelTransferOrderCommand, TransferOrderDto>
{
    /// <inheritdoc/>
    public Task<TransferOrderDto> Handle(CancelTransferOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TransferOrderDto> HandleCoreAsync(CancelTransferOrderCommand command, CancellationToken cancellationToken)
    {
        var order = await loader.LoadAsync(command.Id, [TransferOrder.Draft, TransferOrder.Approved], cancellationToken).ConfigureAwait(false);
        order.Cancel();
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await builder.BuildAsync([order], cancellationToken).ConfigureAwait(false))[0];
    }
}
