// <copyright file="DownloadMeetingAttachmentQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Handles <see cref="DownloadMeetingAttachmentQuery"/>.</summary>
/// <param name="gate">The gate.</param>
/// <param name="attachments">The attachments.</param>
/// <param name="files">The private file store.</param>
public sealed class DownloadMeetingAttachmentQueryHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationMeetingAttachment> attachments,
    IAssociationFileStore files)
    : IRequestHandler<DownloadMeetingAttachmentQuery, AssociationFileDto>
{
    /// <inheritdoc/>
    public Task<AssociationFileDto> Handle(DownloadMeetingAttachmentQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AssociationFileDto> HandleCoreAsync(DownloadMeetingAttachmentQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireReadAsync(cancellationToken).ConfigureAwait(false);
        var attachment = await attachments.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Attachment not found.");
        var content = await files.ReadAsync(attachment.Path, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Attachment not found.");
        return new AssociationFileDto(content, attachment.MimeType ?? "application/octet-stream", attachment.OriginalName);
    }
}
