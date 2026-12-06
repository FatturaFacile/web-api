// <copyright file="ListAccrualsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Accruals;

/// <summary>
/// Handles <see cref="ListAccrualsQuery"/>.
/// </summary>
/// <param name="accruals">The accrual repository.</param>
/// <param name="entries">The journal repository.</param>
/// <param name="gridQuery">The grid pipeline.</param>
public sealed class ListAccrualsQueryHandler(IRepository<Accrual> accruals, IRepository<JournalEntry> entries, IGridQuery gridQuery)
    : IRequestHandler<ListAccrualsQuery, GridResult<AccrualDto>>
{
    /// <summary>
    /// Gets the columns the grid can filter, sort and group by.
    /// </summary>
    public static GridColumnMap<Accrual> Columns { get; } = new GridColumnMap<Accrual>()
        .Add("id", a => a.Id)
        .Add("fiscal_year_id", a => a.FiscalYearId)
        .Add("accrual_type", a => a.AccrualType)
        .Add("source_type", a => a.SourceType)
        .Add("description", a => a.Description)
        .Add("coverage_start", a => a.CoverageStart)
        .Add("coverage_end", a => a.CoverageEnd)
        .Add("cutoff_date", a => a.CutoffDate)
        .Add("amount", a => a.Amount)
        .Add("status", a => a.Status)
        .Add("created_at", a => a.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<AccrualDto>> Handle(ListAccrualsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<AccrualDto>> HandleCoreAsync(ListAccrualsQuery request, CancellationToken cancellationToken)
    {
        var query = accruals.Query();
        if (!string.IsNullOrEmpty(request.AccrualType))
        {
            var type = request.AccrualType;
            query = query.Where(a => a.AccrualType == type);
        }

        if (request.CutoffDate is { } cutoff)
        {
            query = query.Where(a => a.CutoffDate == cutoff);
        }

        var page = await gridQuery.ExecuteAsync(query.OrderByDescending(a => a.CutoffDate).ThenByDescending(a => a.CreatedAt), Columns, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        var ids = (page.Page?.Items ?? []).Select(a => a.JournalEntryId).OfType<Guid>().Distinct().ToList();
        var loaded = ids.Count == 0 ? [] : await entries.ListAsync(e => ids.Contains(e.Id), cancellationToken).ConfigureAwait(false);
        var byId = loaded.ToDictionary(e => e.Id);
        return page.Map(a => AccrualDto.From(a, a.JournalEntryId is { } id ? byId.GetValueOrDefault(id) : null));
    }
}
