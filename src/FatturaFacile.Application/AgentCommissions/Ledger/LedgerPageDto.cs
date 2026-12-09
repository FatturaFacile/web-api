// <copyright file="LedgerPageDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AgentCommissions.Ledger;

/// <summary>
/// A page of the ledger with the pagination of the Laravel paginator and the totals of the whole selection.
/// </summary>
/// <param name="Items">The entries of the page.</param>
/// <param name="CurrentPage">The page.</param>
/// <param name="LastPage">The last page, at least 1.</param>
/// <param name="PerPage">The page size.</param>
/// <param name="Total">The number of entries of the selection.</param>
/// <param name="Totals">The totals of the selection.</param>
public sealed record LedgerPageDto(
    IReadOnlyList<CommissionEntryDto> Items,
    int CurrentPage,
    int LastPage,
    int PerPage,
    int Total,
    LedgerTotalsDto Totals);
