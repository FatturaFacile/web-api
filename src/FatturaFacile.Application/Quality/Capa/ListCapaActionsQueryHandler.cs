// <copyright file="ListCapaActionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Capa;

/// <summary>Handles <see cref="ListCapaActionsQuery"/>.</summary>
/// <param name="records">The non-conformities.</param>
/// <param name="actions">The actions.</param>
/// <param name="gridQuery">The grid executor.</param>
public sealed class ListCapaActionsQueryHandler(NonconformityBook records, IRepository<QualityCapaAction> actions, IGridQuery gridQuery)
    : IRequestHandler<ListCapaActionsQuery, GridResult<CapaActionDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<CapaActionDto>> Handle(ListCapaActionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<CapaActionDto>> HandleCoreAsync(ListCapaActionsQuery request, CancellationToken cancellationToken)
    {
        var today = await records.TodayAsync(cancellationToken).ConfigureAwait(false);
        var ordered = CapaSelection.Apply(actions.Query(), request.Filters, today)
            .OrderBy(a => a.DueDate)
            .ThenBy(a => a.Number);
        var result = await gridQuery.ExecuteAsync(ordered, CapaListing.Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(a => records.Describe(a, today));
    }
}
