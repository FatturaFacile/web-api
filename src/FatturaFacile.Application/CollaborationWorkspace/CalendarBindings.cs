// <copyright file="CalendarBindings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CollaborationWorkspace;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>The bindings of the signed-in member; a member only ever sees their own.</summary>
/// <param name="bindings">The bindings.</param>
/// <param name="caller">The member and company of the request.</param>
public sealed class CalendarBindings(IRepository<CalendarSyncBinding> bindings, WorkspaceCaller caller)
{
    /// <summary>Gets an own binding.</summary>
    /// <param name="id">The binding.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The binding of the signed-in member.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The member has no such binding.</exception>
    public async Task<CalendarSyncBinding> RequireOwnAsync(Guid id, CancellationToken cancellationToken)
    {
        var userId = caller.GetUserId();
        var rows = await bindings.ListAsync(b => b.Id == id && b.UserId == userId, cancellationToken).ConfigureAwait(false);
        return rows.Count > 0 ? rows[0] : throw CollaborationWorkspaceErrors.BindingNotFound();
    }
}
