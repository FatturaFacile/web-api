// <copyright file="LedgerMappingAccountGroupDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Mappings;

/// <summary>
/// A source account of the mapping tree with its targets.
/// </summary>
/// <param name="SourceAccountId">The source account.</param>
/// <param name="SourceAccountCode">The code of the source account.</param>
/// <param name="SourceAccountName">The name of the source account.</param>
/// <param name="Targets">The targets of the account.</param>
public sealed record LedgerMappingAccountGroupDto(
    Guid SourceAccountId,
    string SourceAccountCode,
    string SourceAccountName,
    IReadOnlyList<LedgerMappingTargetDto> Targets);
