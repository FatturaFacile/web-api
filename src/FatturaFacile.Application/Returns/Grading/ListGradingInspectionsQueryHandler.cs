// <copyright file="ListGradingInspectionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;
using MediatR;

namespace FatturaFacile.Application.Returns.Grading;

/// <summary>
/// Handles <see cref="ListGradingInspectionsQuery"/>: the grading inspections of the company, the latest first.
/// </summary>
/// <param name="inspections">The grading inspections.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="assembler">The assembler of the views.</param>
public sealed class ListGradingInspectionsQueryHandler(IRepository<ReturnGradingInspection> inspections, IGridQuery gridQuery, GradingAssembler assembler)
    : IRequestHandler<ListGradingInspectionsQuery, GridResult<ReturnGradingInspectionDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<ReturnGradingInspectionDto>> Handle(ListGradingInspectionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<ReturnGradingInspectionDto>> HandleCoreAsync(ListGradingInspectionsQuery request, CancellationToken cancellationToken)
    {
        var source = inspections.Query();
        if (!string.IsNullOrWhiteSpace(request.Grade))
        {
            var grade = request.Grade.Trim();
            source = source.Where(i => i.Grade == grade);
        }

        var ordered = source.OrderByDescending(i => i.InspectedAt).ThenByDescending(i => i.InspectionNumber).ThenBy(i => i.Id);
        var result = await gridQuery.ExecuteAsync(ordered, GradingGridColumns.Inspections, request.Grid, query => query, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<ReturnGradingInspectionDto>(values);
        }

        var page = result.Page!;
        var built = await assembler.BuildInspectionsAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<ReturnGradingInspectionDto>([.. built], page.Total, page.CurrentPage, page.PerPage));
    }
}
