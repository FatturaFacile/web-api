// <copyright file="ListAllocationRunsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.IndustrialCosting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.IndustrialCosting.Runs;

/// <summary>Handles <see cref="ListAllocationRunsQuery"/>.</summary>
/// <param name="runs">The runs.</param>
/// <param name="gridQuery">The grid.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListAllocationRunsQueryHandler(IRepository<IndustrialAllocationRun> runs, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListAllocationRunsQuery, GridResult<AllocationRunDto>>
{
    private static readonly GridColumnMap<IndustrialAllocationRun> Columns = new GridColumnMap<IndustrialAllocationRun>()
        .Add("period_year", r => r.PeriodYear)
        .Add("period_month", r => r.PeriodMonth)
        .Add("accounting_standard", r => r.AccountingStandard)
        .Add("status", r => r.Status);

    /// <inheritdoc/>
    public Task<GridResult<AllocationRunDto>> Handle(ListAllocationRunsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<AllocationRunDto>> HandleCoreAsync(ListAllocationRunsQuery request, CancellationToken cancellationToken)
    {
        var selection = runs.Query();
        if (request.Year is { } year)
        {
            selection = selection.Where(r => r.PeriodYear == year);
        }

        if (request.Month is { } month)
        {
            selection = selection.Where(r => r.PeriodMonth == month);
        }

        if (!string.IsNullOrEmpty(request.Status))
        {
            selection = selection.Where(r => r.Status == request.Status);
        }

        // The identifiers are UUIDv7, so ordering by them is ordering by creation.
        var result = await gridQuery.ExecuteAsync(selection.OrderByDescending(r => r.Id), Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<AllocationRunDto>);
    }
}
