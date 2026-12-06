// <copyright file="ListReconciliationsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Reconciliations;

/// <summary>
/// Handles <see cref="ListReconciliationsQuery"/>.
/// </summary>
/// <param name="runs">The run repository.</param>
/// <param name="gridQuery">The grid pipeline.</param>
public sealed class ListReconciliationsQueryHandler(IRepository<ReconciliationRun> runs, IGridQuery gridQuery)
    : IRequestHandler<ListReconciliationsQuery, GridResult<ReconciliationRunDto>>
{
    /// <summary>
    /// Gets the columns the grid can filter, sort and group by.
    /// </summary>
    public static GridColumnMap<ReconciliationRun> Columns { get; } = new GridColumnMap<ReconciliationRun>()
        .Add("id", r => r.Id)
        .Add("reconciliation_type", r => r.ReconciliationType)
        .Add("period_id", r => r.PeriodId)
        .Add("account_id", r => r.AccountId)
        .Add("status", r => r.Status)
        .Add("gl_balance", r => r.GlBalance)
        .Add("subledger_balance", r => r.SubledgerBalance)
        .Add("variance_amount", r => r.VarianceAmount)
        .Add("reconciled_at", r => r.ReconciledAt);

    /// <inheritdoc/>
    public Task<GridResult<ReconciliationRunDto>> Handle(ListReconciliationsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<ReconciliationRunDto>> HandleCoreAsync(ListReconciliationsQuery request, CancellationToken cancellationToken)
    {
        var page = await gridQuery.ExecuteAsync(runs.Query().OrderByDescending(r => r.ReconciledAt), Columns, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        return page.Map(ReconciliationRunDto.From);
    }
}
