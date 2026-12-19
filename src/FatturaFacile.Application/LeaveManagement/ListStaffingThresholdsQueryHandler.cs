// <copyright file="ListStaffingThresholdsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.LeaveManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Handles <see cref="ListStaffingThresholdsQuery"/>.</summary>
/// <param name="thresholds">The staffing thresholds.</param>
/// <param name="departments">The departments.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListStaffingThresholdsQueryHandler(IRepository<LmStaffingThreshold> thresholds, IRepository<Department> departments, IGridQuery gridQuery)
    : IRequestHandler<ListStaffingThresholdsQuery, GridResult<LmStaffingThresholdDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<LmStaffingThresholdDto>> Handle(ListStaffingThresholdsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<LmStaffingThresholdDto>> HandleCoreAsync(ListStaffingThresholdsQuery request, CancellationToken cancellationToken)
    {
        var ordered = thresholds.Query().OrderBy(x => x.DepartmentId).ThenBy(x => x.Id);
        var result = await gridQuery.ExecuteAsync(ordered, LmListing.Thresholds, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        Guid[] ids = [.. (result.Page?.Items ?? []).Select(x => x.DepartmentId).Distinct()];
        var named = (await departments.ListAsync(x => ids.Contains(x.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id);
        return result.Map(x => LmViews.Threshold(x, named.GetValueOrDefault(x.DepartmentId)));
    }
}
