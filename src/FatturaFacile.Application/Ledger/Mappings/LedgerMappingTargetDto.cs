// <copyright file="LedgerMappingTargetDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Mappings;

/// <summary>
/// A target of a source account in the mapping tree.
/// </summary>
/// <param name="Id">The mapping identifier.</param>
/// <param name="TargetAccountId">The target account, when it exists in the chart.</param>
/// <param name="TargetStandard">The target standard.</param>
/// <param name="TargetAccountCode">The code of the target account.</param>
/// <param name="TargetAccountName">The name of the target account.</param>
/// <param name="MappingType">The kind of mapping.</param>
/// <param name="IsBidirectional">Whether the mapping can be navigated back.</param>
/// <param name="AllocationPercentage">The share of the source balance that goes to the target.</param>
/// <param name="IsActive">Whether the mapping is in force.</param>
public sealed record LedgerMappingTargetDto(
    Guid Id,
    Guid? TargetAccountId,
    string TargetStandard,
    string TargetAccountCode,
    string TargetAccountName,
    string MappingType,
    bool IsBidirectional,
    decimal AllocationPercentage,
    bool IsActive);
