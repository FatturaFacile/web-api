// <copyright file="SyncPosOrdersCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>
/// Handles <see cref="SyncPosOrdersCommand"/>: replays the sales oldest first, each in its own transaction and once per client
/// key, then the drawer movements. A refused item never fails the batch.
/// </summary>
/// <param name="checkout">The checkout.</param>
/// <param name="problems">The problem texts.</param>
/// <param name="sender">The mediator.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SyncPosOrdersCommandHandler(PosCheckout checkout, PosProblemText problems, ISender sender, IUnitOfWork unitOfWork) : IRequestHandler<SyncPosOrdersCommand, PosSyncResultDto>
{
    /// <inheritdoc/>
    public Task<PosSyncResultDto> Handle(SyncPosOrdersCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PosSyncResultDto> HandleCoreAsync(SyncPosOrdersCommand request, CancellationToken cancellationToken)
    {
        var results = new List<PosSyncOrderResultDto>();
        foreach (var input in (request.Orders ?? []).OrderBy(o => o.IssuedAt))
        {
            unitOfWork.DiscardChanges();
            results.Add(await OrderAsync(input, cancellationToken).ConfigureAwait(false));
        }

        var movements = new List<PosSyncMovementResultDto>();
        foreach (var input in request.CashMovements ?? [])
        {
            unitOfWork.DiscardChanges();
            movements.Add(await MovementAsync(input, cancellationToken).ConfigureAwait(false));
        }

        var synced = results.Count(r => !string.Equals(r.Status, PosSyncStatuses.Failed, StringComparison.Ordinal));
        return new PosSyncResultDto(results, movements, results.Count, synced);
    }

    private async Task<PosSyncOrderResultDto> OrderAsync(PosOrderInput input, CancellationToken cancellationToken)
    {
        var key = input.ClientOfflineUuid!.Value;
        try
        {
            var outcome = await checkout.CompleteAsync(input, fromSync: true, cancellationToken).ConfigureAwait(false);
            var conflicts = outcome.Created ? outcome.Order.ConflictDetails : [];
            var status = (outcome.Created, conflicts.Count) switch
            {
                (false, _) => PosSyncStatuses.AlreadySynced,
                (true, 0) => PosSyncStatuses.Synced,
                _ => PosSyncStatuses.Conflict,
            };
            return new PosSyncOrderResultDto(key, status, outcome.Order.Id, outcome.Order.OrderNumber, conflicts);
        }
        catch (DomainException problem)
        {
            var text = await problems.ConflictAsync(problem, cancellationToken).ConfigureAwait(false);
            return new PosSyncOrderResultDto(key, PosSyncStatuses.Failed, Code: text.Code, Message: text.Message);
        }
    }

    private async Task<PosSyncMovementResultDto> MovementAsync(PosSyncMovementInput input, CancellationToken cancellationToken)
    {
        var key = input.ClientOfflineUuid!.Value;
        try
        {
            var command = new RecordPosCashMovementCommand(key, input.Type, input.Amount, input.Reason, input.Reference, input.OccurredAt) { SessionId = input.PosSessionId!.Value };
            var outcome = await sender.Send(command, cancellationToken).ConfigureAwait(false);
            return new PosSyncMovementResultDto(key, outcome.Created ? PosSyncStatuses.Synced : PosSyncStatuses.AlreadySynced, outcome.Movement.Id);
        }
        catch (DomainException problem)
        {
            var text = await problems.ConflictAsync(problem, cancellationToken).ConfigureAwait(false);
            return new PosSyncMovementResultDto(key, PosSyncStatuses.Failed, Code: text.Code, Message: text.Message);
        }
    }
}
