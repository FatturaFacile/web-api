// <copyright file="GetGeneralLedgerQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.GeneralLedgerBook;

/// <summary>
/// Reads a page of the general ledger (Laravel "Accounting\GeneralLedgerController@index", module "ledger").
/// </summary>
/// <param name="FromDate">The first posting day.</param>
/// <param name="ToDate">The last posting day.</param>
/// <param name="AccountCode">The code of the account the listing is restricted to.</param>
/// <param name="Source">The source filter: "all" (default), "invoices", "payments" or "banking".</param>
/// <param name="DateFormat">The date format: "iso" (default) or "european".</param>
/// <param name="Page">The page number, from 1 (default 1).</param>
/// <param name="PerPage">The lines per page, 1 to 500 (default 50).</param>
public sealed record GetGeneralLedgerQuery(
    DateOnly? FromDate,
    DateOnly? ToDate,
    string? AccountCode,
    string? Source,
    string? DateFormat,
    int? Page,
    int? PerPage) : IQuery<GeneralLedgerPageDto>, IGeneralLedgerFilter;
