// <copyright file="EnrolmentApplicationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Associations.Applications;

/// <summary>An enrolment application.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="FormId">The form.</param>
/// <param name="MemberId">The member.</param>
/// <param name="MembershipId">The membership.</param>
/// <param name="Status">submitted, pending_board, approved or rejected.</param>
/// <param name="DecisionReference">The reference of the decision.</param>
/// <param name="DecidedBy">The deciding user.</param>
/// <param name="DecidedAt">When it was decided (UTC).</param>
/// <param name="DecisionNotes">The notes of the decision.</param>
/// <param name="CreatedAt">When it was submitted (UTC).</param>
public sealed record EnrolmentApplicationDto(
    Guid Id,
    Guid FormId,
    Guid? MemberId,
    Guid? MembershipId,
    string Status,
    string? DecisionReference,
    Guid? DecidedBy,
    DateTime? DecidedAt,
    string? DecisionNotes,
    DateTime? CreatedAt)
{
    /// <summary>Gets what the applicant submitted; only on a single application.</summary>
    public JsonElement? Payload { get; init; }

    /// <summary>Gets the uploaded documents; only on a single application.</summary>
    public IReadOnlyList<EnrolmentUploadDto>? Uploads { get; init; }
}
