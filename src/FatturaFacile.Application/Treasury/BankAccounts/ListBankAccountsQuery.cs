// <copyright file="ListBankAccountsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Treasury.Common;

namespace FatturaFacile.Application.Treasury.BankAccounts;

/// <summary>
/// Lists the bank accounts of the company ("GET /api/v1/treasury/bank-accounts").
/// </summary>
/// <param name="Grid">The grid request: paging, sorting and the "grid_values" mode.</param>
/// <param name="Currency">The currency to keep, as sent.</param>
/// <param name="IsActive">The active flag to keep ("1", "0", "true" or "false"), as sent.</param>
public sealed record ListBankAccountsQuery(GridRequest Grid, string? Currency, string? IsActive) : IQuery<GridResult<BankAccountDto>>;
