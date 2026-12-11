// <copyright file="GenerateCycleCountPlansCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.CountPlans;

/// <summary>
/// Handles <see cref="GenerateCycleCountPlansCommand"/> (the legacy "CycleCountPlanService::generateAbcPlans"): class A is counted
/// monthly, B quarterly and C semi-annually unless the counting policy says otherwise. A plan that already exists keeps its next run
/// date unless its interval changed (then it is "last run + interval"); new plans are due at once.
/// </summary>
/// <param name="plans">The cycle count plans.</param>
/// <param name="policies">The counting policies.</param>
/// <param name="access">The manager check.</param>
/// <param name="clock">The clock.</param>
public sealed class GenerateCycleCountPlansCommandHandler(
    IRepository<CycleCountPlan> plans,
    IRepository<InventoryCountPolicy> policies,
    InventoryManagerAccess access,
    IDateTimeProvider clock)
    : IRequestHandler<GenerateCycleCountPlansCommand, IReadOnlyList<CycleCountPlanDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CycleCountPlanDto>> Handle(GenerateCycleCountPlansCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string NameOf(string abcClass) => "ABC class " + abcClass + " cycle count";

    private async Task<IReadOnlyList<CycleCountPlanDto>> HandleCoreAsync(GenerateCycleCountPlansCommand command, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var warehouseId = command.WarehouseId.Value!.Value;
        var zoneId = command.WarehouseZoneId.Value;
        var freezes = command.FreezesStock.Value ?? false;
        var policy = (await policies.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).FirstOrDefault() ?? new InventoryCountPolicy();
        var today = DateOnly.FromDateTime(clock.UtcNow);
        var generated = new List<CycleCountPlanDto>(CycleCountPlan.AbcClasses.Count);
        foreach (var abcClass in CycleCountPlan.AbcClasses)
        {
            var interval = policy.IntervalDaysFor(abcClass);
            var existing = (await plans.ListAsync(p => p.WarehouseId == warehouseId && p.AbcClass == abcClass && p.WarehouseZoneId == zoneId, cancellationToken).ConfigureAwait(false))
                .OrderBy(p => p.Id)
                .FirstOrDefault();
            if (existing is null)
            {
                var created = new CycleCountPlan(warehouseId, NameOf(abcClass), interval);
                created.Configure(zoneId, abcClass, freezes, isActive: true, today);
                await plans.AddAsync(created, cancellationToken).ConfigureAwait(false);
                generated.Add(CycleCountPlanDto.From(created));
                continue;
            }

            var changed = existing.IntervalDays != interval;
            var nextRun = changed && existing.LastRunAt is { } lastRun
                ? DateOnly.FromDateTime(lastRun).AddDays(interval)
                : existing.NextRunOn ?? today;
            existing.Revise(existing.WarehouseId, existing.Name, interval);
            existing.Configure(existing.WarehouseZoneId, existing.AbcClass, freezes, isActive: true, nextRun);
            plans.Update(existing);
            generated.Add(CycleCountPlanDto.From(existing));
        }

        return generated;
    }
}
