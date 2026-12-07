// <copyright file="GeneralLedgerPaginationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.GeneralLedgerBook;

/// <summary>
/// The page of the general ledger listing.
/// </summary>
/// <param name="Page">The page number, from 1.</param>
/// <param name="PerPage">The lines per page.</param>
/// <param name="TotalEntries">The number of lines of the whole listing.</param>
/// <param name="LastPage">The last page, at least 1.</param>
public sealed record GeneralLedgerPaginationDto(int Page, int PerPage, int TotalEntries, int LastPage);
