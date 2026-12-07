// <copyright file="DeleteConsolidationRunCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Handles <see cref="DeleteConsolidationRunCommand"/>: a locked run is refused with 409, any other goes with its rows.
/// </summary>
/// <param name="store">The run store.</param>
/// <param name="eraser">The run eraser.</param>
public sealed class DeleteConsolidationRunCommandHandler(ConsolidationRunStore store, ConsolidationRunEraser eraser)
    : IRequestHandler<DeleteConsolidationRunCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteConsolidationRunCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteConsolidationRunCommand command, CancellationToken cancellationToken)
    {
        var run = await store.GetAsync(command.RunId, cancellationToken).ConfigureAwait(false);
        if (run.IsLocked)
        {
            throw ConsolidationErrors.LockedRun();
        }

        await eraser.RemoveAsync(run, cancellationToken).ConfigureAwait(false);
        return true;
    }
}
