// <copyright file="ListRecurringJournalsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// Handles <see cref="ListRecurringJournalsQuery"/>.
/// </summary>
/// <param name="templates">The recurring journal repository.</param>
/// <param name="gridQuery">The grid pipeline.</param>
public sealed class ListRecurringJournalsQueryHandler(IRepository<RecurringJournal> templates, IGridQuery gridQuery)
    : IRequestHandler<ListRecurringJournalsQuery, GridResult<RecurringJournalDto>>
{
    /// <summary>
    /// Gets the columns the grid can filter, sort and group by.
    /// </summary>
    public static GridColumnMap<RecurringJournal> Columns { get; } = new GridColumnMap<RecurringJournal>()
        .Add("id", t => t.Id)
        .Add("name", t => t.Name)
        .Add("frequency", t => t.Frequency)
        .Add("start_date", t => t.StartDate)
        .Add("end_date", t => t.EndDate)
        .Add("next_run_date", t => t.NextRunDate)
        .Add("last_run_date", t => t.LastRunDate)
        .Add("reverse_next_day", t => t.ReverseNextDay)
        .Add("status", t => t.Status)
        .Add("created_at", t => t.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<RecurringJournalDto>> Handle(ListRecurringJournalsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<RecurringJournalDto>> HandleCoreAsync(ListRecurringJournalsQuery request, CancellationToken cancellationToken)
    {
        var query = templates.Query();
        if (!string.IsNullOrEmpty(request.Status))
        {
            var status = request.Status;
            query = query.Where(t => t.Status == status);
        }

        var page = await gridQuery.ExecuteAsync(query.OrderBy(t => t.NextRunDate), Columns, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        return page.Map(t => RecurringJournalDto.From(t));
    }
}
