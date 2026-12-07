// <copyright file="LockConsolidationRunCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Handles <see cref="LockConsolidationRunCommand"/>: the run is stamped with the moment and the signed-in user; a run that is locked
/// already is refused with 409. The run is returned without its adjustments.
/// </summary>
/// <param name="store">The run store.</param>
/// <param name="runs">The run repository.</param>
/// <param name="clock">The clock.</param>
/// <param name="currentUser">The signed-in user.</param>
public sealed class LockConsolidationRunCommandHandler(ConsolidationRunStore store, IRepository<ConsolidationRun> runs, IDateTimeProvider clock, ICurrentUserService currentUser)
    : IRequestHandler<LockConsolidationRunCommand, ConsolidationRunDto>
{
    /// <inheritdoc/>
    public Task<ConsolidationRunDto> Handle(LockConsolidationRunCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ConsolidationRunDto> HandleCoreAsync(LockConsolidationRunCommand command, CancellationToken cancellationToken)
    {
        var run = await store.GetAsync(command.RunId, cancellationToken).ConfigureAwait(false);
        if (run.IsLocked)
        {
            throw ConsolidationErrors.AlreadyLockedRun();
        }

        run.Lock(clock.UtcNow, currentUser.UserId);
        runs.Update(run);
        return await store.PresentAsync(run, withAdjustments: false, cancellationToken).ConfigureAwait(false);
    }
}
