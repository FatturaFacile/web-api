// <copyright file="PortalTicketMessageDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Portal;

/// <summary>
/// Customer-facing message inside a portal support ticket.
/// </summary>
/// <param name="Id">The message identifier.</param>
/// <param name="AuthorType">The author type ("customer" or "staff").</param>
/// <param name="AuthorName">The author display name, if any.</param>
/// <param name="Message">The message body.</param>
/// <param name="CreatedAt">The creation timestamp.</param>
public sealed record PortalTicketMessageDto(
    Guid Id,
    string AuthorType,
    string? AuthorName,
    string Message,
    DateTime? CreatedAt);
