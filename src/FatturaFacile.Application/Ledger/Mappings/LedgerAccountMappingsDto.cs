// <copyright file="LedgerAccountMappingsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Mappings;

/// <summary>
/// The answer of the mapping list: the flat mappings, the bidirectional mappings that point to the filtered source account and
/// the tree grouped by source standard and source account.
/// </summary>
/// <param name="Mappings">The mappings, by standards and target code.</param>
/// <param name="Incoming">The bidirectional mappings that target the account of the "source_account_id" filter.</param>
/// <param name="Tree">The mappings grouped by source standard, then by source account.</param>
public sealed record LedgerAccountMappingsDto(
    IReadOnlyList<LedgerAccountMappingDto> Mappings,
    IReadOnlyList<LedgerAccountMappingDto> Incoming,
    IReadOnlyList<LedgerMappingStandardGroupDto> Tree);
