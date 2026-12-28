// <copyright file="AssignFeeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.FeeAssignments;

/// <summary>Handles <see cref="AssignFeeCommand"/>.</summary>
/// <param name="gate">The gate.</param>
/// <param name="members">The members.</param>
/// <param name="plans">The plans.</param>
/// <param name="courses">The courses.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="instalments">The instalments.</param>
/// <param name="fees">The fees.</param>
/// <param name="timeProvider">The time provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class AssignFeeCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationMember> members,
    IRepository<AssociationFeePlan> plans,
    IRepository<AssociationCourse> courses,
    IRepository<AssociationMembership> memberships,
    IRepository<Contact> contacts,
    IRepository<AssociationFeeInstalment> instalments,
    AssociationFeeAssigner fees,
    TimeProvider timeProvider,
    IUnitOfWork unitOfWork)
    : IRequestHandler<AssignFeeCommand, FeeAssignmentDto>
{
    /// <inheritdoc/>
    public Task<FeeAssignmentDto> Handle(AssignFeeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static RequestValidationException Unknown(string field) =>
        RequestValidationException.ForField(field, $"The selected {field} does not exist.");

    private async Task CheckReferencesAsync(AssignFeeCommand request, CancellationToken cancellationToken)
    {
        if (request.CourseId is { } courseId && !await courses.AnyAsync(c => c.Id == courseId, cancellationToken).ConfigureAwait(false))
        {
            throw Unknown("course_id");
        }

        if (request.MembershipId is { } membershipId && !await memberships.AnyAsync(m => m.Id == membershipId, cancellationToken).ConfigureAwait(false))
        {
            throw Unknown("membership_id");
        }

        if (request.PayerContactId is { } payerId && !await contacts.AnyAsync(c => c.Id == payerId, cancellationToken).ConfigureAwait(false))
        {
            throw Unknown("payer_contact_id");
        }
    }

    private async Task<FeeAssignmentDto> HandleCoreAsync(AssignFeeCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireFinanceAsync(cancellationToken).ConfigureAwait(false);
        var member = await members.GetByIdAsync(request.MemberId!.Value, cancellationToken).ConfigureAwait(false) ?? throw Unknown("member_id");
        var plan = await plans.GetByIdAsync(request.FeePlanId!.Value, cancellationToken).ConfigureAwait(false) ?? throw Unknown("fee_plan_id");
        await CheckReferencesAsync(request, cancellationToken).ConfigureAwait(false);

        var startsOn = request.StartsOn ?? DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
        var endsOn = request.EndsOn ?? startsOn.AddYears(1).AddDays(-1);
        if (endsOn < startsOn)
        {
            throw AssociationErrors.RuleViolation("associations.fee_period_invalid", "The fee cannot end before it starts.");
        }

        var overrides = new AssociationFeeOverrides(request.CourseId, request.PayerContactId, request.ApplyFamilyDiscount ?? true);
        var assignment = await fees.AssignAsync(member, plan, request.MembershipId, startsOn, endsOn, overrides, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var schedule = await instalments.ListAsync(i => i.FeeAssignmentId == assignment.Id, cancellationToken).ConfigureAwait(false);
        return FeeAssignmentMapping.ToDto(assignment, schedule);
    }
}
