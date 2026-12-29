// <copyright file="SendMeetingNoticeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Communication;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Handles <see cref="SendMeetingNoticeCommand"/>.</summary>
/// <remarks>Every recipient gets one delivery row; a minor is reached through the guardian. The first send convenes the meeting.</remarks>
/// <param name="gate">The capabilities.</param>
/// <param name="meetings">The meetings.</param>
/// <param name="tenants">The companies.</param>
/// <param name="tenantProvider">The active company.</param>
/// <param name="roster">The participants.</param>
/// <param name="texts">The localized texts.</param>
/// <param name="letters">The notice.</param>
/// <param name="sender">The delivery.</param>
/// <param name="timeProvider">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class SendMeetingNoticeCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationMeeting> meetings,
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider,
    MeetingRoster roster,
    MeetingTexts texts,
    MeetingLetters letters,
    MeetingDocumentSender sender,
    TimeProvider timeProvider,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SendMeetingNoticeCommand, IReadOnlyList<MeetingDeliveryDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<MeetingDeliveryDto>> Handle(SendMeetingNoticeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<MeetingDeliveryDto>> HandleCoreAsync(SendMeetingNoticeCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireManageAsync(cancellationToken).ConfigureAwait(false);
        var meeting = await MeetingRules.RequireAsync(meetings, request.MeetingId, cancellationToken).ConfigureAwait(false);
        MeetingRules.EnsureEditable(meeting);
        var participants = await roster.ReadAsync(meeting.Id, cancellationToken).ConfigureAwait(false);
        if (participants.Count == 0)
        {
            throw AssociationErrors.RuleViolation("association_governance.no_participants", "The meeting has no participants.");
        }

        await sender.EnsureChannelAsync(request.Channel!, cancellationToken).ConfigureAwait(false);
        var people = await sender.SelectAsync(meeting.Id, participants, request.Mode!, request.MemberIds, cancellationToken).ConfigureAwait(false);
        var bodyName = await texts.BodyAsync(meeting, cancellationToken).ConfigureAwait(false);
        var subject = await texts.TextAsync("notice_subject", $"{bodyName}: {meeting.Title}", cancellationToken, ("body", bodyName), ("title", meeting.Title)).ConfigureAwait(false);
        var lines = await letters.BodyAsync(meeting, cancellationToken).ConfigureAwait(false);
        var tenant = tenantProvider.TenantId is { } tenantId ? await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false) : null;

        // The meeting is convened before the first message leaves, so that a broken run cannot leave it a draft.
        if (people.Count > 0 && string.Equals(meeting.Status, MeetingRules.Draft, StringComparison.Ordinal))
        {
            meeting.Status = MeetingRules.Convened;
            meeting.ConvenedAt = timeProvider.GetUtcNow().UtcDateTime;
            meetings.Update(meeting);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        var message = new MeetingDocumentMessage(
            AssociationDelivery.MeetingNoticeSubject,
            meeting.Id,
            "assoc_meeting_notice",
            subject,
            string.Join('\n', lines),
            name => new TransportAttachment("notice.pdf", "application/pdf", MeetingLetters.Render(tenant?.Name ?? string.Empty, [name], lines)));
        return await sender.SendAsync(message, people, request.Channel!, cancellationToken).ConfigureAwait(false);
    }
}
