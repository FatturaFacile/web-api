// <copyright file="CycleCountPlanRunner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Counts;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.CountPlans;

/// <summary>
/// Runs a cycle count plan (the legacy "CycleCountPlanService::run"): opens a count session for the active items of the plan's ABC
/// class (every item when it has none) that have stock in its warehouse, linked to the plan, and schedules the next run
/// "interval_days" later. A plan whose previous session is still open is not run again: counts of the same items must not overlap.
/// </summary>
/// <param name="plans">The cycle count plans.</param>
/// <param name="sessions">The count sessions.</param>
/// <param name="items">The stock items.</param>
/// <param name="quants">The stock quants.</param>
/// <param name="locator">The bin locator.</param>
/// <param name="mediator">The mediator that opens the session.</param>
/// <param name="clock">The clock.</param>
public sealed class CycleCountPlanRunner(
    IRepository<CycleCountPlan> plans,
    IRepository<InventoryCountSession> sessions,
    IRepository<StockItem> items,
    IRepository<StockQuant> quants,
    BinLocator locator,
    ISender mediator,
    IDateTimeProvider clock)
{
    /// <summary>
    /// Opens the count session of a plan and schedules its next run.
    /// </summary>
    /// <param name="plan">The plan.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The session that was opened.</returns>
    public Task<InventoryCountSessionDto> RunAsync(CycleCountPlan plan, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(plan);
        return RunCoreAsync(plan, cancellationToken);
    }

    /// <summary>
    /// Runs a plan unless a business rule keeps it from running (inactive, previous count still open, nothing in scope).
    /// </summary>
    /// <param name="plan">The plan.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when a session was opened.</returns>
    public async Task<bool> TryRunAsync(CycleCountPlan plan, CancellationToken cancellationToken)
    {
        try
        {
            _ = await RunAsync(plan, cancellationToken).ConfigureAwait(false);
            return true;
        }
        catch (BusinessRuleViolationException)
        {
            return false;
        }
    }

    private static string NotesOf(CycleCountPlan plan) =>
        "Cycle count plan " + plan.Name + (plan.AbcClass is null ? string.Empty : string.Format(CultureInfo.InvariantCulture, " (class {0})", plan.AbcClass));

    private async Task<IReadOnlyList<Guid>> ItemsInScopeAsync(CycleCountPlan plan, CancellationToken cancellationToken)
    {
        var bins = (await locator.BinIdsOfWarehouseAsync(plan.WarehouseId, cancellationToken).ConfigureAwait(false)).ToHashSet();
        var stocked = (await quants.ListAsync(q => bins.Contains(q.WarehouseBinId), cancellationToken).ConfigureAwait(false)).Select(q => q.StockItemId).Distinct().ToArray();
        var abcClass = plan.AbcClass;
        var found = stocked.Length == 0
            ? []
            : await items.ListAsync(i => stocked.Contains(i.Id) && i.IsActive && (abcClass == null || i.AbcClass == abcClass), cancellationToken).ConfigureAwait(false);
        return [.. found.Select(i => i.Id).Order()];
    }

    private async Task<InventoryCountSessionDto> RunCoreAsync(CycleCountPlan plan, CancellationToken cancellationToken)
    {
        if (!plan.IsActive)
        {
            throw InventoryErrors.InactivePlan();
        }

        var open = (await sessions.ListAsync(s => s.CycleCountPlanId == plan.Id && (s.Status == InventoryCountSession.InProgress || s.Status == InventoryCountSession.PendingApproval), cancellationToken).ConfigureAwait(false))
            .OrderBy(s => s.SessionNumber, StringComparer.Ordinal)
            .FirstOrDefault();
        if (open is not null)
        {
            throw InventoryErrors.PlanCountStillOpen(open.SessionNumber);
        }

        var itemIds = await ItemsInScopeAsync(plan, cancellationToken).ConfigureAwait(false);
        if (itemIds.Count == 0)
        {
            throw InventoryErrors.NothingInScope();
        }

        var now = clock.UtcNow;
        var session = await mediator.Send(
            new CreateInventoryCountCommand
            {
                WarehouseId = new Optional<Guid?>(plan.WarehouseId),
                CountType = new Optional<string?>("cycle_count_abc"),
                ScheduledDate = new Optional<DateTime?>(now.Date),
                Notes = new Optional<string?>(NotesOf(plan)),
                WarehouseZoneId = new Optional<Guid?>(plan.WarehouseZoneId),
                FreezesStock = new Optional<bool?>(plan.FreezesStock),
                StockItemIds = new Optional<IReadOnlyList<Guid>?>(itemIds),
                CycleCountPlanId = new Optional<Guid?>(plan.Id),
            },
            cancellationToken).ConfigureAwait(false);
        plan.RecordRun(now, DateOnly.FromDateTime(now).AddDays(plan.IntervalDays));
        plans.Update(plan);
        return session;
    }
}
