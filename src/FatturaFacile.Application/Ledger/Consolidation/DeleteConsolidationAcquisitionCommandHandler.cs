// <copyright file="DeleteConsolidationAcquisitionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Handles <see cref="DeleteConsolidationAcquisitionCommand"/>.
/// </summary>
/// <param name="store">The acquisition store.</param>
/// <param name="eraser">The acquisition eraser.</param>
public sealed class DeleteConsolidationAcquisitionCommandHandler(ConsolidationAcquisitionStore store, ConsolidationAcquisitionEraser eraser)
    : IRequestHandler<DeleteConsolidationAcquisitionCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteConsolidationAcquisitionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteConsolidationAcquisitionCommand command, CancellationToken cancellationToken)
    {
        var acquisition = await store.GetAsync(command.Id, cancellationToken).ConfigureAwait(false);
        await eraser.RemoveAsync(acquisition, cancellationToken).ConfigureAwait(false);
        return true;
    }
}
