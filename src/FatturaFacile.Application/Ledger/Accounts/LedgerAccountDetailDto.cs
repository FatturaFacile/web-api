// <copyright file="LedgerAccountDetailDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Accounts;

/// <summary>
/// An account with its mappings, the breadcrumbs of its ancestors and whether it carries postings.
/// </summary>
/// <param name="Account">The account, with its outgoing and incoming mappings.</param>
/// <param name="Breadcrumbs">The path from the root account down to this account.</param>
/// <param name="HasPostings">Whether the journal posts to the account.</param>
public sealed record LedgerAccountDetailDto(LedgerAccountDto Account, IReadOnlyList<LedgerBreadcrumbDto> Breadcrumbs, bool HasPostings);
