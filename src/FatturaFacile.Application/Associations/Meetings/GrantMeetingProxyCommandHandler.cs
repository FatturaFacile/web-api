// <copyright file="GrantMeetingProxyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Handles <see cref="GrantMeetingProxyCommand"/>.</summary>
/// <remarks>The proxies one person carries are capped by the settings; with no limit configured they are refused.</remarks>
/// <param name="gate">The capabilities.</param>
/// <param name="meetings">The meetings.</param>
/// <param name="participants">The participants.</param>
/// <param name="settings">The settings.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GrantMeetingProxyCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationMeeting> meetings,
    IRepository<AssociationMeetingParticipant> participants,
    IRepository<AssociationSetting> settings,
    IUnitOfWork unitOfWork)
    : IRequestHandler<GrantMeetingProxyCommand, MeetingParticipantDto>
{
    /// <inheritdoc/>
    public Task<MeetingParticipantDto> Handle(GrantMeetingProxyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MeetingParticipantDto> HandleCoreAsync(GrantMeetingProxyCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireManageAsync(cancellationToken).ConfigureAwait(false);
        var meeting = await MeetingRules.RequireAsync(meetings, request.MeetingId, cancellationToken).ConfigureAwait(false);
        if (MeetingRules.IsIn(meeting.Status, MeetingRules.Closed, MeetingRules.Cancelled))
        {
            throw MeetingRules.Locked();
        }

        if (!meeting.ProxiesAllowed)
        {
            throw AssociationErrors.RuleViolation("association_governance.proxies_not_allowed", "This meeting does not allow proxies.");
        }

        var rows = await settings.ListAsync(_ => true, cancellationToken).ConfigureAwait(false);
        if (rows.Count == 0 || rows[0].MaxProxiesPerHolder is not { } maximum || maximum < 1)
        {
            throw AssociationErrors.RuleViolation("association_governance.proxy_limit_not_configured", "No limit of proxies is configured.");
        }

        var people = await participants.ListAsync(p => p.MeetingId == meeting.Id, cancellationToken).ConfigureAwait(false);
        var grantor = people.FirstOrDefault(p => p.Id == request.GrantorParticipantId)
            ?? throw AssociationErrors.NotFound("Participant not found.");
        var holder = people.FirstOrDefault(p => p.Id == request.HolderParticipantId)
            ?? throw AssociationErrors.NotFound("Participant not found.");
        if (!grantor.IsEligibleVoter || !holder.IsEligibleVoter)
        {
            throw AssociationErrors.RuleViolation("association_governance.proxy_invalid", "Only people entitled to vote give and receive proxies.");
        }

        if (MeetingQuorum.IsAttending(grantor.Attendance) || holder.ProxyHolderId is not null || people.Any(p => p.ProxyHolderId == grantor.Id))
        {
            throw AssociationErrors.Conflict("association_governance.proxy_chain", "A person who attends or takes part in another proxy cannot give this one.");
        }

        if (people.Where(p => p.ProxyHolderId == holder.Id && p.Id != grantor.Id).Take(maximum).Count() >= maximum)
        {
            throw AssociationErrors.Conflict("association_governance.proxy_limit_reached", "This person already holds the maximum number of proxies.");
        }

        grantor.ProxyHolderId = holder.Id;
        grantor.Attendance = "absent";
        participants.Update(grantor);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new MeetingParticipantDto(grantor.Id, grantor.MeetingId, grantor.MemberId, grantor.IsEligibleVoter, grantor.Attendance, grantor.AttendanceRecordedAt, grantor.ProxyHolderId);
    }
}
