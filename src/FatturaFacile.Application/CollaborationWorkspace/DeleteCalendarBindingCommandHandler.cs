// <copyright file="DeleteCalendarBindingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CollaborationWorkspace;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Handles <see cref="DeleteCalendarBindingCommand"/>.</summary>
/// <param name="own">The own bindings.</param>
/// <param name="bindings">The bindings.</param>
/// <param name="events">The published events.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteCalendarBindingCommandHandler(
    CalendarBindings own,
    IRepository<CalendarSyncBinding> bindings,
    IRepository<CalendarSyncedEvent> events,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteCalendarBindingCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteCalendarBindingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var binding = await own.RequireOwnAsync(id, cancellationToken).ConfigureAwait(false);
        foreach (var mapping in await events.ListAsync(e => e.BindingId == id, cancellationToken).ConfigureAwait(false))
        {
            events.Remove(mapping);
        }

        binding.ProtectedDeltaToken = null;
        bindings.Remove(binding);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
