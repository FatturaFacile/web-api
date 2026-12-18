// <copyright file="ListTimeClosingsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>Handles <see cref="ListTimeClosingsQuery"/>.</summary>
/// <param name="closings">The closings.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListTimeClosingsQueryHandler(IRepository<TimePeriodClosing> closings, IGridQuery gridQuery, IMapper mapper) : IRequestHandler<ListTimeClosingsQuery, GridResult<TimeClosingDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<TimeClosingDto>> Handle(ListTimeClosingsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<TimeClosingDto>> HandleCoreAsync(ListTimeClosingsQuery request, CancellationToken cancellationToken)
    {
        var query = closings.Query();
        if (request.Year is { } year and > 0)
        {
            query = query.Where(x => x.Year == year);
        }

        var result = await gridQuery.ExecuteAsync(query.OrderByDescending(x => x.Year).ThenByDescending(x => x.Month), OvertimeRuleListing.Closings, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<TimeClosingDto>);
    }
}
