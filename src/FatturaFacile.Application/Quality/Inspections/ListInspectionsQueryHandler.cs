// <copyright file="ListInspectionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Inspections;

/// <summary>Handles <see cref="ListInspectionsQuery"/>.</summary>
/// <param name="book">The inspection book.</param>
/// <param name="inspections">The inspections.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListInspectionsQueryHandler(InspectionBook book, IRepository<QualityInspection> inspections, IGridQuery gridQuery) : IRequestHandler<ListInspectionsQuery, GridResult<InspectionDto>>
{
    /// <inheritdoc />
    public Task<GridResult<InspectionDto>> Handle(ListInspectionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<InspectionDto>> HandleCoreAsync(ListInspectionsQuery request, CancellationToken cancellationToken)
    {
        var query = inspections.Query();
        if (request.Status is { } status)
        {
            query = query.Where(x => x.Status == status);
        }

        if (request.Stage is { } stage)
        {
            query = query.Where(x => x.TriggerStage == stage);
        }

        if (request.Result is { } result)
        {
            query = query.Where(x => x.Result == result);
        }

        if (request.ProductId is { } productId)
        {
            query = query.Where(x => x.ProductId == productId);
        }

        if (request.LotId is { } lotId)
        {
            query = query.Where(x => x.LotId == lotId);
        }

        if (request.SourceType is { } sourceType)
        {
            query = query.Where(x => x.SourceType == sourceType);
        }

        if (request.SourceId is { } sourceId)
        {
            query = query.Where(x => x.SourceId == sourceId);
        }

        if (request.ControlPlanId is { } planId)
        {
            query = query.Where(x => x.ControlPlanId == planId);
        }

        var ordered = query
            .OrderBy(x => x.Status == QualityInspectionVocabulary.Pending ? 0 : x.Status == QualityInspectionVocabulary.InProgress ? 1 : 2)
            .ThenByDescending(x => x.Number);
        var page = await gridQuery.ExecuteAsync(ordered, InspectionListing.Columns, request.Grid, items => items, cancellationToken).ConfigureAwait(false);
        return page.Map(book.Describe);
    }
}
