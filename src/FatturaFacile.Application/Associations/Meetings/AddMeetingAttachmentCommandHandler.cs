// <copyright file="AddMeetingAttachmentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Handles <see cref="AddMeetingAttachmentCommand"/>.</summary>
/// <param name="gate">The gate.</param>
/// <param name="meetings">The meetings.</param>
/// <param name="attachments">The attachments.</param>
/// <param name="files">The private file store.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AddMeetingAttachmentCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationMeeting> meetings,
    IRepository<AssociationMeetingAttachment> attachments,
    IAssociationFileStore files,
    IUnitOfWork unitOfWork)
    : IRequestHandler<AddMeetingAttachmentCommand, MeetingAttachmentDto>
{
    /// <inheritdoc/>
    public Task<MeetingAttachmentDto> Handle(AddMeetingAttachmentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MeetingAttachmentDto> HandleCoreAsync(AddMeetingAttachmentCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireManageAsync(cancellationToken).ConfigureAwait(false);
        var meeting = await MeetingRules.RequireAsync(meetings, request.MeetingId, cancellationToken).ConfigureAwait(false);
        MeetingRules.EnsureEditable(meeting);
        var content = request.Content!.Value;
        var name = Path.GetFileName(request.FileName ?? string.Empty);
        var extension = Path.GetExtension(name).ToLowerInvariant();
        var attachment = new AssociationMeetingAttachment
        {
            MeetingId = meeting.Id,
            OriginalName = name.Length > 255 ? name[^255..] : name,
            Path = $"tenants/{meeting.TenantId:N}/associations/meetings/{meeting.Id:N}/{Guid.NewGuid():N}{extension}",
            MimeType = request.ContentType,
            Size = content.Length,
        };
        await files.SaveAsync(attachment.Path, content, cancellationToken).ConfigureAwait(false);
        await attachments.AddAsync(attachment, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return MeetingMapping.ToDto(attachment);
    }
}
