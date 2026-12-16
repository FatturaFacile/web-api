// <copyright file="ListBudgetActualVolumesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Budgeting.Actuals;

/// <summary>Handles <see cref="ListBudgetActualVolumesQuery"/>.</summary>
/// <param name="volumes">The volumes.</param>
/// <param name="gridQuery">The grid.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListBudgetActualVolumesQueryHandler(IRepository<BudgetActualVolume> volumes, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListBudgetActualVolumesQuery, GridResult<BudgetActualVolumeDto>>
{
    private static readonly GridColumnMap<BudgetActualVolume> Columns = new GridColumnMap<BudgetActualVolume>()
        .Add("month", v => v.Month)
        .Add("quantity", v => v.Quantity);

    /// <inheritdoc/>
    public Task<GridResult<BudgetActualVolumeDto>> Handle(ListBudgetActualVolumesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static Guid? Id(string? value) => string.IsNullOrEmpty(value) ? null : Guid.Parse(value, CultureInfo.InvariantCulture);

    private IQueryable<BudgetActualVolume> Filtered(BudgetActualVolumeFilter filter)
    {
        var selection = volumes.Query();
        if (Id(filter.AccountId) is { } account)
        {
            selection = selection.Where(v => v.AccountId == account);
        }

        if (Id(filter.CostCenterId) is { } center)
        {
            selection = selection.Where(v => v.CostCenterId == center);
        }

        if (Id(filter.ProjectId) is { } project)
        {
            selection = selection.Where(v => v.ProjectId == project);
        }

        var month = filter.Month;
        return string.IsNullOrEmpty(month) ? selection : selection.Where(v => v.Month == month);
    }

    private async Task<GridResult<BudgetActualVolumeDto>> HandleCoreAsync(ListBudgetActualVolumesQuery request, CancellationToken cancellationToken)
    {
        var selection = Filtered(request.Filter).OrderByDescending(v => v.Month).ThenBy(v => v.AccountId).ThenBy(v => v.Id);
        var result = await gridQuery.ExecuteAsync(selection, Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<BudgetActualVolumeDto>);
    }
}
