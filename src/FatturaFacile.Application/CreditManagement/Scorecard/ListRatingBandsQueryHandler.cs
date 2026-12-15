// <copyright file="ListRatingBandsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CreditManagement.Scorecard;

/// <summary>Handles <see cref="ListRatingBandsQuery"/>.</summary>
/// <param name="bands">The bands.</param>
/// <param name="gridQuery">The grid executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListRatingBandsQueryHandler(IRepository<CreditRatingBand> bands, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListRatingBandsQuery, GridResult<RatingBandDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<RatingBandDto>> Handle(ListRatingBandsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<RatingBandDto>> HandleCoreAsync(ListRatingBandsQuery request, CancellationToken cancellationToken)
    {
        var source = bands.Query().OrderBy(b => (double)b.MinScore).ThenBy(b => b.Code);
        var result = await gridQuery.ExecuteAsync(source, RatingBandGridColumns.Map, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<RatingBandDto>(values);
        }

        var page = result.Page!;
        var items = mapper.Map<List<RatingBandDto>>(page.Items);
        return GridResult.FromPage(new GridPagedResult<RatingBandDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
