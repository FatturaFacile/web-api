// <copyright file="ListScorecardFactorsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CreditManagement.Scorecard;

/// <summary>Handles <see cref="ListScorecardFactorsQuery"/>.</summary>
/// <param name="factors">The factors.</param>
/// <param name="gridQuery">The grid executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListScorecardFactorsQueryHandler(IRepository<CreditScorecardFactor> factors, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListScorecardFactorsQuery, GridResult<ScorecardFactorDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<ScorecardFactorDto>> Handle(ListScorecardFactorsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<ScorecardFactorDto>> HandleCoreAsync(ListScorecardFactorsQuery request, CancellationToken cancellationToken)
    {
        var source = factors.Query().OrderBy(f => f.SortOrder).ThenBy(f => f.Code);
        var result = await gridQuery.ExecuteAsync(source, ScorecardFactorGridColumns.Map, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<ScorecardFactorDto>(values);
        }

        var page = result.Page!;
        var items = mapper.Map<List<ScorecardFactorDto>>(page.Items);
        return GridResult.FromPage(new GridPagedResult<ScorecardFactorDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
