// <copyright file="DeleteIntercompanyRelationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Handles <see cref="DeleteIntercompanyRelationCommand"/>.
/// </summary>
/// <param name="store">The group store.</param>
/// <param name="relations">The relation eraser.</param>
public sealed class DeleteIntercompanyRelationCommandHandler(ConsolidationGroupStore store, ConsolidationRelationEraser relations)
    : IRequestHandler<DeleteIntercompanyRelationCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteIntercompanyRelationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteIntercompanyRelationCommand command, CancellationToken cancellationToken)
    {
        var relation = await store.GetRelationAsync(command.Id, cancellationToken).ConfigureAwait(false);
        await relations.RemoveAsync(relation, cancellationToken).ConfigureAwait(false);
        return true;
    }
}
