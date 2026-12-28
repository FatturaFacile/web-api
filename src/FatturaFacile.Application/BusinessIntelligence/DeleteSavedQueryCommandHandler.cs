// <copyright file="DeleteSavedQueryCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BusinessIntelligence;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Deletes a saved query with its shares; only its owner or an administrator may.</summary>
/// <param name="queries">The saved queries.</param>
/// <param name="shares">The shares.</param>
/// <param name="widgets">The widgets.</param>
/// <param name="snapshots">The snapshots.</param>
/// <param name="access">The access rules.</param>
public sealed class DeleteSavedQueryCommandHandler(
    IRepository<BiSavedQuery> queries,
    IRepository<BiShare> shares,
    IRepository<BiDashboardWidget> widgets,
    IRepository<BiSnapshot> snapshots,
    BiAccess access)
    : IRequestHandler<DeleteSavedQueryCommand, Unit>
{
    /// <inheritdoc />
    public Task<Unit> Handle(DeleteSavedQueryCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteSavedQueryCommand request, CancellationToken cancellationToken)
    {
        var query = await queries.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw BiErrors.SavedQueryNotFound();
        await access.RequireControlAsync(query, cancellationToken).ConfigureAwait(false);
        var id = query.Id;
        foreach (var share in await shares.ListAsync(s => s.ResourceType == BiVocabulary.SavedQueryResource && s.ResourceId == id, cancellationToken).ConfigureAwait(false))
        {
            shares.Remove(share);
        }

        // The widgets that draw the query and its snapshots have nothing left to show.
        foreach (var widget in await widgets.ListAsync(w => w.SavedQueryId == id, cancellationToken).ConfigureAwait(false))
        {
            widgets.Remove(widget);
        }

        foreach (var snapshot in await snapshots.ListAsync(s => s.SourceType == BiVocabulary.SavedQueryResource && s.SourceId == id, cancellationToken).ConfigureAwait(false))
        {
            snapshots.Remove(snapshot);
        }

        queries.Remove(query);
        return Unit.Value;
    }
}
