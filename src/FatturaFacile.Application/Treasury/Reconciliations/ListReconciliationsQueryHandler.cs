// <copyright file="ListReconciliationsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.Reconciliations;

/// <summary>
/// Handles <see cref="ListReconciliationsQuery"/> (Laravel "BankReconciliationController::index").
/// </summary>
/// <param name="reconciliations">The reconciliations.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListReconciliationsQueryHandler(IRepository<BankReconciliation> reconciliations, IGridQuery gridQuery)
    : IRequestHandler<ListReconciliationsQuery, GridResult<BankReconciliationDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<BankReconciliationDto>> Handle(ListReconciliationsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<BankReconciliationDto>> HandleCoreAsync(ListReconciliationsQuery request, CancellationToken cancellationToken)
    {
        var source = reconciliations.Query().OrderByDescending(r => r.PeriodEndDate).ThenByDescending(r => r.Id);
        var result = await gridQuery.ExecuteAsync(source, BankReconciliationGridColumns.Map, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<BankReconciliationDto>(values);
        }

        var page = result.Page!;
        var items = page.Items.Select(ReconciliationPresenter.Present).ToList();
        return GridResult.FromPage(new GridPagedResult<BankReconciliationDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
