// <copyright file="ListRunsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TransferPricing;
using MediatR;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Handles <see cref="ListRunsQuery"/>.</summary>
/// <param name="runs">The runs.</param>
/// <param name="gridQuery">The grid.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListRunsQueryHandler(IRepository<TransferPricingRun> runs, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListRunsQuery, GridResult<RunDto>>
{
    private static readonly GridColumnMap<TransferPricingRun> Columns = new GridColumnMap<TransferPricingRun>()
        .Add("run_code", r => r.RunCode)
        .Add("period_start", r => r.PeriodStart)
        .Add("period_end", r => r.PeriodEnd)
        .Add("fiscal_year", r => r.FiscalYear)
        .Add("run_type", r => r.RunType)
        .Add("status", r => r.Status);

    /// <inheritdoc/>
    public Task<GridResult<RunDto>> Handle(ListRunsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<RunDto>> HandleCoreAsync(ListRunsQuery request, CancellationToken cancellationToken)
    {
        var query = runs.Query();
        if (request.Status is { } status)
        {
            query = query.Where(r => r.Status == status);
        }

        if (request.FiscalYear is { } year)
        {
            query = query.Where(r => r.FiscalYear == year);
        }

        if (request.RunType is { } type)
        {
            query = query.Where(r => r.RunType == type);
        }

        var result = await gridQuery.ExecuteAsync(
            query.OrderByDescending(r => r.PeriodEnd).ThenByDescending(r => r.RunCode),
            Columns,
            request.Grid,
            q => q,
            cancellationToken).ConfigureAwait(false);
        if (result.Page is not { } page)
        {
            return GridResult.FromValues<RunDto>(result.Values!);
        }

        // Mapped in memory: the JSON columns cannot be projected in the database.
        return GridResult.FromPage(new GridPagedResult<RunDto>(mapper.Map<IReadOnlyList<RunDto>>(page.Items), page.Total, page.CurrentPage, page.PerPage));
    }
}
