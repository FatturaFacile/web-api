// <copyright file="EnrolmentFormDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Enrolment;

namespace FatturaFacile.Application.Associations.EnrolmentForms;

/// <summary>An enrolment form.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Title">The title.</param>
/// <param name="Description">The description.</param>
/// <param name="PublicToken">The token of the public link.</param>
/// <param name="YearId">The associative year.</param>
/// <param name="MembershipTypeId">The membership type.</param>
/// <param name="ApprovalMode">automatic or board.</param>
/// <param name="IsActive">Whether the form accepts applications.</param>
/// <param name="OpensAt">When it opens (UTC).</param>
/// <param name="ClosesAt">When it closes (UTC).</param>
/// <param name="Fields">The extra fields.</param>
/// <param name="CreatedAt">When it was created (UTC).</param>
public sealed record EnrolmentFormDto(
    Guid Id,
    string Title,
    string? Description,
    string PublicToken,
    Guid YearId,
    Guid MembershipTypeId,
    string ApprovalMode,
    bool IsActive,
    DateTime? OpensAt,
    DateTime? ClosesAt,
    IReadOnlyList<EnrolmentFieldDefinition> Fields,
    DateTime? CreatedAt)
{
    /// <summary>Gets the documents; absent from the answers that only save the form.</summary>
    public IReadOnlyList<EnrolmentFormDocumentDto>? Documents { get; init; }
}
