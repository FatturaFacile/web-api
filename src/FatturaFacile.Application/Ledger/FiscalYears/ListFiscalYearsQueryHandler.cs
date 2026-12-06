// <copyright file="ListFiscalYearsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.FiscalYears;

/// <summary>
/// Handles <see cref="ListFiscalYearsQuery"/>.
/// </summary>
/// <param name="years">The fiscal year repository.</param>
/// <param name="periods">The fiscal period repository.</param>
/// <param name="gridQuery">The grid executor.</param>
public sealed class ListFiscalYearsQueryHandler(IRepository<FiscalYear> years, IRepository<FiscalPeriod> periods, IGridQuery gridQuery)
    : IRequestHandler<ListFiscalYearsQuery, GridResult<FiscalYearDto>>
{
    /// <summary>
    /// Gets the columns the grid can sort, filter and group by.
    /// </summary>
    public static GridColumnMap<FiscalYear> Columns { get; } = new GridColumnMap<FiscalYear>()
        .Add("id", y => y.Id)
        .Add("year_code", y => y.YearCode)
        .Add("start_date", y => y.StartDate)
        .Add("end_date", y => y.EndDate)
        .Add("status", y => y.Status)
        .Add("is_locked", y => y.IsLocked)
        .Add("closed_at", y => y.ClosedAt)
        .Add("created_at", y => y.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<FiscalYearDto>> Handle(ListFiscalYearsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<FiscalYearDto>> HandleCoreAsync(ListFiscalYearsQuery request, CancellationToken cancellationToken)
    {
        var page = await gridQuery.ExecuteAsync(years.Query().OrderByDescending(y => y.YearCode), Columns, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        IReadOnlyCollection<Guid> ids = [.. (page.Page?.Items ?? []).Select(y => y.Id)];
        var loaded = ids.Count == 0 ? [] : await periods.ListAsync(p => ids.Contains(p.FiscalYearId), cancellationToken).ConfigureAwait(false);
        var byYear = loaded.ToLookup(p => p.FiscalYearId);
        return page.Map(y => FiscalYearDto.From(y, byYear[y.Id]));
    }
}
