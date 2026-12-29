// <copyright file="AddMeetingParticipantsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Common.Exceptions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using FluentValidation.Results;
using MediatR;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Handles <see cref="AddMeetingParticipantsCommand"/>.</summary>
/// <remarks>The members with a membership in force, the holders of an office, the holders of a registry type or a selection; minors never vote.</remarks>
/// <param name="gate">The capabilities.</param>
/// <param name="meetings">The meetings.</param>
/// <param name="participants">The participants.</param>
/// <param name="members">The people.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="offices">The offices held.</param>
/// <param name="socialRoles">The offices.</param>
/// <param name="assignments">The registry types held.</param>
/// <param name="registryTypes">The registry types.</param>
/// <param name="protector">The field protection.</param>
/// <param name="timeProvider">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class AddMeetingParticipantsCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationMeeting> meetings,
    IRepository<AssociationMeetingParticipant> participants,
    IRepository<AssociationMember> members,
    IRepository<AssociationMembership> memberships,
    IRepository<AssociationMemberSocialRole> offices,
    IRepository<AssociationSocialRole> socialRoles,
    IRepository<AssociationRegistryAssignment> assignments,
    IRepository<AssociationRegistryType> registryTypes,
    ISecretProtector protector,
    TimeProvider timeProvider,
    IUnitOfWork unitOfWork)
    : IRequestHandler<AddMeetingParticipantsCommand, AddMeetingParticipantsResultDto>
{
    /// <inheritdoc/>
    public Task<AddMeetingParticipantsResultDto> Handle(AddMeetingParticipantsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static ValidationException Unknown(string field) => new([new ValidationFailure(field, "The selected value does not exist.")]);

    private async Task<AddMeetingParticipantsResultDto> HandleCoreAsync(AddMeetingParticipantsCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireManageAsync(cancellationToken).ConfigureAwait(false);
        var meeting = await MeetingRules.RequireAsync(meetings, request.MeetingId, cancellationToken).ConfigureAwait(false);
        MeetingRules.EnsureEditable(meeting);
        var day = DateOnly.FromDateTime(meeting.ScheduledAt ?? timeProvider.GetUtcNow().UtcDateTime);
        var people = request.Source switch
        {
            "members" => await MembersInForceAsync(day, cancellationToken).ConfigureAwait(false),
            "board" => await OfficeHoldersAsync(request.SocialRoleIds, day, cancellationToken).ConfigureAwait(false),
            "registry_type" => await TypeHoldersAsync(request.RegistryTypeId!.Value, day, cancellationToken).ConfigureAwait(false),
            _ => await SelectedAsync(request.MemberIds!, cancellationToken).ConfigureAwait(false),
        };
        var present = (await participants.ListAsync(p => p.MeetingId == meeting.Id, cancellationToken).ConfigureAwait(false))
            .Select(p => p.MemberId)
            .ToHashSet();
        var added = 0;
        foreach (var member in people.Where(m => !present.Contains(m.Id)))
        {
            await participants.AddAsync(
                new AssociationMeetingParticipant
                {
                    MeetingId = meeting.Id,
                    MemberId = member.Id,
                    IsEligibleVoter = (request.Eligible ?? true) && !member.IsMinor(protector, day),
                },
                cancellationToken).ConfigureAwait(false);
            added++;
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new AddMeetingParticipantsResultDto(added);
    }

    private Task<IReadOnlyList<AssociationMember>> MembersInForceAsync(DateOnly day, CancellationToken cancellationToken)
    {
        var inForce = memberships.Query()
            .Where(m => m.Status == AssociationMembership.ActiveStatus && m.ValidFrom <= day && m.ValidTo >= day);
        return members.ListAsync(m => m.Status == "active" && inForce.Any(x => x.MemberId == m.Id), cancellationToken);
    }

    private async Task<IReadOnlyList<AssociationMember>> OfficeHoldersAsync(IReadOnlyList<Guid>? roleIds, DateOnly day, CancellationToken cancellationToken)
    {
        var held = offices.Query().Where(o => o.ValidFrom <= day && (o.ValidTo == null || o.ValidTo >= day));
        if (roleIds is { Count: > 0 })
        {
            var wanted = roleIds.ToHashSet();
            var known = await socialRoles.ListAsync(r => wanted.Contains(r.Id), cancellationToken).ConfigureAwait(false);
            if (known.Count != wanted.Count)
            {
                throw Unknown("social_role_ids");
            }

            held = held.Where(o => wanted.Contains(o.SocialRoleId));
        }

        return await members.ListAsync(m => held.Any(o => o.MemberId == m.Id), cancellationToken).ConfigureAwait(false);
    }

    private async Task<IReadOnlyList<AssociationMember>> TypeHoldersAsync(Guid typeId, DateOnly day, CancellationToken cancellationToken)
    {
        if (!await registryTypes.AnyAsync(t => t.Id == typeId, cancellationToken).ConfigureAwait(false))
        {
            throw Unknown("registry_type_id");
        }

        var held = assignments.Query().Where(a => a.RegistryTypeId == typeId && a.ValidFrom <= day && (a.ValidTo == null || a.ValidTo >= day));
        return await members.ListAsync(m => held.Any(a => a.MemberId == m.Id), cancellationToken).ConfigureAwait(false);
    }

    private async Task<IReadOnlyList<AssociationMember>> SelectedAsync(IReadOnlyList<Guid> memberIds, CancellationToken cancellationToken)
    {
        var wanted = memberIds.ToHashSet();
        var found = await members.ListAsync(m => wanted.Contains(m.Id), cancellationToken).ConfigureAwait(false);
        return found.Count == wanted.Count ? found : throw Unknown("member_ids");
    }
}
