// <copyright file="GetMpsMatrixQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using AutoMapper;
using FatturaFacile.Application.MasterSchedule.Common;
using FatturaFacile.Application.MasterSchedule.Engine;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.MasterSchedule;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.MasterSchedule.Queries;

/// <summary>Handles <see cref="GetMpsMatrixQuery"/>.</summary>
/// <param name="store">The schedule reader.</param>
/// <param name="items">The items.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="workingDays">The calendar.</param>
/// <param name="rccp">The capacity reader.</param>
/// <param name="mapper">The mapper.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one read, injected.")]
public sealed class GetMpsMatrixQueryHandler(
    MpsStore store,
    IRepository<ManufacturingItem> items,
    IRepository<Warehouse> warehouses,
    MpsWorkingDays workingDays,
    MpsRccpReader rccp,
    IMapper mapper)
    : IRequestHandler<GetMpsMatrixQuery, MpsMatrixDto>
{
    /// <inheritdoc/>
    public Task<MpsMatrixDto> Handle(GetMpsMatrixQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private MpsScheduleDto Describe(MpsItemSchedule schedule, ManufacturingItem? item, Dictionary<Guid, string> names) =>
        mapper.Map<MpsScheduleDto>(schedule) with
        {
            WarehouseName = schedule.WarehouseId is { } id ? names.GetValueOrDefault(id) : null,
            ItemCode = item?.ItemCode,
            ItemName = item?.Name,
            Uom = item?.Uom,
        };

    private async Task<MpsMatrixDto> HandleCoreAsync(GetMpsMatrixQuery request, CancellationToken cancellationToken)
    {
        var horizon = await store.HorizonAsync(request.HorizonId, cancellationToken).ConfigureAwait(false);
        var schedules = await store.SchedulesAsync(horizon.Id, cancellationToken).ConfigureAwait(false);
        if (Guid.TryParse(request.WarehouseId, out var warehouseId))
        {
            schedules = [.. schedules.Where(s => s.WarehouseId == warehouseId)];
        }

        var itemIds = schedules.Select(s => s.MfgItemId).Distinct().ToList();
        var byId = (await items.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        var needle = request.Search?.Trim();
        if (!string.IsNullOrEmpty(needle))
        {
            var matches = schedules.Where(s => byId.TryGetValue(s.MfgItemId, out var item)
                && (item.ItemCode.Contains(needle, StringComparison.OrdinalIgnoreCase) || item.Name.Contains(needle, StringComparison.OrdinalIgnoreCase)));
            schedules = [.. matches];
        }

        var warehouseIds = schedules.Where(s => s.WarehouseId != null).Select(s => s.WarehouseId!.Value).Distinct().ToList();
        var names = (await warehouses.ListAsync(w => warehouseIds.Contains(w.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(w => w.Id, w => w.Name);
        var buckets = await store.BucketsAsync(horizon.Id, cancellationToken).ConfigureAwait(false);
        var rows = schedules.Select(s =>
        {
            var item = byId.GetValueOrDefault(s.MfgItemId);
            var view = Describe(s, item, names);
            return new MpsRowDto(view, [.. buckets[s.Id].Select(mapper.Map<MpsBucketDto>)]);
        }).ToList();

        var periods = MpsBucketPlanner.Plan(horizon.HorizonStart, horizon.HorizonEnd, horizon.BucketGranularity);
        var days = await workingDays.CountAsync(horizon.WorkingCalendarId, periods, cancellationToken).ConfigureAwait(false);
        var columns = periods.Select(p => new MpsColumnDto(
            p.Index, p.Start, p.End, days[p.Index], MpsTimeFences.Classify(horizon.AnchorDate, p.Start, horizon.FrozenTimeFenceDays, horizon.SlushyTimeFenceDays))).ToList();
        var capacity = await rccp.ReadAsync(horizon, cancellationToken).ConfigureAwait(false);
        return new(mapper.Map<MpsHorizonDto>(horizon), columns, rows, capacity);
    }
}
