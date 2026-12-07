// <copyright file="ListReconciliationTransactionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Banking.Statements;

/// <summary>
/// Handles <see cref="ListReconciliationTransactionsQuery"/>: a page of the statement lines, newest booking first.
/// </summary>
/// <param name="lines">The line repository.</param>
/// <param name="pager">The pager.</param>
public sealed class ListReconciliationTransactionsQueryHandler(IRepository<BankStatementLine> lines, ReconciliationLinePager pager)
    : IRequestHandler<ListReconciliationTransactionsQuery, GridPagedResult<BankStatementLineDto>>
{
    /// <inheritdoc/>
    public Task<GridPagedResult<BankStatementLineDto>> Handle(ListReconciliationTransactionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var query = ReconciliationLinePager.Filter(lines.Query(), request);
        if (string.Equals(request.Status, BankingVocabulary.WorklistMatched, StringComparison.Ordinal))
        {
            query = query.Where(static l => l.Reconciled);
        }
        else if (!string.Equals(request.Status, BankingVocabulary.WorklistAll, StringComparison.Ordinal))
        {
            query = query.Where(static l => !l.Reconciled);
        }

        return pager.PageAsync(query, request, cancellationToken);
    }
}
