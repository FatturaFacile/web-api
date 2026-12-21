// <copyright file="CreatePortalSessionTicketCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Portal.Tickets;

/// <summary>
/// Creates a customer support ticket from an authenticated portal session.
/// </summary>
/// <param name="BearerToken">The portal session bearer token.</param>
/// <param name="Kind">The support request kind.</param>
/// <param name="Subject">The ticket subject.</param>
/// <param name="Description">The ticket description.</param>
/// <param name="InvoiceId">Optional linked invoice identifier.</param>
/// <param name="OrderId">Optional linked sales order identifier.</param>
/// <param name="DdtId">Optional linked delivery note identifier.</param>
/// <param name="Attachments">Optional uploaded attachments.</param>
/// <param name="IpAddress">The client IP address.</param>
/// <param name="UserAgent">The client user agent.</param>
public sealed record CreatePortalSessionTicketCommand(
    string? BearerToken,
    string Kind,
    string Subject,
    string Description,
    Guid? InvoiceId = null,
    Guid? OrderId = null,
    Guid? DdtId = null,
    IReadOnlyList<PortalTicketAttachmentInput>? Attachments = null,
    string? IpAddress = null,
    string? UserAgent = null) : IRequest<PortalTicketDto>;
