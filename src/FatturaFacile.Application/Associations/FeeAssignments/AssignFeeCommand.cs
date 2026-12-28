// <copyright file="AssignFeeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.FeeAssignments;

/// <summary>Assigns a fee plan to a person, with its instalments.</summary>
/// <param name="MemberId">The member.</param>
/// <param name="FeePlanId">The plan.</param>
/// <param name="StartsOn">The first day; today by default.</param>
/// <param name="EndsOn">The last day; one year after the start by default.</param>
/// <param name="CourseId">The course.</param>
/// <param name="MembershipId">The membership.</param>
/// <param name="PayerContactId">Who pays; the guardian of a minor by default.</param>
/// <param name="ApplyFamilyDiscount">Whether the family discount applies; true by default.</param>
public sealed record AssignFeeCommand(
    Guid? MemberId,
    Guid? FeePlanId,
    DateOnly? StartsOn,
    DateOnly? EndsOn,
    Guid? CourseId,
    Guid? MembershipId,
    Guid? PayerContactId,
    bool? ApplyFamilyDiscount) : IRequest<FeeAssignmentDto>;
