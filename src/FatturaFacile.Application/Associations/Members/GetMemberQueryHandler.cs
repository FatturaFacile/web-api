// <copyright file="GetMemberQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Members;

/// <summary>Handles <see cref="GetMemberQuery"/>.</summary>
/// <remarks>Adds the registry types, offices and memberships.</remarks>
/// <param name="gate">The capabilities.</param>
/// <param name="members">The people.</param>
/// <param name="assignments">The registry types held.</param>
/// <param name="registryTypes">The registry types.</param>
/// <param name="offices">The offices held.</param>
/// <param name="socialRoles">The offices.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="presenter">The record presenter.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class GetMemberQueryHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationMember> members,
    IRepository<AssociationRegistryAssignment> assignments,
    IRepository<AssociationRegistryType> registryTypes,
    IRepository<AssociationMemberSocialRole> offices,
    IRepository<AssociationSocialRole> socialRoles,
    IRepository<AssociationMembership> memberships,
    MemberPresenter presenter)
    : IRequestHandler<GetMemberQuery, MemberDto>
{
    /// <inheritdoc/>
    public Task<MemberDto> Handle(GetMemberQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MemberDto> HandleCoreAsync(GetMemberQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireReadAsync(cancellationToken).ConfigureAwait(false);
        var member = await members.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Member not found.");
        var types = await assignments.ListAsync(a => a.MemberId == member.Id, cancellationToken).ConfigureAwait(false);
        var typeIds = types.Select(a => a.RegistryTypeId).ToList();
        var typeNames = (await registryTypes.ListAsync(t => typeIds.Contains(t.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(t => t.Id);
        var held = await offices.ListAsync(o => o.MemberId == member.Id, cancellationToken).ConfigureAwait(false);
        var roleIds = held.Select(o => o.SocialRoleId).ToList();
        var roles = (await socialRoles.ListAsync(r => roleIds.Contains(r.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(r => r.Id);
        var years = await memberships.ListAsync(m => m.MemberId == member.Id, cancellationToken).ConfigureAwait(false);
        var record = (await presenter.PresentAsync([member], cancellationToken).ConfigureAwait(false))[0];
        return record with
        {
            RegistryAssignments =
            [
                .. types.OrderBy(a => a.ValidFrom).Select(a => new MemberRegistryAssignmentDto(
                    a.Id, a.RegistryTypeId, typeNames.GetValueOrDefault(a.RegistryTypeId)?.Code, typeNames.GetValueOrDefault(a.RegistryTypeId)?.Name, a.YearId, a.ValidFrom, a.ValidTo)),
            ],
            SocialRoles =
            [
                .. held.OrderBy(o => o.ValidFrom).Select(o => new MemberSocialRoleDto(
                    o.Id, o.SocialRoleId, roles.GetValueOrDefault(o.SocialRoleId)?.Code, roles.GetValueOrDefault(o.SocialRoleId)?.Name, o.ValidFrom, o.ValidTo, o.Notes)),
            ],
            Memberships =
            [
                .. years.OrderBy(m => m.ValidFrom).Select(m => new MemberMembershipDto(m.Id, m.YearId, m.MembershipTypeId, m.Status, m.CardNumber, m.ValidFrom, m.ValidTo)),
            ],
        };
    }
}
