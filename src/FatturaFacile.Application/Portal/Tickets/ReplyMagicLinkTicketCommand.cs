// <copyright file="ReplyMagicLinkTicketCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Portal.Tickets;

/// <summary>
/// Posts a customer reply to a support ticket via a magic-link token.
/// </summary>
/// <param name="Token">The magic-link token.</param>
/// <param name="TicketId">The target ticket identifier.</param>
/// <param name="Message">The reply message body.</param>
/// <param name="AuthorName">Optional author display name override.</param>
/// <param name="Attachments">Optional uploaded attachments.</param>
/// <param name="IpAddress">The client IP address.</param>
/// <param name="UserAgent">The client user agent.</param>
public sealed record ReplyMagicLinkTicketCommand(
    string Token,
    Guid TicketId,
    string Message,
    string? AuthorName = null,
    IReadOnlyList<PortalTicketAttachmentInput>? Attachments = null,
    string? IpAddress = null,
    string? UserAgent = null) : IRequest<PortalTicketReplyDto>;
