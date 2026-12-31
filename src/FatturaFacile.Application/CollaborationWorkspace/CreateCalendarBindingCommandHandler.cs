// <copyright file="CreateCalendarBindingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.CollaborationWorkspace;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Handles <see cref="CreateCalendarBindingCommand"/>.</summary>
/// <param name="bindings">The bindings.</param>
/// <param name="caller">The member and company of the request.</param>
/// <param name="tokens">The calendar access.</param>
/// <param name="gateway">The calendars.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateCalendarBindingCommandHandler(
    IRepository<CalendarSyncBinding> bindings,
    WorkspaceCaller caller,
    CalendarTokens tokens,
    ICalendarGateway gateway,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<CreateCalendarBindingCommand, CalendarBindingDto>
{
    /// <inheritdoc/>
    public Task<CalendarBindingDto> Handle(CreateCalendarBindingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Input, cancellationToken);
    }

    private async Task<CalendarBindingDto> HandleCoreAsync(CreateCalendarBindingInput input, CancellationToken cancellationToken)
    {
        var userId = caller.GetUserId();
        var provider = input.Provider!;
        var calendarId = input.ExternalCalendarId!;
        var token = await tokens.AccessAsync(userId, provider, cancellationToken).ConfigureAwait(false);
        var calendars = await gateway.CalendarsAsync(provider, token, cancellationToken).ConfigureAwait(false);
        var known = calendars.FirstOrDefault(c => string.Equals(c.Id, calendarId, StringComparison.Ordinal))
            ?? throw CollaborationWorkspaceErrors.CalendarNotFound();
        if (await bindings.AnyAsync(b => b.UserId == userId && b.Provider == provider && b.ExternalCalendarId == calendarId, cancellationToken).ConfigureAwait(false))
        {
            throw CollaborationWorkspaceErrors.CalendarAlreadyBound();
        }

        var name = input.ExternalCalendarName ?? known.Name;
        var binding = new CalendarSyncBinding
        {
            UserId = userId,
            Provider = provider,
            ExternalCalendarId = calendarId,
            ExternalCalendarName = name.Length > CalendarSyncBinding.CalendarMaxLength ? name[..CalendarSyncBinding.CalendarMaxLength] : name,
            SyncDirection = input.SyncDirection ?? CalendarSyncDirections.BiDirectional,
            SyncCrmMeetings = input.SyncCrmMeetings ?? true,
            SyncFieldServiceVisits = input.SyncFieldServiceVisits ?? true,
            SyncApprovedLeaves = input.SyncApprovedLeaves ?? false,
            SyncTaxDeadlines = input.SyncTaxDeadlines ?? false,
        };
        binding.AssignTenant(caller.GetTenantId());
        await bindings.AddAsync(binding, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<CalendarBindingDto>(binding);
    }
}
