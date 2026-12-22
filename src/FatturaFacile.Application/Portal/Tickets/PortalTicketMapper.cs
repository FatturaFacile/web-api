// <copyright file="PortalTicketMapper.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Domain.Portal;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Portal.Tickets;

/// <summary>
/// Shared projection and attachment helpers for customer portal support tickets.
/// </summary>
internal static class PortalTicketMapper
{
    private static readonly string[] TicketAttachableTypes =
    [
        "App\\Models\\Ticket",
        nameof(PortalTicket),
        "Ticket",
        "ticket",
        "esm_ticket",
    ];

    /// <summary>
    /// Maps a collection of <see cref="PortalTicket"/> entities to <see cref="PortalTicketDto"/> with public messages and attachments.
    /// </summary>
    /// <param name="tickets">The tickets to map.</param>
    /// <param name="messages">The ticket message repository.</param>
    /// <param name="attachments">The portal attachment repository.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The mapped ticket DTOs.</returns>
    public static async Task<IReadOnlyList<PortalTicketDto>> MapAsync(
        IReadOnlyList<PortalTicket> tickets,
        IRepository<PortalTicketMessage> messages,
        IRepository<PortalAttachment> attachments,
        CancellationToken cancellationToken)
    {
        if (tickets.Count == 0)
        {
            return [];
        }

        var ticketIds = tickets.Select(t => t.Id).ToList();
        var publicMessages = await messages.ListAsync(
            m => ticketIds.Contains(m.TicketId) && !m.IsInternal,
            cancellationToken).ConfigureAwait(false);
        var messagesByTicket = publicMessages
            .GroupBy(m => m.TicketId)
            .ToDictionary(g => g.Key, g => g.OrderBy(m => m.CreatedAt).ThenBy(m => m.Id).ToList());

        var ticketAttachments = await attachments.ListAsync(
            a => ticketIds.Contains(a.AttachableId) && TicketAttachableTypes.Contains(a.AttachableType),
            cancellationToken).ConfigureAwait(false);
        var attachmentsByTicket = ticketAttachments
            .GroupBy(a => a.AttachableId)
            .ToDictionary(g => g.Key, g => g.OrderBy(a => a.CreatedAt).ThenBy(a => a.Id).ToList());

        return
        [
            .. tickets.Select(ticket => new PortalTicketDto(
                ticket.Id,
                ticket.TicketNumber,
                ticket.Subject,
                ticket.Description,
                ticket.Priority,
                ticket.Status,
                ticket.CreatedAt,
                [
                    .. messagesByTicket.GetValueOrDefault(ticket.Id, [])
                        .Select(m => new PortalTicketMessageDto(
                            m.Id,
                            m.AuthorType,
                            m.AuthorName,
                            m.Message,
                            m.CreatedAt)),
                ],
                [
                    .. attachmentsByTicket.GetValueOrDefault(ticket.Id, [])
                        .Select(a => new PortalAttachmentSummaryDto(
                            a.Id,
                            a.OriginalName,
                            a.MimeType,
                            a.SizeBytes)),
                ])),
        ];
    }

    /// <summary>
    /// Persists uploaded ticket attachments to the attachment store and repository.
    /// </summary>
    /// <param name="ticket">The parent ticket.</param>
    /// <param name="uploads">The uploaded files.</param>
    /// <param name="store">The attachment store.</param>
    /// <param name="attachments">The attachment repository.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public static async Task SaveAttachmentsAsync(
        PortalTicket ticket,
        IReadOnlyList<PortalTicketAttachmentInput>? uploads,
        IPortalAttachmentStore store,
        IRepository<PortalAttachment> attachments,
        CancellationToken cancellationToken)
    {
        if (uploads is null || uploads.Count == 0)
        {
            return;
        }

        foreach (var upload in uploads)
        {
            var safeName = PortalPrintTemplateSupport.SanitizeFileName(Path.GetFileName(upload.FileName));
            var storagePath = Path.Combine("tickets", ticket.Id.ToString("N"), $"{Guid.NewGuid():N}-{safeName}")
                .Replace('\\', '/');
            await store.SaveAsync(storagePath, upload.Content, cancellationToken).ConfigureAwait(false);

            var contentType = string.IsNullOrWhiteSpace(upload.ContentType)
                ? "application/octet-stream"
                : upload.ContentType;
            var entity = new PortalAttachment(
                nameof(PortalTicket),
                ticket.Id,
                upload.FileName,
                storagePath,
                contentType,
                upload.Content.Length);
            entity.AssignTenant(ticket.TenantId);
            await attachments.AddAsync(entity, cancellationToken).ConfigureAwait(false);
        }
    }

    /// <summary>
    /// Checks whether a file name has an allowed extension.
    /// </summary>
    /// <param name="fileName">The file name.</param>
    /// <param name="allowedExtensions">Allowed extensions including leading dot.</param>
    /// <returns><see langword="true"/> when allowed.</returns>
    public static bool HasAllowedExtension(string? fileName, params string[] allowedExtensions)
    {
        if (string.IsNullOrWhiteSpace(fileName))
        {
            return false;
        }

        var ext = Path.GetExtension(fileName);
        foreach (var candidate in allowedExtensions)
        {
            if (string.Equals(ext, candidate, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }
}
