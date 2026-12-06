// <copyright file="LedgerAccountMappingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Ledger;

/// <summary>
/// A cross-standard account mapping as the API returns it (Laravel "AccountMappingResource").
/// </summary>
/// <param name="Id">The mapping identifier.</param>
/// <param name="TenantId">The owning tenant.</param>
/// <param name="CompanyId">The owning company.</param>
/// <param name="SourceAccountId">The account of the source standard.</param>
/// <param name="SourceAccountCode">The code of the source account; omitted when the source account was not loaded.</param>
/// <param name="SourceAccountName">The name of the source account; omitted when the source account was not loaded.</param>
/// <param name="TargetAccountId">The account of the target standard, when it exists in the chart.</param>
/// <param name="SourceStandard">The source standard.</param>
/// <param name="TargetStandard">The target standard.</param>
/// <param name="TargetAccountCode">The code of the target account.</param>
/// <param name="TargetAccountName">The name of the target account.</param>
/// <param name="MappingType">The kind of mapping.</param>
/// <param name="IsBidirectional">Whether the mapping can be navigated from the target back to the source.</param>
/// <param name="AllocationPercentage">The share of the source balance that goes to the target.</param>
/// <param name="Notes">The free notes.</param>
/// <param name="IsActive">Whether the mapping is in force.</param>
/// <param name="CreatedAt">The creation time.</param>
public sealed record LedgerAccountMappingDto(
    Guid Id,
    Guid? TenantId,
    Guid? CompanyId,
    Guid SourceAccountId,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? SourceAccountCode,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? SourceAccountName,
    Guid? TargetAccountId,
    string SourceStandard,
    string TargetStandard,
    string TargetAccountCode,
    string TargetAccountName,
    string MappingType,
    bool IsBidirectional,
    decimal AllocationPercentage,
    string? Notes,
    bool IsActive,
    DateTime? CreatedAt);
