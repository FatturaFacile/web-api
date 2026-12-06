// <copyright file="LedgerAccountTreeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Accounts;

/// <summary>
/// The chart of accounts tree with its metadata.
/// </summary>
/// <param name="Roots">The root nodes (and the nodes whose parent is filtered out), by account code.</param>
/// <param name="Meta">The totals and the UI copy.</param>
public sealed record LedgerAccountTreeDto(IReadOnlyList<LedgerAccountTreeNodeDto> Roots, LedgerAccountTreeMetaDto Meta);
