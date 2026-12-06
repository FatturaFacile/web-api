// <copyright file="LedgerMappingStandardGroupDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Mappings;

/// <summary>
/// A source standard of the mapping tree with its source accounts.
/// </summary>
/// <param name="Standard">The source standard.</param>
/// <param name="Accounts">The source accounts of the standard.</param>
public sealed record LedgerMappingStandardGroupDto(string Standard, IReadOnlyList<LedgerMappingAccountGroupDto> Accounts);
