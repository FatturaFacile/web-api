// <copyright file="ListCustomsRetrievalRunsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Customs.Assessments;

/// <summary>Handles <see cref="ListCustomsRetrievalRunsQuery"/>.</summary>
/// <param name="runs">The runs.</param>
/// <param name="presenter">The presentation.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListCustomsRetrievalRunsQueryHandler(IRepository<CustomsRetrievalRun> runs, CustomsAssessmentPresenter presenter, IGridQuery gridQuery)
    : IRequestHandler<ListCustomsRetrievalRunsQuery, GridResult<CustomsRetrievalRunDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<CustomsRetrievalRunDto>> Handle(ListCustomsRetrievalRunsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<CustomsRetrievalRunDto>> HandleCoreAsync(ListCustomsRetrievalRunsQuery request, CancellationToken cancellationToken)
    {
        var ordered = runs.Query().OrderByDescending(r => r.StartedAt).ThenByDescending(r => r.Id);
        var page = await gridQuery.ExecuteAsync(ordered, CustomsListings.RetrievalRuns, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        return page.Map(presenter.Present);
    }
}
