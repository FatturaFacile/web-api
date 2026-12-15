// <copyright file="ListScoresQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CreditManagement.Scoring;

/// <summary>Handles <see cref="ListScoresQuery"/>.</summary>
/// <param name="scores">The scores.</param>
/// <param name="source">The customer reader.</param>
/// <param name="gridQuery">The grid executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListScoresQueryHandler(IRepository<CreditScore> scores, CustomerScoringSource source, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListScoresQuery, GridResult<ScoreDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<ScoreDto>> Handle(ListScoresQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<ScoreDto>> HandleCoreAsync(ListScoresQuery request, CancellationToken cancellationToken)
    {
        var query = scores.Query();
        if (request.CustomerId is { Length: > 0 } wanted)
        {
            // A filter value that is not an identifier matches nothing.
            var customer = Guid.TryParse(wanted, out var parsed) ? parsed : Guid.Empty;
            query = query.Where(s => s.CustomerId == customer);
        }

        var ordered = query.OrderByDescending(s => s.ScoredOn).ThenByDescending(s => s.CreatedAt).ThenByDescending(s => s.Id);
        var result = await gridQuery.ExecuteAsync(ordered, ScoreGridColumns.Map, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<ScoreDto>(values);
        }

        var page = result.Page!;
        var items = mapper.Map<List<ScoreDto>>(page.Items);
        var names = await source.NamesAsync([.. items.Select(i => i.CustomerId)], cancellationToken).ConfigureAwait(false);
        var named = items.ConvertAll(i => i with { CustomerName = names.GetValueOrDefault(i.CustomerId) });
        return GridResult.FromPage(new GridPagedResult<ScoreDto>(named, page.Total, page.CurrentPage, page.PerPage));
    }
}
