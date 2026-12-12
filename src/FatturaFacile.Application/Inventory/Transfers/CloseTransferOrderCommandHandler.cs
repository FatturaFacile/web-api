// <copyright file="CloseTransferOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Transfers;

/// <summary>
/// Handles <see cref="CloseTransferOrderCommand"/> (the legacy "TransferOrderService::close").
/// </summary>
/// <param name="loader">The loader of the order.</param>
/// <param name="builder">The builder of the order resources.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class CloseTransferOrderCommandHandler(TransferOrderLoader loader, TransferOrderDtoBuilder builder, IUnitOfWork unitOfWork, IDateTimeProvider clock)
    : IRequestHandler<CloseTransferOrderCommand, TransferOrderDto>
{
    /// <inheritdoc/>
    public Task<TransferOrderDto> Handle(CloseTransferOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TransferOrderDto> HandleCoreAsync(CloseTransferOrderCommand command, CancellationToken cancellationToken)
    {
        var order = await loader.LoadAsync(command.Id, [TransferOrder.Received], cancellationToken).ConfigureAwait(false);
        order.Close(clock.UtcNow);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await builder.BuildAsync([order], cancellationToken).ConfigureAwait(false))[0];
    }
}
