// <copyright file="GetCmmsPlanCalendarQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Cmms.Plans;

/// <summary>Handles <see cref="GetCmmsPlanCalendarQuery"/>.</summary>
/// <param name="book">The plan reader.</param>
/// <param name="evaluator">The plan evaluator.</param>
/// <param name="plans">The plans.</param>
/// <param name="orders">The work orders.</param>
/// <param name="readings">The meter readings.</param>
/// <param name="calendar">The company calendar.</param>
/// <param name="clock">The clock.</param>
public sealed class GetCmmsPlanCalendarQueryHandler(
    CmmsPlanBook book,
    CmmsPlanEvaluator evaluator,
    IRepository<MaintenancePlan> plans,
    IRepository<MaintenanceWorkOrder> orders,
    IRepository<AssetMeterReading> readings,
    ITenantCalendar calendar,
    IDateTimeProvider clock) : IRequestHandler<GetCmmsPlanCalendarQuery, IReadOnlyList<CmmsCalendarItemDto>>
{
    private const int UsageWindowDays = 30;
    private const int ProjectionLimitDays = 36_500;

    /// <inheritdoc/>
    public Task<IReadOnlyList<CmmsCalendarItemDto>> Handle(GetCmmsPlanCalendarQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string StateOf(bool generated, CmmsDueState state)
    {
        var waiting = state.Due ? "due" : "upcoming";
        var open = state.Overdue ? "overdue" : waiting;
        return generated ? "generated" : open;
    }

    private async Task<IReadOnlyList<CmmsCalendarItemDto>> HandleCoreAsync(GetCmmsPlanCalendarQuery request, CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var from = request.From ?? new DateOnly(today.Year, today.Month, 1);
        var to = request.To ?? new DateOnly(from.Year, from.Month, DateTime.DaysInMonth(from.Year, from.Month));
        var active = await plans.ListAsync(x => x.IsActive && x.AssetId != null, cancellationToken).ConfigureAwait(false);
        var ids = active.Select(x => x.Id).ToList();
        var statuses = MaintenanceStatuses.Open;
        var open = (await orders.ListAsync(x => x.PlanId != null && ids.Contains(x.PlanId.Value) && statuses.Contains(x.Status), cancellationToken).ConfigureAwait(false))
            .GroupBy(x => x.PlanId!.Value)
            .ToDictionary(x => x.Key, x => x.First());
        var described = (await book.ListAsync(active, cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id);
        var items = new List<CmmsCalendarItemDto>();
        foreach (var plan in active)
        {
            var dto = described[plan.Id];
            var reading = await evaluator.ReadingAsync(plan, cancellationToken).ConfigureAwait(false);
            var state = CmmsDueState.Of(dto.TriggerType, plan.NextDueDate, plan.NextDueMeter, reading, today, plan.LeadTimeDays, dto.ToleranceDays);
            var due = plan.NextDueDate;
            if (plan.NextDueMeter is { } next && (due is null || state.ByUsage))
            {
                // A usage plan is placed at today when due, else where the recent usage rate puts it.
                var projected = state.ByUsage ? today : await ProjectAsync(plan, next - reading, today, cancellationToken).ConfigureAwait(false);
                due = due is null || projected < due ? projected ?? due : due;
            }

            var order = open.GetValueOrDefault(plan.Id);
            var shown = order?.ScheduledDate ?? due;
            var name = StateOf(order is not null, state);
            if (shown is not { } date || date > to || (date < from && string.Equals(name, "upcoming", StringComparison.Ordinal)))
            {
                continue;
            }

            items.Add(new CmmsCalendarItemDto
            {
                PlanId = plan.Id,
                PlanCode = plan.PlanCode,
                PlanName = plan.Name,
                AssetId = dto.AssetId,
                AssetCode = dto.Asset?.Code,
                AssetName = dto.Asset?.Name,
                DueDate = date,
                TriggerType = dto.TriggerType,
                Priority = dto.Priority,
                WorkOrderId = order?.Id,
                State = name,
            });
        }

        return [.. items.OrderBy(x => x.DueDate).ThenBy(x => x.PlanCode, StringComparer.Ordinal)];
    }

    private async Task<DateOnly?> ProjectAsync(MaintenancePlan plan, decimal remaining, DateOnly today, CancellationToken cancellationToken)
    {
        var assetId = plan.AssetId!.Value;
        var code = plan.MeterCode;
        var since = clock.UtcNow.AddDays(-UsageWindowDays);
        var recent = await readings.ListAsync(x => x.AssetId == assetId && x.MeterCode == code && x.ReadAt >= since, cancellationToken).ConfigureAwait(false);
        var consumed = recent.Sum(x => x.Delta);
        if (consumed <= 0m)
        {
            return null;
        }

        var days = Math.Ceiling(Math.Max(0m, remaining) * UsageWindowDays / consumed);
        return today.AddDays((int)Math.Min(days, ProjectionLimitDays));
    }
}
