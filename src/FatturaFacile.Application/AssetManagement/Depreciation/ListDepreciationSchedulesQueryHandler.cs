// <copyright file="ListDepreciationSchedulesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AssetManagement.Depreciation;

/// <summary>Handles <see cref="ListDepreciationSchedulesQuery"/> (Laravel "DepreciationController::assetSchedules").</summary>
/// <param name="assets">The assets.</param>
/// <param name="schedules">The depreciation schedules.</param>
/// <param name="gridQuery">The grid executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListDepreciationSchedulesQueryHandler(IRepository<ManagedAsset> assets, IRepository<DepreciationSchedule> schedules, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListDepreciationSchedulesQuery, GridResult<DepreciationScheduleDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<DepreciationScheduleDto>> Handle(ListDepreciationSchedulesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<DepreciationScheduleDto>> HandleCoreAsync(ListDepreciationSchedulesQuery request, CancellationToken cancellationToken)
    {
        if (!await assets.AnyAsync(a => a.Id == request.AssetId, cancellationToken).ConfigureAwait(false))
        {
            throw AssetManagementErrors.AssetNotFound();
        }

        var source = schedules.Query().Where(s => s.AssetId == request.AssetId);
        if (!string.IsNullOrWhiteSpace(request.LedgerType))
        {
            var ledger = AssetLedgers.Normalize(request.LedgerType);
            source = source.Where(s => s.LedgerType == ledger);
        }

        var result = await gridQuery.ExecuteAsync(source.OrderBy(s => s.LedgerType).ThenBy(s => s.PeriodCode), DepreciationScheduleColumns.Map, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<DepreciationScheduleDto>(values);
        }

        var page = result.Page!;
        return GridResult.FromPage(new GridPagedResult<DepreciationScheduleDto>([.. page.Items.Select(mapper.Map<DepreciationScheduleDto>)], page.Total, page.CurrentPage, page.PerPage));
    }
}
