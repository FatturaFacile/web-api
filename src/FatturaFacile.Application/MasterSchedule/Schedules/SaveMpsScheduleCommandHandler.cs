// <copyright file="SaveMpsScheduleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using AutoMapper;
using FatturaFacile.Application.MasterSchedule.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.MasterSchedule;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.MasterSchedule.Schedules;

/// <summary>Handles <see cref="SaveMpsScheduleCommand"/>.</summary>
/// <param name="store">The schedule reader.</param>
/// <param name="schedules">The schedules.</param>
/// <param name="items">The items.</param>
/// <param name="sources">The stock reader.</param>
/// <param name="recalculator">The recalculation.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class SaveMpsScheduleCommandHandler(
    MpsStore store,
    IRepository<MpsItemSchedule> schedules,
    IRepository<ManufacturingItem> items,
    MpsItemSources sources,
    MpsRecalculator recalculator,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SaveMpsScheduleCommand, MpsScheduleDto>
{
    /// <inheritdoc/>
    public Task<MpsScheduleDto> Handle(SaveMpsScheduleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MpsScheduleDto> HandleCoreAsync(SaveMpsScheduleCommand request, CancellationToken cancellationToken)
    {
        var schedule = request.Id is { } id
            ? await store.ScheduleAsync(id, cancellationToken).ConfigureAwait(false)
            : new MpsItemSchedule { HorizonId = request.HorizonId.GetValueOrDefault() };
        var horizon = await store.HorizonAsync(schedule.HorizonId, cancellationToken).ConfigureAwait(false);
        var item = (await items.GetByIdAsync(request.MfgItemId!.Value, cancellationToken).ConfigureAwait(false))!;
        var fixedQty = request.FixedOrderQty ?? 0m;
        var eoq = request.EoqQty ?? 0m;
        if ((string.Equals(request.LotSizingPolicy, MpsVocabulary.FixedOrderQty, StringComparison.Ordinal) && fixedQty <= 0m)
            || (string.Equals(request.LotSizingPolicy, MpsVocabulary.EconomicOrderQty, StringComparison.Ordinal) && eoq <= 0m))
        {
            throw MpsErrors.LotQuantityRequired();
        }

        var self = schedule.Id;
        var horizonId = horizon.Id;
        var itemId = item.Id;
        var warehouseId = request.WarehouseId;
        var planned = await schedules.ListAsync(s => s.HorizonId == horizonId && s.MfgItemId == itemId && s.Id != self, cancellationToken).ConfigureAwait(false);
        if (planned.Any(s => s.WarehouseId == warehouseId))
        {
            throw MpsErrors.DuplicateItem();
        }

        schedule.MfgItemId = item.Id;
        schedule.ProductId = item.ProductId;
        schedule.WarehouseId = warehouseId;
        schedule.LotSizingPolicy = request.LotSizingPolicy!;
        schedule.FixedOrderQty = fixedQty;
        schedule.EoqQty = eoq;
        schedule.PeriodOrderBuckets = request.PeriodOrderBuckets ?? 1;
        schedule.MinimumOrderQty = request.MinimumOrderQty ?? 0m;
        schedule.OrderMultipleQty = request.OrderMultipleQty ?? 0m;
        schedule.LeadTimeDays = request.LeadTimeDays ?? 0;
        schedule.SafetyStockQty = request.SafetyStockQty ?? 0m;
        schedule.InitialOnHandQty = request.InitialOnHandQty ?? await sources.OnHandAsync(item, warehouseId, cancellationToken).ConfigureAwait(false);
        schedule.SalesQuotaSharePct = request.SalesQuotaSharePct ?? 0m;
        if (string.Equals(schedule.Status, MpsVocabulary.Validated, StringComparison.Ordinal))
        {
            schedule.Status = MpsVocabulary.Draft;
        }

        if (request.Id is null)
        {
            await schedules.AddAsync(schedule, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        _ = await recalculator.RecalculateAsync(horizon, cancellationToken).ConfigureAwait(false);
        return mapper.Map<MpsScheduleDto>(schedule);
    }
}
