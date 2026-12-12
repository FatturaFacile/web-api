// <copyright file="ListForecastScenariosQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.Forecasts;

/// <summary>
/// Handles <see cref="ListForecastScenariosQuery"/>.
/// </summary>
/// <param name="scenarios">The scenarios.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListForecastScenariosQueryHandler(IRepository<ForecastScenario> scenarios, IGridQuery gridQuery)
    : IRequestHandler<ListForecastScenariosQuery, GridResult<ForecastScenarioDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<ForecastScenarioDto>> Handle(ListForecastScenariosQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<ForecastScenarioDto>> HandleCoreAsync(ListForecastScenariosQuery request, CancellationToken cancellationToken)
    {
        var source = scenarios.Query().OrderBy(s => s.Code).ThenBy(s => s.Id);
        var result = await gridQuery.ExecuteAsync(source, ForecastGridColumns.Scenarios, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<ForecastScenarioDto>(values);
        }

        var page = result.Page!;
        var items = page.Items.Select(ForecastPresenter.Present).ToList();
        return GridResult.FromPage(new GridPagedResult<ForecastScenarioDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
