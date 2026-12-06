// <copyright file="ConsentLedgerEntryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Privacy.Governance.Consents;

/// <summary>
/// An entry of the consent ledger.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="TenantId">The tenant.</param>
/// <param name="Sequence">The position in the ledger of the tenant.</param>
/// <param name="SubjectType">The kind of data subject.</param>
/// <param name="SubjectEntityId">The identifier of the record of the data subject.</param>
/// <param name="SubjectIdentifierHash">The keyed hash of the identifier of the data subject.</param>
/// <param name="PurposeCode">The purpose of the consent.</param>
/// <param name="ConsentGranted">Whether the consent is granted or withdrawn.</param>
/// <param name="PolicyVersion">The privacy policy version.</param>
/// <param name="CapturedAt">The capture instant.</param>
/// <param name="IpAddress">The IP address of the capture.</param>
/// <param name="UserAgent">The user agent of the capture.</param>
/// <param name="ProofChannel">The capture channel.</param>
/// <param name="PreviousEntryHash">The hash of the previous entry.</param>
/// <param name="EntryHash">The hash of the entry.</param>
/// <param name="CreatedAt">The creation instant.</param>
/// <param name="UpdatedAt">The last update instant.</param>
/// <param name="CreatedBy">The creating user.</param>
/// <param name="UpdatedBy">The last updating user.</param>
public sealed record ConsentLedgerEntryDto(
    Guid Id,
    Guid? TenantId,
    int Sequence,
    string SubjectType,
    string? SubjectEntityId,
    string SubjectIdentifierHash,
    string PurposeCode,
    bool ConsentGranted,
    string PolicyVersion,
    DateTime CapturedAt,
    string? IpAddress,
    string? UserAgent,
    string ProofChannel,
    string PreviousEntryHash,
    string EntryHash,
    DateTime? CreatedAt,
    DateTime? UpdatedAt,
    Guid? CreatedBy,
    Guid? UpdatedBy);
