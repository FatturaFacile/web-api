// <copyright file="PortalTicketReplyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Portal;

/// <summary>
/// Response DTO returned after posting a customer reply to a portal ticket.
/// </summary>
/// <param name="Id">The message identifier.</param>
/// <param name="AuthorName">The author display name, if any.</param>
/// <param name="Message">The reply body.</param>
/// <param name="CreatedAt">The creation timestamp.</param>
public sealed record PortalTicketReplyDto(
    Guid Id,
    string? AuthorName,
    string Message,
    DateTime? CreatedAt);
