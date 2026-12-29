// <copyright file="ActivateMembershipCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Memberships;

/// <summary>Handles <see cref="ActivateMembershipCommand"/>.</summary>
/// <param name="gate">The capabilities.</param>
/// <param name="members">The people.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="membershipTypes">The types.</param>
/// <param name="activator">The activator.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ActivateMembershipCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationMember> members,
    IRepository<AssociationMembership> memberships,
    IRepository<AssociationMembershipType> membershipTypes,
    AssociationMembershipActivator activator,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ActivateMembershipCommand, MembershipDto>
{
    /// <inheritdoc/>
    public Task<MembershipDto> Handle(ActivateMembershipCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MembershipDto> HandleCoreAsync(ActivateMembershipCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireManageAsync(cancellationToken).ConfigureAwait(false);
        var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        await using (transaction.ConfigureAwait(false))
        {
            var membership = await memberships.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
                ?? throw AssociationErrors.NotFound("Membership not found.");
            var type = await membershipTypes.GetByIdAsync(membership.MembershipTypeId, cancellationToken).ConfigureAwait(false)
                ?? throw AssociationErrors.NotFound("Membership type not found.");
            if (!string.Equals(membership.Status, AssociationMembership.ActiveStatus, StringComparison.Ordinal))
            {
                if (membership.Status is not ("pending" or "suspended"))
                {
                    throw AssociationErrors.Conflict("associations.membership_cannot_activate", "A membership in this state cannot be activated.");
                }

                var member = await members.GetByIdAsync(membership.MemberId, cancellationToken).ConfigureAwait(false)
                    ?? throw AssociationErrors.NotFound("Member not found.");
                await activator.ActivateAsync(membership, type, member, cancellationToken).ConfigureAwait(false);
                _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
                await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
            }

            return MembershipMapping.ToDto(membership, type);
        }
    }
}
