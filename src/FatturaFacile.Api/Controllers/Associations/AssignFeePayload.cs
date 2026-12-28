// <copyright file="AssignFeePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>The body of a fee assignment.</summary>
/// <param name="MemberId">The member.</param>
/// <param name="FeePlanId">The plan.</param>
/// <param name="StartsOn">The first day.</param>
/// <param name="EndsOn">The last day.</param>
/// <param name="CourseId">The course.</param>
/// <param name="MembershipId">The membership.</param>
/// <param name="PayerContactId">Who pays.</param>
/// <param name="ApplyFamilyDiscount">Whether the family discount applies.</param>
public sealed record AssignFeePayload(
    [property: JsonPropertyName("member_id")] Guid? MemberId,
    [property: JsonPropertyName("fee_plan_id")] Guid? FeePlanId,
    [property: JsonPropertyName("starts_on")] DateOnly? StartsOn,
    [property: JsonPropertyName("ends_on")] DateOnly? EndsOn,
    [property: JsonPropertyName("course_id")] Guid? CourseId,
    [property: JsonPropertyName("membership_id")] Guid? MembershipId,
    [property: JsonPropertyName("payer_contact_id")] Guid? PayerContactId,
    [property: JsonPropertyName("apply_family_discount")] bool? ApplyFamilyDiscount);
