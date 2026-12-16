// <copyright file="RemoveParticipantCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FxHedging.CashPools;
using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Domain.FxHedging;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FxHedging.Pooling;

/// <summary>Handles <see cref="RemoveParticipantCommand"/> (Laravel "CashPoolService::removeParticipant"): a participant with movements or sweeps is deactivated, not removed.</summary>
/// <param name="reader">The pool reader.</param>
/// <param name="participants">The participants.</param>
/// <param name="ledger">The intercompany ledger.</param>
/// <param name="sweeps">The daily sweeps.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RemoveParticipantCommandHandler(
    CashPoolReader reader,
    IRepository<FxCashPoolParticipant> participants,
    IRepository<FxCashPoolScalarEntry> ledger,
    IRepository<FxCashPoolSweep> sweeps,
    IUnitOfWork unitOfWork) : IRequestHandler<RemoveParticipantCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(RemoveParticipantCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(RemoveParticipantCommand request, CancellationToken cancellationToken)
    {
        var pool = await reader.FindAsync(request.PoolId, cancellationToken).ConfigureAwait(false);
        var participant = await reader.FindParticipantAsync(pool.Id, request.ParticipantId, cancellationToken).ConfigureAwait(false);
        var id = participant.Id;
        if (await ledger.AnyAsync(e => e.ParticipantId == id, cancellationToken).ConfigureAwait(false)
            || await sweeps.AnyAsync(s => s.ParticipantId == id, cancellationToken).ConfigureAwait(false))
        {
            throw FxHedgingErrors.ParticipantHasHistory();
        }

        participants.Remove(participant);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
