// <copyright file="ListLedgerAccountsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Accounts;

/// <summary>
/// Lists the accounts of the active tenant by code with the grid protocol ("GET /api/v1/general-ledger/accounts").
/// </summary>
/// <param name="Grid">The grid parameters ("per_page" defaults to 50).</param>
/// <param name="AccountType">Filter on the account type.</param>
/// <param name="IsActive">Filter on the active flag, when the parameter was sent.</param>
/// <param name="IsPostable">Filter on the postable flag, when the parameter was sent.</param>
/// <param name="TemplateCode">Filter on the template the accounts were imported from.</param>
/// <param name="Search">Case-insensitive match on the account code, the name or the statutory code.</param>
public sealed record ListLedgerAccountsQuery(
    GridRequest Grid,
    string? AccountType = null,
    bool? IsActive = null,
    bool? IsPostable = null,
    string? TemplateCode = null,
    string? Search = null) : IQuery<GridResult<LedgerAccountDto>>;
