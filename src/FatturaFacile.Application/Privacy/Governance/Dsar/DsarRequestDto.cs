// <copyright file="DsarRequestDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Privacy.Governance.Dsar;

/// <summary>
/// A data subject access request.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="TenantId">The tenant.</param>
/// <param name="RequestNumber">The request number ("DSAR-2026-0001").</param>
/// <param name="SubjectType">The kind of data subject.</param>
/// <param name="SubjectEntityId">The identifier of the record of the data subject.</param>
/// <param name="SubjectEmail">The e-mail of the data subject.</param>
/// <param name="SubjectFullName">The full name of the data subject.</param>
/// <param name="RequestType">The kind of request.</param>
/// <param name="ReceivedAt">The reception instant.</param>
/// <param name="StatutoryDeadlineAt">The instant the request has to be answered by.</param>
/// <param name="DeadlineExtended">Whether the deadline was extended.</param>
/// <param name="ExtensionJustification">The justification of the extension.</param>
/// <param name="Status">The lifecycle state.</param>
/// <param name="IdentityVerifiedAt">The instant the identity was verified.</param>
/// <param name="IdentityVerificationMethod">The method the identity was verified with.</param>
/// <param name="CompletedAt">The completion instant.</param>
/// <param name="RefusalLegalJustification">The legal justification of a partial refusal.</param>
/// <param name="ExportArtifactPath">The storage path of the data package.</param>
/// <param name="PackageStatus">The state of the data package.</param>
/// <param name="AuditNotes">The audit notes.</param>
/// <param name="CreatedAt">The creation instant.</param>
/// <param name="UpdatedAt">The last update instant.</param>
/// <param name="CreatedBy">The creating user.</param>
/// <param name="UpdatedBy">The last updating user.</param>
/// <param name="DaysRemaining">The whole days left before the deadline, null once closed.</param>
/// <param name="IsOverdue">Whether the deadline passed while the request is open.</param>
public sealed record DsarRequestDto(
    Guid Id,
    Guid? TenantId,
    string RequestNumber,
    string SubjectType,
    string? SubjectEntityId,
    string SubjectEmail,
    string SubjectFullName,
    string RequestType,
    DateTime ReceivedAt,
    DateTime StatutoryDeadlineAt,
    bool DeadlineExtended,
    string? ExtensionJustification,
    string Status,
    DateTime? IdentityVerifiedAt,
    string? IdentityVerificationMethod,
    DateTime? CompletedAt,
    string? RefusalLegalJustification,
    string? ExportArtifactPath,
    string? PackageStatus,
    string? AuditNotes,
    DateTime? CreatedAt,
    DateTime? UpdatedAt,
    Guid? CreatedBy,
    Guid? UpdatedBy,
    int? DaysRemaining,
    bool IsOverdue);
