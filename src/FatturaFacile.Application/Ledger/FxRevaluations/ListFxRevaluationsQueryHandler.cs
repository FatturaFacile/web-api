// <copyright file="ListFxRevaluationsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.FxRevaluations;

/// <summary>
/// Handles <see cref="ListFxRevaluationsQuery"/>.
/// </summary>
/// <param name="revaluations">The revaluation repository.</param>
/// <param name="gridQuery">The grid pipeline.</param>
public sealed class ListFxRevaluationsQueryHandler(IRepository<FxRevaluation> revaluations, IGridQuery gridQuery)
    : IRequestHandler<ListFxRevaluationsQuery, GridResult<FxRevaluationDto>>
{
    /// <summary>
    /// Gets the columns the grid can filter, sort and group by.
    /// </summary>
    public static GridColumnMap<FxRevaluation> Columns { get; } = new GridColumnMap<FxRevaluation>()
        .Add("id", r => r.Id)
        .Add("revaluation_date", r => r.RevaluationDate)
        .Add("side", r => r.Side)
        .Add("currency", r => r.Currency)
        .Add("account_id", r => r.AccountId)
        .Add("difference", r => r.Difference)
        .Add("journal_entry_id", r => r.JournalEntryId)
        .Add("imparity_deferred", r => r.ImparityDeferred)
        .Add("treatment_applied", r => r.TreatmentApplied);

    /// <inheritdoc/>
    public Task<GridResult<FxRevaluationDto>> Handle(ListFxRevaluationsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<FxRevaluationDto>> HandleCoreAsync(ListFxRevaluationsQuery request, CancellationToken cancellationToken)
    {
        var query = revaluations.Query();
        if (request.RevaluationDate is { } date)
        {
            query = query.Where(r => r.RevaluationDate == date);
        }

        var ordered = query.OrderByDescending(r => r.RevaluationDate).ThenBy(r => r.Side).ThenBy(r => r.Currency);
        var page = await gridQuery.ExecuteAsync(ordered, Columns, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        return page.Map(FxRevaluationDto.From);
    }
}
