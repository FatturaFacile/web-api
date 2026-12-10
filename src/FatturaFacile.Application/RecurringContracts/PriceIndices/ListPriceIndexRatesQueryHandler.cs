// <copyright file="ListPriceIndexRatesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.RecurringContracts;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.RecurringContracts.PriceIndices;

/// <summary>
/// Handles <see cref="ListPriceIndexRatesQuery"/>.
/// </summary>
/// <param name="rates">The rates.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListPriceIndexRatesQueryHandler(
    IRepository<PriceIndexRate> rates,
    IGridQuery gridQuery) : IRequestHandler<ListPriceIndexRatesQuery, GridResult<PriceIndexRateDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<PriceIndexRateDto>> Handle(ListPriceIndexRatesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<PriceIndexRateDto>> HandleCoreAsync(ListPriceIndexRatesQuery request, CancellationToken cancellationToken)
    {
        var source = rates.Query();
        if (!string.IsNullOrWhiteSpace(request.IndexType))
        {
            var type = request.IndexType;
            source = source.Where(r => r.IndexType == type);
        }

        if (!string.IsNullOrWhiteSpace(request.Period))
        {
            var period = request.Period;
            source = source.Where(r => r.Period == period);
        }

        var result = await gridQuery.ExecuteAsync(source.OrderByDescending(r => r.Period), PriceIndexRateGridColumns.Map, request.Grid, query => query, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<PriceIndexRateDto>(values);
        }

        var page = result.Page!;
        return GridResult.FromPage(new GridPagedResult<PriceIndexRateDto>([.. page.Items.Select(PriceIndexRatePresenter.Present)], page.Total, page.CurrentPage, page.PerPage));
    }
}
