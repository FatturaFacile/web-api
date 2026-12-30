// <copyright file="RecordRetailCashMovementCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.PointOfSale;
using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Records the movement through the till.</summary>
/// <param name="mediator">The mediator.</param>
public sealed class RecordRetailCashMovementCommandHandler(ISender mediator) : IRequestHandler<RecordRetailCashMovementCommand, RetailCashMovementResult>
{
    /// <inheritdoc/>
    public Task<RetailCashMovementResult> Handle(RecordRetailCashMovementCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RetailCashMovementResult> HandleCoreAsync(RecordRetailCashMovementCommand request, CancellationToken cancellationToken)
    {
        var command = new RecordPosCashMovementCommand(
            request.ClientOfflineUuid ?? Guid.CreateVersion7(),
            RetailCashMovementTypes.ToTill(request.Type!),
            request.Amount,
            request.Reason,
            Reference: null,
            OccurredAt: null)
        {
            SessionId = request.SessionId,
        };
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var movement = result.Movement;
        return new RetailCashMovementResult(
            new RetailCashMovementDto(movement.Id, movement.PosSessionId, RetailCashMovementTypes.FromTill(movement.Type), movement.Amount, movement.Reason, movement.UserId, movement.OccurredAt),
            result.Created);
    }
}
