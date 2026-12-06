// <copyright file="GetLedgerAccountTreeQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.Application.Ledger.Accounts;

/// <summary>
/// Gets the hierarchical chart of accounts of the active tenant ("GET /api/v1/general-ledger/accounts-tree").
/// </summary>
/// <param name="Locale">The locale of the UI copy.</param>
/// <param name="TemplateCode">Filter on the template the accounts were imported from.</param>
/// <param name="AccountType">Filter on the account type.</param>
/// <param name="IsActive">Filter on the active flag, when the parameter was sent.</param>
/// <param name="Search">Text that keeps the matching accounts and their ancestors.</param>
public sealed record GetLedgerAccountTreeQuery(
    LocaleCode Locale,
    string? TemplateCode = null,
    string? AccountType = null,
    bool? IsActive = null,
    string? Search = null) : IQuery<LedgerAccountTreeDto>;
