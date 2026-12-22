// <copyright file="ListPortalSessionTicketsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Portal;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Portal.Tickets;

/// <summary>
/// Handles <see cref="ListPortalSessionTicketsQuery"/>.
/// </summary>
/// <param name="tokenService">The portal token service.</param>
/// <param name="tickets">The ticket repository.</param>
/// <param name="messages">The ticket message repository.</param>
/// <param name="attachments">The attachment repository.</param>
public sealed class ListPortalSessionTicketsQueryHandler(
    PortalTokenService tokenService,
    IRepository<PortalTicket> tickets,
    IRepository<PortalTicketMessage> messages,
    IRepository<PortalAttachment> attachments)
    : IRequestHandler<ListPortalSessionTicketsQuery, IReadOnlyList<PortalTicketDto>>
{
    private const int MaxSessionTickets = 100;

    /// <inheritdoc/>
    public Task<IReadOnlyList<PortalTicketDto>> Handle(ListPortalSessionTicketsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<PortalTicketDto>> HandleCoreAsync(ListPortalSessionTicketsQuery request, CancellationToken cancellationToken)
    {
        var session = await tokenService.ResolveTokenAsync(request.BearerToken, PortalAccessToken.SessionTokenType, cancellationToken).ConfigureAwait(false);
        var customerTickets = (await tickets.ListAsync(t => t.ContactId == session.ContactId, cancellationToken).ConfigureAwait(false))
            .OrderByDescending(t => t.CreatedAt)
            .ThenBy(t => t.Id)
            .Take(MaxSessionTickets)
            .ToList();

        return await PortalTicketMapper.MapAsync(customerTickets, messages, attachments, cancellationToken).ConfigureAwait(false);
    }
}
