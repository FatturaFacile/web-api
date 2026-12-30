// <copyright file="EndMembershipCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Memberships;

/// <summary>Handles <see cref="EndMembershipCommand"/>.</summary>
/// <param name="gate">The capabilities.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="members">The people.</param>
/// <param name="credentials">The credentials.</param>
/// <param name="timeProvider">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class EndMembershipCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationMembership> memberships,
    IRepository<AssociationMember> members,
    AssociationCredentialService credentials,
    TimeProvider timeProvider,
    IUnitOfWork unitOfWork)
    : IRequestHandler<EndMembershipCommand, MembershipDto>
{
    /// <inheritdoc/>
    public Task<MembershipDto> Handle(EndMembershipCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MembershipDto> HandleCoreAsync(EndMembershipCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireManageAsync(cancellationToken).ConfigureAwait(false);
        var membership = await memberships.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Membership not found.");
        var member = await members.GetByIdAsync(membership.MemberId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Member not found.");
        var status = request.Cease ? "ceased" : "suspended";
        membership.Status = status;
        membership.StatusReason = string.IsNullOrWhiteSpace(request.Reason) ? null : request.Reason;
        membership.CeasedOn = request.Cease ? DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime) : null;
        memberships.Update(membership);

        // The credentials belong to the person: they survive while another membership is live.
        var live = await memberships
            .AnyAsync(m => m.MemberId == member.Id && m.Id != membership.Id && m.Status == AssociationMembership.ActiveStatus, cancellationToken)
            .ConfigureAwait(false);
        if (!live)
        {
            await credentials.RevokeAllAsync(member.Id, status, cancellationToken).ConfigureAwait(false);
            if (request.Cease)
            {
                member.Status = "inactive";
                members.Update(member);
            }
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return MembershipMapping.ToDto(membership);
    }
}
