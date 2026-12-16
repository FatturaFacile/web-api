// <copyright file="ListDunningStrategiesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CreditManagement.Dunning;

/// <summary>Handles <see cref="ListDunningStrategiesQuery"/>.</summary>
/// <param name="strategies">The strategies.</param>
/// <param name="gridQuery">The grid executor.</param>
/// <param name="presenter">The answer builder.</param>
public sealed class ListDunningStrategiesQueryHandler(IRepository<CreditDunningStrategy> strategies, IGridQuery gridQuery, DunningStrategyPresenter presenter)
    : IRequestHandler<ListDunningStrategiesQuery, GridResult<DunningStrategyDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<DunningStrategyDto>> Handle(ListDunningStrategiesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<DunningStrategyDto>> HandleCoreAsync(ListDunningStrategiesQuery request, CancellationToken cancellationToken)
    {
        var ordered = strategies.Query().OrderByDescending(s => s.IsDefault).ThenBy(s => s.Name).ThenBy(s => s.Id);
        var result = await gridQuery.ExecuteAsync(ordered, DunningStrategyGridColumns.Map, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<DunningStrategyDto>(values);
        }

        var page = result.Page!;
        var items = await presenter.PresentManyAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<DunningStrategyDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
