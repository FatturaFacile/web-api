// <copyright file="RejectPortalMovementRequestCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Portal;

/// <summary>
/// Handles <see cref="RejectPortalMovementRequestCommand"/> (the legacy "PortalMovementRequestController::reject"): a request that was
/// decided already is a 422.
/// </summary>
/// <param name="requests">The movement requests.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
public sealed class RejectPortalMovementRequestCommandHandler(IRepository<PortalMovementRequest> requests, ICurrentUserService currentUser, IDateTimeProvider clock)
    : IRequestHandler<RejectPortalMovementRequestCommand, PortalMovementRequestDto>
{
    /// <inheritdoc/>
    public Task<PortalMovementRequestDto> Handle(RejectPortalMovementRequestCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PortalMovementRequestDto> HandleCoreAsync(RejectPortalMovementRequestCommand command, CancellationToken cancellationToken)
    {
        var movementRequest = await requests.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(PortalMovementRequest), command.Id);
        if (!movementRequest.IsPending)
        {
            throw InventoryErrors.PortalRequestAlreadyDecided();
        }

        movementRequest.Reject(currentUser.UserId, clock.UtcNow, command.DecisionNote.Value);
        requests.Update(movementRequest);
        return PortalMovementRequestDto.From(movementRequest);
    }
}
