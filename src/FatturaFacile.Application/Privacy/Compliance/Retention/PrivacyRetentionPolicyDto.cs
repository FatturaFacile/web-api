// <copyright file="PrivacyRetentionPolicyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Privacy.Compliance.Retention;

/// <summary>
/// A retention policy as exposed by the API.
/// </summary>
/// <param name="Id">The policy identifier.</param>
/// <param name="TenantId">The owning tenant.</param>
/// <param name="EntryKey">The key of the registered table.</param>
/// <param name="RetentionDays">The days after which a row is anonymised.</param>
/// <param name="Action">The action on expiry.</param>
/// <param name="IsActive">Whether the policy runs.</param>
/// <param name="LegalBasisNote">The legal basis note.</param>
/// <param name="LastRunAt">When the policy last anonymised rows.</param>
/// <param name="CreatedAt">The creation time.</param>
/// <param name="UpdatedAt">The last update time.</param>
/// <param name="CreatedBy">The creating user.</param>
/// <param name="UpdatedBy">The last updating user.</param>
public sealed record PrivacyRetentionPolicyDto(
    Guid Id,
    Guid? TenantId,
    string EntryKey,
    int RetentionDays,
    string Action,
    bool IsActive,
    string? LegalBasisNote,
    DateTime? LastRunAt,
    DateTime? CreatedAt,
    DateTime? UpdatedAt,
    Guid? CreatedBy,
    Guid? UpdatedBy);
