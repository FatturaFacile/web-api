// <copyright file="PrivacyDataSubjectRequestDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Privacy.Compliance.Requests;

/// <summary>
/// A data subject request as exposed by the API.
/// </summary>
/// <param name="Id">The request identifier.</param>
/// <param name="TenantId">The owning tenant.</param>
/// <param name="RequestType">The type.</param>
/// <param name="Regulation">The regulation.</param>
/// <param name="SubjectType">The kind of subject.</param>
/// <param name="SubjectId">The subject.</param>
/// <param name="Status">The status.</param>
/// <param name="DeadlineAt">The statutory deadline.</param>
/// <param name="ExtendedUntil">The extended deadline.</param>
/// <param name="ExtensionReason">The reason of the extension.</param>
/// <param name="LegalHolds">The legal holds found by the erasure.</param>
/// <param name="ErasureSummary">The summary of the erasure.</param>
/// <param name="Notes">The notes.</param>
/// <param name="HandledBy">The handling user.</param>
/// <param name="CompletedAt">When the request was closed.</param>
/// <param name="IdentityVerifiedAt">When the identity was verified.</param>
/// <param name="IdentityVerifiedBy">The user that verified the identity.</param>
/// <param name="IdentityVerificationMethod">The verification method.</param>
/// <param name="InProgressAt">When the work started.</param>
/// <param name="RejectedAt">When the request was rejected.</param>
/// <param name="RejectionReason">The reason of the rejection.</param>
/// <param name="DeadlineDays">The answer period the deadline was computed with.</param>
/// <param name="RequesterReference">The requester reference.</param>
/// <param name="ResponseSummary">The written response.</param>
/// <param name="EffectiveDeadlineAt">The deadline in force (the extended one when extended).</param>
/// <param name="IsOverdue">Whether the open request is past its deadline.</param>
/// <param name="DaysRemaining">The whole days left (negative when overdue), null once closed.</param>
/// <param name="CreatedAt">The creation time.</param>
/// <param name="UpdatedAt">The last update time.</param>
/// <param name="CreatedBy">The creating user.</param>
/// <param name="UpdatedBy">The last updating user.</param>
/// <param name="Events">The history, present on the detail and workflow answers.</param>
public sealed record PrivacyDataSubjectRequestDto(
    Guid Id,
    Guid? TenantId,
    string RequestType,
    string Regulation,
    string SubjectType,
    Guid SubjectId,
    string Status,
    DateTime DeadlineAt,
    DateTime? ExtendedUntil,
    string? ExtensionReason,
    JsonElement? LegalHolds,
    JsonElement? ErasureSummary,
    string? Notes,
    Guid? HandledBy,
    DateTime? CompletedAt,
    DateTime? IdentityVerifiedAt,
    Guid? IdentityVerifiedBy,
    string? IdentityVerificationMethod,
    DateTime? InProgressAt,
    DateTime? RejectedAt,
    string? RejectionReason,
    int? DeadlineDays,
    string? RequesterReference,
    string? ResponseSummary,
    DateTime EffectiveDeadlineAt,
    bool IsOverdue,
    int? DaysRemaining,
    DateTime? CreatedAt,
    DateTime? UpdatedAt,
    Guid? CreatedBy,
    Guid? UpdatedBy,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<PrivacyDsrEventDto>? Events);
