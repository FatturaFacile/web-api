// <copyright file="ListSupplierEvaluationsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.Suppliers;

/// <summary>
/// Handles <see cref="ListSupplierEvaluationsQuery"/> (Laravel "SupplierEvaluationController::index").
/// </summary>
/// <param name="evaluations">The evaluations.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListSupplierEvaluationsQueryHandler(IRepository<SupplierEvaluation> evaluations, IGridQuery gridQuery)
    : IRequestHandler<ListSupplierEvaluationsQuery, GridResult<SupplierEvaluationDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<SupplierEvaluationDto>> Handle(ListSupplierEvaluationsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<SupplierEvaluationDto>> HandleCoreAsync(ListSupplierEvaluationsQuery request, CancellationToken cancellationToken)
    {
        var query = evaluations.Query();
        if (request.SupplierId is { } supplierId)
        {
            query = query.Where(e => e.SupplierId == supplierId);
        }

        var ordered = query.OrderByDescending(e => e.EvaluationPeriodEnd).ThenBy(e => e.Id);
        var page = await gridQuery.ExecuteAsync(ordered, SupplierEvaluationListing.Columns, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        return page.Map(SupplierEvaluationPresenter.Map);
    }
}
