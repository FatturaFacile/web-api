// <copyright file="ListCurrencyFxRevaluationsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Currencies.Revaluations;

/// <summary>Handles <see cref="ListCurrencyFxRevaluationsQuery"/>.</summary>
/// <param name="revaluations">The revaluations.</param>
/// <param name="gridQuery">The grid executor.</param>
public sealed class ListCurrencyFxRevaluationsQueryHandler(IRepository<CurrencyFxRevaluation> revaluations, IGridQuery gridQuery)
    : IRequestHandler<ListCurrencyFxRevaluationsQuery, GridResult<CurrencyFxRevaluationDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<CurrencyFxRevaluationDto>> Handle(ListCurrencyFxRevaluationsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<CurrencyFxRevaluationDto>> HandleCoreAsync(ListCurrencyFxRevaluationsQuery request, CancellationToken cancellationToken)
    {
        var ordered = revaluations.Query().OrderByDescending(r => r.PeriodEnd).ThenByDescending(r => r.CreatedAt);
        var result = await gridQuery.ExecuteAsync(ordered, CurrencyFxRevaluationGridColumns.Map, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        return result.Map(r => CurrencyFxRevaluationDto.From(r, lines: null));
    }
}
