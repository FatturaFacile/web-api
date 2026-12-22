// <copyright file="PortalTicketDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Portal;

/// <summary>
/// Customer portal support ticket representation (Laravel "PortalHelpdeskTicketResource" / "PortalTicketResource").
/// </summary>
/// <param name="Id">The ticket identifier.</param>
/// <param name="TicketNumber">The ticket number, if assigned.</param>
/// <param name="Subject">The ticket subject.</param>
/// <param name="Description">The ticket description, if any.</param>
/// <param name="Priority">The ticket priority.</param>
/// <param name="Status">The ticket status.</param>
/// <param name="CreatedAt">The creation timestamp.</param>
/// <param name="Messages">The public conversation messages.</param>
/// <param name="Attachments">The ticket attachments.</param>
public sealed record PortalTicketDto(
    Guid Id,
    string? TicketNumber,
    string Subject,
    string? Description,
    string Priority,
    string Status,
    DateTime? CreatedAt,
    IReadOnlyList<PortalTicketMessageDto> Messages,
    IReadOnlyList<PortalAttachmentSummaryDto> Attachments);
