// <copyright file="ListReconciliationExceptionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Banking.Statements;

/// <summary>
/// Handles <see cref="ListReconciliationExceptionsQuery"/>: a page of the open lines, each with its exception code (a line that
/// the automatic run never classified is "unmatched").
/// </summary>
/// <param name="lines">The line repository.</param>
/// <param name="pager">The pager.</param>
public sealed class ListReconciliationExceptionsQueryHandler(IRepository<BankStatementLine> lines, ReconciliationLinePager pager)
    : IRequestHandler<ListReconciliationExceptionsQuery, GridPagedResult<BankStatementLineDto>>
{
    /// <inheritdoc/>
    public Task<GridPagedResult<BankStatementLineDto>> Handle(ListReconciliationExceptionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridPagedResult<BankStatementLineDto>> HandleCoreAsync(ListReconciliationExceptionsQuery request, CancellationToken cancellationToken)
    {
        var query = ReconciliationLinePager.Filter(lines.Query(), request).Where(static l => !l.Reconciled);
        if (request.Code is { } code)
        {
            query = string.Equals(code, BankingVocabulary.Unmatched, StringComparison.Ordinal)
                ? query.Where(static l => l.ExceptionCode == null || l.ExceptionCode == BankingVocabulary.Unmatched)
                : query.Where(l => l.ExceptionCode == code);
        }

        var page = await pager.PageAsync(query, request, cancellationToken).ConfigureAwait(false);
        return new GridPagedResult<BankStatementLineDto>(
            [.. page.Items.Select(static row => row with { ExceptionCode = row.ExceptionCode ?? BankingVocabulary.Unmatched })],
            page.Total,
            page.CurrentPage,
            page.PerPage);
    }
}
