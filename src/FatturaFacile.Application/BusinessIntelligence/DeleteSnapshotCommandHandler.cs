// <copyright file="DeleteSnapshotCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BusinessIntelligence;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Handles <see cref="DeleteSnapshotCommand"/>: who took it, who may change its source, or an administrator.</summary>
/// <param name="snapshots">The snapshots.</param>
/// <param name="resources">The sources.</param>
/// <param name="access">The access rules.</param>
public sealed class DeleteSnapshotCommandHandler(IRepository<BiSnapshot> snapshots, BiResources resources, BiAccess access)
    : IRequestHandler<DeleteSnapshotCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteSnapshotCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteSnapshotCommand request, CancellationToken cancellationToken)
    {
        var snapshot = await snapshots.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw BiErrors.SnapshotNotFound();
        var resource = await resources.GetAsync(snapshot.SourceType, snapshot.SourceId, cancellationToken).ConfigureAwait(false);
        var permissions = await access.PermissionsAsync(snapshot.SourceType, [resource.Id], cancellationToken).ConfigureAwait(false);
        var level = access.Level(resource, permissions);

        // Somebody who no longer sees the source cannot act on it, even on a snapshot of their own.
        var ownSnapshot = level is not null && snapshot.TakenBy == access.UserId;
        var editor = string.Equals(level, BiVocabulary.Owner, StringComparison.Ordinal) || string.Equals(level, BiVocabulary.Edit, StringComparison.Ordinal);
        if (!ownSnapshot && !editor)
        {
            await access.RequireControlAsync(resource, cancellationToken).ConfigureAwait(false);
        }

        snapshots.Remove(snapshot);
        return Unit.Value;
    }
}
