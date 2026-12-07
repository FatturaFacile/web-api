// <copyright file="GeneralLedgerPageDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.GeneralLedgerBook;

/// <summary>
/// A page of the general ledger listing with the totals of the whole listing.
/// </summary>
/// <param name="Entries">The lines of the page.</param>
/// <param name="Totals">The totals of every line of the listing, not only of the page.</param>
/// <param name="Pagination">The page numbers.</param>
public sealed record GeneralLedgerPageDto(IReadOnlyList<GeneralLedgerEntryDto> Entries, GeneralLedgerTotalsDto Totals, GeneralLedgerPaginationDto Pagination);
