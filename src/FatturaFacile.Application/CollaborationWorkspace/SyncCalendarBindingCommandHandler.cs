// <copyright file="SyncCalendarBindingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using MediatR;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Handles <see cref="SyncCalendarBindingCommand"/>.</summary>
/// <param name="own">The own bindings.</param>
/// <param name="engine">The synchronisation.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SyncCalendarBindingCommandHandler(CalendarBindings own, CalendarSyncEngine engine, IMapper mapper)
    : IRequestHandler<SyncCalendarBindingCommand, CalendarSyncResultDto>
{
    /// <inheritdoc/>
    public Task<CalendarSyncResultDto> Handle(SyncCalendarBindingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<CalendarSyncResultDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var binding = await own.RequireOwnAsync(id, cancellationToken).ConfigureAwait(false);
        var report = await engine.SyncAsync(binding, cancellationToken).ConfigureAwait(false);
        return new CalendarSyncResultDto(mapper.Map<CalendarBindingDto>(binding), report);
    }
}
