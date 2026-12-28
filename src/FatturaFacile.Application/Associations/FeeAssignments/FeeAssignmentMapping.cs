// <copyright file="FeeAssignmentMapping.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;

namespace FatturaFacile.Application.Associations.FeeAssignments;

/// <summary>Maps fee assignments.</summary>
public static class FeeAssignmentMapping
{
    /// <summary>Maps an assignment with its instalments.</summary>
    /// <param name="assignment">The assignment.</param>
    /// <param name="instalments">Its instalments.</param>
    /// <returns>The view.</returns>
    public static FeeAssignmentDto ToDto(AssociationFeeAssignment assignment, IEnumerable<AssociationFeeInstalment> instalments)
    {
        ArgumentNullException.ThrowIfNull(assignment);
        ArgumentNullException.ThrowIfNull(instalments);
        return new FeeAssignmentDto(
            assignment.Id,
            assignment.MemberId,
            assignment.FeePlanId,
            assignment.PayerContactId,
            assignment.CourseId,
            assignment.MembershipId,
            assignment.FamilyDiscountId,
            assignment.Description,
            assignment.StartsOn,
            assignment.EndsOn,
            assignment.GrossAmount,
            assignment.DiscountAmount,
            assignment.NetAmount,
            assignment.PerAttendanceAmount,
            assignment.LessonsTotal,
            assignment.LessonsRemaining,
            assignment.Status,
            [.. instalments.OrderBy(i => i.Sequence).Select(i => new FeeInstalmentDto(i.Id, i.Sequence, i.DueOn, i.Amount, i.PaidAmount, i.Status))]);
    }
}
