// <copyright file="ListCustomsAssessmentsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Customs.Assessments;

/// <summary>Handles <see cref="ListCustomsAssessmentsQuery"/>.</summary>
/// <param name="decisions">The decisions.</param>
/// <param name="presenter">The presentation.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListCustomsAssessmentsQueryHandler(IRepository<CustomsAssessmentDecision> decisions, CustomsAssessmentPresenter presenter, IGridQuery gridQuery)
    : IRequestHandler<ListCustomsAssessmentsQuery, GridResult<CustomsAssessmentDecisionDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<CustomsAssessmentDecisionDto>> Handle(ListCustomsAssessmentsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<CustomsAssessmentDecisionDto>> HandleCoreAsync(ListCustomsAssessmentsQuery request, CancellationToken cancellationToken)
    {
        var (mrn, type, direction, from, to) = (request.Mrn, request.DocumentType, request.Direction, request.DateFrom, request.DateTo);
        var query = decisions.Query();
        if (!string.IsNullOrWhiteSpace(mrn))
        {
            query = query.Where(d => d.Mrn.StartsWith(mrn));
        }

        if (!string.IsNullOrWhiteSpace(type))
        {
            query = query.Where(d => d.DocumentType == type);
        }

        if (!string.IsNullOrWhiteSpace(direction))
        {
            query = query.Where(d => d.Direction == direction);
        }

        if (from is { } first)
        {
            query = query.Where(d => d.DocumentDate >= first);
        }

        if (to is { } last)
        {
            query = query.Where(d => d.DocumentDate <= last);
        }

        var ordered = query.OrderByDescending(d => d.DocumentDate).ThenBy(d => d.Mrn).ThenBy(d => d.Id);
        var page = await gridQuery.ExecuteAsync(ordered, CustomsListings.Assessments, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        IReadOnlyCollection<Guid> ids = page.Page is null ? [] : [.. page.Page.Items.Select(d => d.Id)];
        var postings = await presenter.PostingsAsync(ids, cancellationToken).ConfigureAwait(false);
        return page.Map(d => presenter.Present(d, postings.GetValueOrDefault(d.Id)));
    }
}
