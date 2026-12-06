// <copyright file="DataRetentionRuleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Privacy.Governance.Retention;

/// <summary>
/// The retention rule of a module.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="TenantId">The tenant.</param>
/// <param name="ModuleCode">The module code.</param>
/// <param name="EntityClass">The stored entity the rule applies to.</param>
/// <param name="RetentionDays">The retention period, in days.</param>
/// <param name="ActionOnExpiry">What happens at expiry.</param>
/// <param name="IsStatutoryLocked">Whether law fixes the period and action.</param>
/// <param name="LegalBasisNote">The legal basis note.</param>
/// <param name="IsEnabled">Whether the purge applies the rule.</param>
/// <param name="CreatedAt">The creation instant.</param>
/// <param name="UpdatedAt">The last update instant.</param>
/// <param name="CreatedBy">The creating user.</param>
/// <param name="UpdatedBy">The last updating user.</param>
public sealed record DataRetentionRuleDto(
    Guid Id,
    Guid? TenantId,
    string ModuleCode,
    string EntityClass,
    int RetentionDays,
    string ActionOnExpiry,
    bool IsStatutoryLocked,
    string? LegalBasisNote,
    bool IsEnabled,
    DateTime? CreatedAt,
    DateTime? UpdatedAt,
    Guid? CreatedBy,
    Guid? UpdatedBy);
