// <copyright file="ApproveTransferOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Transfers;

/// <summary>
/// Handles <see cref="ApproveTransferOrderCommand"/> (the legacy "TransferOrderService::approve").
/// </summary>
/// <param name="loader">The loader of the order.</param>
/// <param name="builder">The builder of the order resources.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
public sealed class ApproveTransferOrderCommandHandler(TransferOrderLoader loader, TransferOrderDtoBuilder builder, IUnitOfWork unitOfWork, ICurrentUserService currentUser, IDateTimeProvider clock)
    : IRequestHandler<ApproveTransferOrderCommand, TransferOrderDto>
{
    /// <inheritdoc/>
    public Task<TransferOrderDto> Handle(ApproveTransferOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TransferOrderDto> HandleCoreAsync(ApproveTransferOrderCommand command, CancellationToken cancellationToken)
    {
        var order = await loader.LoadAsync(command.Id, [TransferOrder.Draft], cancellationToken).ConfigureAwait(false);
        order.Approve(currentUser.UserId, clock.UtcNow);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await builder.BuildAsync([order], cancellationToken).ConfigureAwait(false))[0];
    }
}
