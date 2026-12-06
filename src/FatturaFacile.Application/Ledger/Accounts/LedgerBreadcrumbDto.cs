// <copyright file="LedgerBreadcrumbDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Accounts;

/// <summary>
/// An ancestor of an account in the hierarchy breadcrumbs.
/// </summary>
/// <param name="Id">The account identifier.</param>
/// <param name="AccountCode">The account code.</param>
/// <param name="AccountName">The account title.</param>
public sealed record LedgerBreadcrumbDto(Guid Id, string AccountCode, string AccountName);
