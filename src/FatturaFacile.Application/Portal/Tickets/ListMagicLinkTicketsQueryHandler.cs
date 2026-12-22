// <copyright file="ListMagicLinkTicketsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Domain.Portal;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Portal.Tickets;

/// <summary>
/// Handles <see cref="ListMagicLinkTicketsQuery"/>.
/// </summary>
/// <param name="tokenService">The portal token service.</param>
/// <param name="tickets">The ticket repository.</param>
/// <param name="messages">The ticket message repository.</param>
/// <param name="attachments">The attachment repository.</param>
public sealed class ListMagicLinkTicketsQueryHandler(
    PortalTokenService tokenService,
    IRepository<PortalTicket> tickets,
    IRepository<PortalTicketMessage> messages,
    IRepository<PortalAttachment> attachments)
    : IRequestHandler<ListMagicLinkTicketsQuery, GridPagedResult<PortalTicketDto>>
{
    private const int DefaultPerPage = 20;

    /// <inheritdoc/>
    public Task<GridPagedResult<PortalTicketDto>> Handle(ListMagicLinkTicketsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridPagedResult<PortalTicketDto>> HandleCoreAsync(ListMagicLinkTicketsQuery request, CancellationToken cancellationToken)
    {
        var accessToken = await tokenService.ResolveTokenAsync(request.Token, requiredType: null, cancellationToken).ConfigureAwait(false);
        var scopedId = PortalScopeGuard.GetScopedRecordId(accessToken, "App\\Models\\Ticket", nameof(PortalTicket), "ticket");

        var allTickets = (await tickets.ListAsync(
            t => t.ContactId == accessToken.ContactId && (scopedId == null || t.Id == scopedId),
            cancellationToken).ConfigureAwait(false))
            .OrderByDescending(t => t.CreatedAt)
            .ThenBy(t => t.Id)
            .ToList();

        var page = Math.Max(1, request.Page);
        var total = allTickets.Count;
        var paged = allTickets
            .Skip((page - 1) * DefaultPerPage)
            .Take(DefaultPerPage)
            .ToList();

        var mapped = await PortalTicketMapper.MapAsync(paged, messages, attachments, cancellationToken).ConfigureAwait(false);
        return new GridPagedResult<PortalTicketDto>(mapped, total, page, DefaultPerPage);
    }
}
