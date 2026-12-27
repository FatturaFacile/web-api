// <copyright file="ListProviderCalendarsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CollaborationWorkspace;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Handles <see cref="ListProviderCalendarsQuery"/>.</summary>
/// <param name="caller">The member and company of the request.</param>
/// <param name="tokens">The calendar access.</param>
/// <param name="gateway">The calendars.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ListProviderCalendarsQueryHandler(WorkspaceCaller caller, CalendarTokens tokens, ICalendarGateway gateway, IUnitOfWork unitOfWork)
    : IRequestHandler<ListProviderCalendarsQuery, IReadOnlyList<ExternalCalendarDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ExternalCalendarDto>> Handle(ListProviderCalendarsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Provider, cancellationToken);
    }

    private async Task<IReadOnlyList<ExternalCalendarDto>> HandleCoreAsync(string provider, CancellationToken cancellationToken)
    {
        if (provider is not (CalendarProviders.MicrosoftOutlook or CalendarProviders.GoogleCalendar))
        {
            throw CollaborationWorkspaceErrors.UnknownPlatform();
        }

        var token = await tokens.AccessAsync(caller.GetUserId(), provider, cancellationToken).ConfigureAwait(false);

        // A renewed token is kept even when the listing fails afterwards.
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await gateway.CalendarsAsync(provider, token, cancellationToken).ConfigureAwait(false);
    }
}
