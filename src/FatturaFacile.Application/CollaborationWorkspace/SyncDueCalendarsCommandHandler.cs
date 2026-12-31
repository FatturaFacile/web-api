// <copyright file="SyncDueCalendarsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CollaborationWorkspace;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Handles <see cref="SyncDueCalendarsCommand"/>.</summary>
/// <param name="bindings">The bindings.</param>
/// <param name="engine">The synchronisation.</param>
public sealed class SyncDueCalendarsCommandHandler(IRepository<CalendarSyncBinding> bindings, CalendarSyncEngine engine)
    : IRequestHandler<SyncDueCalendarsCommand, int>
{
    /// <inheritdoc/>
    public async Task<int> Handle(SyncDueCalendarsCommand request, CancellationToken cancellationToken)
    {
        var rows = await bindings.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        foreach (var binding in rows)
        {
            _ = await engine.SyncAsync(binding, cancellationToken).ConfigureAwait(false);
        }

        return rows.Count;
    }
}
