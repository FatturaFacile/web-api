// <copyright file="FeeAssignmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.FeeAssignments;

/// <summary>A fee assigned to a person.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="MemberId">The member.</param>
/// <param name="FeePlanId">The plan.</param>
/// <param name="PayerContactId">Who pays.</param>
/// <param name="CourseId">The course.</param>
/// <param name="MembershipId">The membership.</param>
/// <param name="FamilyDiscountId">The family discount.</param>
/// <param name="Description">The description.</param>
/// <param name="StartsOn">The first day.</param>
/// <param name="EndsOn">The last day.</param>
/// <param name="GrossAmount">The amount before the discount.</param>
/// <param name="DiscountAmount">The discount.</param>
/// <param name="NetAmount">The amount owed.</param>
/// <param name="PerAttendanceAmount">The amount of one attendance.</param>
/// <param name="LessonsTotal">The lessons of a package.</param>
/// <param name="LessonsRemaining">The lessons left.</param>
/// <param name="Status">active or cancelled.</param>
/// <param name="Instalments">The instalments.</param>
public sealed record FeeAssignmentDto(
    Guid Id,
    Guid MemberId,
    Guid? FeePlanId,
    Guid PayerContactId,
    Guid? CourseId,
    Guid? MembershipId,
    Guid? FamilyDiscountId,
    string Description,
    DateOnly StartsOn,
    DateOnly? EndsOn,
    decimal GrossAmount,
    decimal DiscountAmount,
    decimal NetAmount,
    decimal? PerAttendanceAmount,
    int? LessonsTotal,
    int? LessonsRemaining,
    string Status,
    IReadOnlyList<FeeInstalmentDto> Instalments)
{
    /// <summary>Gets the person; only in the list.</summary>
    public FeeMemberDto? Member { get; init; }
}
