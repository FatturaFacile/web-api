// <copyright file="ListInstructorParticipantsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.MemberArea;

/// <summary>
/// Handles <see cref="ListInstructorParticipantsQuery"/>.
/// </summary>
/// <param name="areaTokens">The area token service.</param>
/// <param name="enrolments">The course enrolment repository.</param>
/// <param name="members">The member repository.</param>
/// <param name="contacts">The contact repository.</param>
public sealed class ListInstructorParticipantsQueryHandler(
    AssociationAreaTokenService areaTokens,
    IRepository<AssociationCourseEnrolment> enrolments,
    IRepository<AssociationMember> members,
    IRepository<Contact> contacts)
    : IRequestHandler<ListInstructorParticipantsQuery, IReadOnlyList<InstructorParticipantDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<InstructorParticipantDto>> Handle(ListInstructorParticipantsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<InstructorParticipantDto>> HandleCoreAsync(ListInstructorParticipantsQuery request, CancellationToken cancellationToken)
    {
        var access = await areaTokens.ResolveAccessAsync(request.AreaToken, isUnsafeMethod: false, cancellationToken).ConfigureAwait(false);
        var course = access.Course(request.CourseId);

        var enrolled = await enrolments.ListAsync(
            e => e.CourseId == course.Id && e.Status == AssociationCourseEnrolment.EnrolledStatus,
            cancellationToken).ConfigureAwait(false);

        if (enrolled.Count == 0)
        {
            return [];
        }

        var memberIds = enrolled.Select(e => e.MemberId).Distinct().ToHashSet();
        var memberList = await members.ListAsync(m => memberIds.Contains(m.Id), cancellationToken).ConfigureAwait(false);
        var memberMap = memberList.ToDictionary(m => m.Id);

        var contactIds = memberList.Select(m => m.ContactId).Distinct().ToHashSet();
        var contactList = await contacts.ListAsync(c => contactIds.Contains(c.Id), cancellationToken).ConfigureAwait(false);
        var contactMap = contactList.ToDictionary(c => c.Id);

        List<InstructorParticipantDto> result = [];
        foreach (var enrolment in enrolled)
        {
            var name = memberMap.TryGetValue(enrolment.MemberId, out var member)
                && contactMap.TryGetValue(member.ContactId, out var contact)
                    ? contact.DisplayName
                    : enrolment.MemberId.ToString("D");

            result.Add(new InstructorParticipantDto(enrolment.MemberId, name));
        }

        return result;
    }
}
