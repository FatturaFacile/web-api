// <copyright file="ListOptOutsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.AiGovernance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AiGovernance.OptOuts;

/// <summary>
/// Handles <see cref="ListOptOutsQuery"/>.
/// </summary>
/// <param name="optOuts">The objections.</param>
/// <param name="gridQuery">The grid executor.</param>
public sealed class ListOptOutsQueryHandler(IRepository<AiOptOut> optOuts, IGridQuery gridQuery)
    : IRequestHandler<ListOptOutsQuery, GridResult<OptOutDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<OptOutDto>> Handle(ListOptOutsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<OptOutDto>> HandleCoreAsync(ListOptOutsQuery request, CancellationToken cancellationToken)
    {
        var selection = request.Filter.Apply(optOuts.Query()).OrderByDescending(o => o.OptedOutAt);
        var result = await gridQuery.ExecuteAsync(selection, OptOutListing.Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(OptOutDto.From);
    }
}
