// <copyright file="ListReconciliationTransactionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Banking.Statements;

/// <summary>
/// Lists the statement lines to reconcile ("GET /api/v1/banking/reconciliation/transactions", Laravel
/// "ReconciliationTransactionsRequest"): the open lines unless "status" asks for the matched ones or for all.
/// </summary>
/// <param name="Status">The status filter: "unmatched" (default), "matched" or "all".</param>
/// <param name="Direction">The direction filter: "credit" or "debit".</param>
/// <param name="StatementId">The statement filter.</param>
/// <param name="Search">The text searched in the description, the references and the counterpart.</param>
/// <param name="Page">The 1-based page.</param>
/// <param name="PerPage">The page size, 5 to 100 (default 25).</param>
public sealed record ListReconciliationTransactionsQuery(
    string? Status = null,
    string? Direction = null,
    string? StatementId = null,
    string? Search = null,
    string? Page = null,
    string? PerPage = null)
    : IQuery<GridPagedResult<BankStatementLineDto>>, IReconciliationLineFilters;
