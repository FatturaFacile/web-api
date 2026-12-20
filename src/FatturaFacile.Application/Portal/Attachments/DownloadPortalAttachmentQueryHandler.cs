// <copyright file="DownloadPortalAttachmentQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Domain.Portal;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Portal.Attachments;

/// <summary>
/// Handles <see cref="DownloadPortalAttachmentQuery"/>.
/// </summary>
/// <param name="tokenService">The portal token service.</param>
/// <param name="attachments">The attachment repository.</param>
/// <param name="quotes">The quote repository.</param>
/// <param name="invoices">The invoice repository.</param>
/// <param name="serviceReports">The service report repository.</param>
/// <param name="tickets">The ticket repository.</param>
/// <param name="appointments">The appointment repository.</param>
/// <param name="store">The attachment file store.</param>
public sealed class DownloadPortalAttachmentQueryHandler(
    PortalTokenService tokenService,
    IRepository<PortalAttachment> attachments,
    IRepository<Quote> quotes,
    IRepository<Invoice> invoices,
    IRepository<PortalServiceReport> serviceReports,
    IRepository<PortalTicket> tickets,
    IRepository<PortalAppointment> appointments,
    IPortalAttachmentStore store)
    : IRequestHandler<DownloadPortalAttachmentQuery, PortalAttachmentFileDto>
{
    /// <inheritdoc/>
    public Task<PortalAttachmentFileDto> Handle(DownloadPortalAttachmentQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string NormalizeAttachableType(string attachableType)
    {
        var lastSegment = attachableType.Split(['\\', '.']).LastOrDefault() ?? attachableType;
        var lowered = lastSegment.ToLowerInvariant().Replace("_", string.Empty, StringComparison.Ordinal);
        return lowered switch
        {
            "portalservicereport" => "servicereport",
            "portalticket" => "ticket",
            "portalappointment" => "appointment",
            _ => lowered,
        };
    }

    private async Task<PortalAttachmentFileDto> HandleCoreAsync(DownloadPortalAttachmentQuery request, CancellationToken cancellationToken)
    {
        var accessToken = await tokenService.ResolveTokenAsync(request.Token, requiredType: null, cancellationToken).ConfigureAwait(false);
        var attachment = await attachments.GetByIdAsync(request.AttachmentId, cancellationToken).ConfigureAwait(false)
            ?? throw PortalErrors.ResourceNotFound("Attachment not found.");

        var (authorized, scopeNames) = await CheckOwnershipAsync(attachment, accessToken.ContactId, cancellationToken).ConfigureAwait(false);
        var coveredByScope = scopeNames.Length > 0 && PortalScopeGuard.Covers(accessToken, attachment.AttachableId, scopeNames);

        if (!authorized || !coveredByScope)
        {
            throw PortalErrors.Forbidden("Unauthorized attachment access.");
        }

        _ = await tokenService.LogActivityAsync(
            accessToken,
            "attachment_downloaded",
            subjectType: "attachment",
            subjectId: attachment.Id,
            client: new PortalClientInfo(request.IpAddress, request.UserAgent),
            cancellationToken: cancellationToken).ConfigureAwait(false);

        var bytes = await store.ReadAsync(attachment.StoragePath, cancellationToken).ConfigureAwait(false)
            ?? throw PortalErrors.ResourceNotFound("File not found on storage.");

        return new PortalAttachmentFileDto(bytes, attachment.MimeType, attachment.OriginalName);
    }

    private async Task<(bool Authorized, string[] ScopeNames)> CheckOwnershipAsync(
        PortalAttachment attachment,
        Guid contactId,
        CancellationToken cancellationToken)
    {
        var kind = NormalizeAttachableType(attachment.AttachableType);
        return kind switch
        {
            "quote" => (
                (await quotes.GetByIdAsync(attachment.AttachableId, cancellationToken).ConfigureAwait(false))?.ContactId == contactId,
                ["App\\Models\\Quote", nameof(Quote), "Quote"]),
            "invoice" => (
                (await invoices.GetByIdAsync(attachment.AttachableId, cancellationToken).ConfigureAwait(false))?.ContactId == contactId,
                ["App\\Models\\Invoice", nameof(Invoice), "Invoice"]),
            "servicereport" => (
                (await serviceReports.GetByIdAsync(attachment.AttachableId, cancellationToken).ConfigureAwait(false))?.ContactId == contactId,
                ["App\\Models\\ServiceReport", nameof(PortalServiceReport), "ServiceReport"]),
            "ticket" => (
                (await tickets.GetByIdAsync(attachment.AttachableId, cancellationToken).ConfigureAwait(false))?.ContactId == contactId,
                ["App\\Models\\Ticket", nameof(PortalTicket), "Ticket"]),
            "appointment" => (
                (await appointments.GetByIdAsync(attachment.AttachableId, cancellationToken).ConfigureAwait(false))?.ContactId == contactId,
                ["App\\Models\\Appointment", nameof(PortalAppointment), "Appointment"]),
            _ => (false, []),
        };
    }
}
