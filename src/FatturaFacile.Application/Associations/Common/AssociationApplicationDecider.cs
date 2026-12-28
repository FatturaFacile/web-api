// <copyright file="AssociationApplicationDecider.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Associations.Common;

/// <summary>Applies an approval or refusal to an enrolment application and its membership. The caller saves.</summary>
/// <param name="applications">The applications.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="membershipTypes">The membership types.</param>
/// <param name="members">The members.</param>
/// <param name="activator">The membership activation.</param>
/// <param name="timeProvider">The clock.</param>
public sealed class AssociationApplicationDecider(
    IRepository<AssociationEnrolmentApplication> applications,
    IRepository<AssociationMembership> memberships,
    IRepository<AssociationMembershipType> membershipTypes,
    IRepository<AssociationMember> members,
    AssociationMembershipActivator activator,
    TimeProvider timeProvider)
{
    /// <summary>Decides an application that still waits; an already decided one is left as it is.</summary>
    /// <param name="applicationId">The application.</param>
    /// <param name="approved">Whether it is approved.</param>
    /// <param name="decidedBy">The acting user.</param>
    /// <param name="reference">The reference of the decision.</param>
    /// <param name="notes">The notes.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The member to welcome when the application was approved now; otherwise null.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The application or its type is missing.</exception>
    public async Task<AssociationMember?> DecideAsync(Guid applicationId, bool approved, Guid? decidedBy, string? reference, string? notes, CancellationToken cancellationToken)
    {
        var application = await applications.GetByIdAsync(applicationId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Application not found.");
        if (application.Status is not (AssociationEnrolmentApplication.SubmittedStatus or AssociationEnrolmentApplication.PendingBoardStatus))
        {
            return null;
        }

        var member = application.MemberId is { } memberId
            ? await members.GetByIdAsync(memberId, cancellationToken).ConfigureAwait(false)
            : null;
        var membership = application.MembershipId is { } membershipId
            ? await memberships.GetByIdAsync(membershipId, cancellationToken).ConfigureAwait(false)
            : null;
        if (approved && member is not null && membership is not null)
        {
            var type = await membershipTypes.GetByIdAsync(membership.MembershipTypeId, cancellationToken).ConfigureAwait(false)
                ?? throw AssociationErrors.NotFound("Membership type not found.");
            await activator.ActivateAsync(membership, type, member, cancellationToken).ConfigureAwait(false);
        }
        else if (!approved && string.Equals(membership?.Status, "pending", StringComparison.Ordinal))
        {
            membership!.Status = "rejected";
            membership.StatusReason = notes;
            if (string.Equals(member?.Status, "candidate", StringComparison.Ordinal))
            {
                member!.Status = "inactive";
            }
        }

        application.Status = approved ? AssociationEnrolmentApplication.ApprovedStatus : AssociationEnrolmentApplication.RejectedStatus;
        application.DecidedBy = decidedBy;
        application.DecidedAt = timeProvider.GetUtcNow().UtcDateTime;
        application.DecisionReference = reference;
        application.DecisionNotes = notes;
        return approved ? member : null;
    }
}
