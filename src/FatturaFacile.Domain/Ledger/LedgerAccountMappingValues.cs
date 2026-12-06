// <copyright file="LedgerAccountMappingValues.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The attributes of an account mapping, written as a whole (Laravel "SaveAccountMappingHandler" replaces the full payload).
/// </summary>
/// <param name="SourceAccountId">The account of the source standard.</param>
/// <param name="TargetAccountId">The account of the target standard, when it exists in the chart.</param>
/// <param name="SourceStandard">The source standard.</param>
/// <param name="TargetStandard">The target standard.</param>
/// <param name="TargetAccountCode">The code of the target account.</param>
/// <param name="TargetAccountName">The name of the target account.</param>
/// <param name="MappingType">The kind of mapping (see <see cref="MappingTypes"/>).</param>
/// <param name="IsBidirectional">Whether the mapping can be navigated from the target back to the source.</param>
/// <param name="AllocationPercentage">The share of the source balance that goes to the target.</param>
/// <param name="Notes">The free notes.</param>
/// <param name="IsActive">Whether the mapping is in force.</param>
public sealed record LedgerAccountMappingValues(
    Guid SourceAccountId,
    Guid? TargetAccountId,
    string SourceStandard,
    string TargetStandard,
    string TargetAccountCode,
    string TargetAccountName,
    string MappingType,
    bool IsBidirectional,
    decimal AllocationPercentage,
    string? Notes,
    bool IsActive);
