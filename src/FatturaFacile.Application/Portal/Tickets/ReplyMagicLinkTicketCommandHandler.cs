// <copyright file="ReplyMagicLinkTicketCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Portal;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Portal.Tickets;

/// <summary>
/// Handles <see cref="ReplyMagicLinkTicketCommand"/>.
/// </summary>
/// <param name="tokenService">The portal token service.</param>
/// <param name="contacts">The contact repository.</param>
/// <param name="tickets">The ticket repository.</param>
/// <param name="messages">The ticket message repository.</param>
/// <param name="attachments">The attachment repository.</param>
/// <param name="attachmentStore">The attachment store.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ReplyMagicLinkTicketCommandHandler(
    PortalTokenService tokenService,
    IRepository<Contact> contacts,
    IRepository<PortalTicket> tickets,
    IRepository<PortalTicketMessage> messages,
    IRepository<PortalAttachment> attachments,
    IPortalAttachmentStore attachmentStore,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ReplyMagicLinkTicketCommand, PortalTicketReplyDto>
{
    /// <inheritdoc/>
    public Task<PortalTicketReplyDto> Handle(ReplyMagicLinkTicketCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PortalTicketReplyDto> HandleCoreAsync(ReplyMagicLinkTicketCommand request, CancellationToken cancellationToken)
    {
        var accessToken = await tokenService.ResolveTokenAsync(request.Token, requiredType: null, cancellationToken).ConfigureAwait(false);
        var scopedId = PortalScopeGuard.GetScopedRecordId(accessToken, "App\\Models\\Ticket", nameof(PortalTicket), "ticket");

        var ticket = await tickets.GetByIdAsync(request.TicketId, cancellationToken).ConfigureAwait(false);
        if (ticket is null || ticket.ContactId != accessToken.ContactId || (scopedId is { } id && ticket.Id != id))
        {
            throw PortalErrors.ResourceNotFound("Ticket not found.");
        }

        var authorName = request.AuthorName?.Trim();
        if (string.IsNullOrWhiteSpace(authorName))
        {
            var contact = await contacts.GetByIdAsync(accessToken.ContactId, cancellationToken).ConfigureAwait(false);
            authorName = contact is not null ? PortalCustomerFormatter.DisplayName(contact) : "Customer";
        }

        var reply = new PortalTicketMessage(
            ticket.Id,
            "customer",
            authorName,
            request.Message.Trim());
        reply.AssignTenant(ticket.TenantId);
        await messages.AddAsync(reply, cancellationToken).ConfigureAwait(false);

        await PortalTicketMapper.SaveAttachmentsAsync(ticket, request.Attachments, attachmentStore, attachments, cancellationToken).ConfigureAwait(false);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        _ = await tokenService.LogActivityAsync(
            accessToken,
            "ticket_replied",
            subjectType: "ticket",
            subjectId: ticket.Id,
            client: new PortalClientInfo(request.IpAddress, request.UserAgent),
            cancellationToken: cancellationToken).ConfigureAwait(false);

        return new PortalTicketReplyDto(reply.Id, reply.AuthorName, reply.Message, reply.CreatedAt);
    }
}
