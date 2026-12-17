// <copyright file="CmmsWorkOrderMover.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Application.Cmms.Common;
using FatturaFacile.Application.Cmms.Plans;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Cmms;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Cmms.WorkOrders;

/// <summary>Carries a work order through its lifecycle.</summary>
/// <param name="desk">The work order desk.</param>
/// <param name="assetSync">Keeps the asset in step.</param>
/// <param name="orders">The work orders.</param>
/// <param name="qualityDetails">The titles, statuses and causes.</param>
/// <param name="details">The CMMS work order details.</param>
/// <param name="tasks">The checklists.</param>
/// <param name="plans">The maintenance plans.</param>
/// <param name="planBook">The plan reader.</param>
/// <param name="evaluator">The plan evaluator.</param>
/// <param name="activities">The activity log of the asset.</param>
/// <param name="calendar">The company calendar.</param>
/// <param name="user">The current user.</param>
/// <param name="clock">The clock.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class CmmsWorkOrderMover(
    CmmsWorkOrderDesk desk,
    CmmsWorkOrderAssetSync assetSync,
    IRepository<MaintenanceWorkOrder> orders,
    IRepository<QmcWorkOrderDetail> qualityDetails,
    IRepository<CmmsWorkOrderDetail> details,
    IRepository<QmcWorkOrderTask> tasks,
    IRepository<MaintenancePlan> plans,
    CmmsPlanBook planBook,
    CmmsPlanEvaluator evaluator,
    IRepository<MaintenanceActivity> activities,
    ITenantCalendar calendar,
    ICurrentUserService user,
    IDateTimeProvider clock)
{
    private const int ActivityDescriptionLimit = 250;

    /// <summary>Moves a work order and saves.</summary>
    /// <param name="order">The work order.</param>
    /// <param name="move">The target status and what comes with it.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The move is not allowed.</exception>
    public Task MoveAsync(MaintenanceWorkOrder order, TransitionCmmsWorkOrderCommand move, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(move);
        return MoveCoreAsync(order, move, cancellationToken);
    }

    private static string? Filled(string? value) => string.IsNullOrWhiteSpace(value) ? null : value;

    private async Task MoveCoreAsync(MaintenanceWorkOrder order, TransitionCmmsWorkOrderCommand move, CancellationToken cancellationToken)
    {
        var from = await desk.StatusAsync(order, cancellationToken).ConfigureAwait(false);
        var to = move.To.Value!;
        if (!CmmsWorkOrderVocabulary.Next(from).Contains(to, StringComparer.Ordinal))
        {
            throw CmmsErrors.WorkOrderInvalidTransition(from, to);
        }

        var quality = await desk.QualityAsync(order, cancellationToken).ConfigureAwait(false);
        var detail = await desk.DetailAsync(order, cancellationToken).ConfigureAwait(false);
        quality.Cause = Filled(move.RootCause.Value) ?? quality.Cause;
        quality.FailureCode = Filled(move.FailureMode.Value) ?? quality.FailureCode;
        order.ResolutionNotes = Filled(move.ResolutionNotes.Value) ?? order.ResolutionNotes;
        quality.ExtendedStatus = string.Equals(to, CmmsWorkOrderVocabulary.Closed, StringComparison.Ordinal) ? "verified" : to;
        switch (to)
        {
            case CmmsWorkOrderVocabulary.InProgress:
                Start(order, quality, detail, from);
                break;
            case CmmsWorkOrderVocabulary.WaitingParts:
                detail.WaitingReason = move.Notes.Value;
                quality.WaitingPartsSince = clock.UtcNow;
                break;
            case CmmsWorkOrderVocabulary.Completed:
                await CompleteAsync(order, move, cancellationToken).ConfigureAwait(false);
                break;
            case CmmsWorkOrderVocabulary.Closed:
                quality.VerifiedAt = clock.UtcNow;
                quality.VerifiedBy = user.UserId;
                break;
            case CmmsWorkOrderVocabulary.Cancelled:
                await desk.StopTimersAsync(order.Id, cancellationToken).ConfigureAwait(false);
                order.Status = MaintenanceStatuses.Cancelled;
                order.CancelledAt = clock.UtcNow;
                break;
            default:
                if (string.Equals(from, CmmsWorkOrderVocabulary.Draft, StringComparison.Ordinal))
                {
                    await assetSync.StopAsync(order, cancellationToken).ConfigureAwait(false);
                }

                break;
        }

        qualityDetails.Update(quality);
        details.Update(detail);
        orders.Update(order);
        await assetSync.ApplyAsync(order, to, cancellationToken).ConfigureAwait(false);
        await desk.RecalculateAsync(order, cancellationToken).ConfigureAwait(false);
    }

    private void Start(MaintenanceWorkOrder order, QmcWorkOrderDetail quality, CmmsWorkOrderDetail detail, string from)
    {
        order.Status = MaintenanceStatuses.InProgress;
        order.StartedAt ??= clock.UtcNow;
        detail.WaitingReason = null;
        quality.WaitingPartsSince = null;
        if (string.Equals(from, CmmsWorkOrderVocabulary.Completed, StringComparison.Ordinal))
        {
            order.CompletedAt = null;
            order.DowntimeEndedAt = null;
            order.DowntimeHours = 0m;
        }
    }

    private async Task CompleteAsync(MaintenanceWorkOrder order, TransitionCmmsWorkOrderCommand move, CancellationToken cancellationToken)
    {
        var id = order.Id;
        var pending = await tasks.ListAsync(x => x.WorkOrderId == id && x.IsRequired && !x.IsDone, cancellationToken).ConfigureAwait(false);
        if (pending.Count > 0)
        {
            throw CmmsErrors.WorkOrderChecklistIncomplete(pending.Count);
        }

        await desk.StopTimersAsync(id, cancellationToken).ConfigureAwait(false);
        var now = clock.UtcNow;
        order.Status = MaintenanceStatuses.Completed;
        order.StartedAt ??= now;
        order.CompletedAt = now;
        if (string.Equals(CmmsWorkOrderVocabulary.Type(order.MaintenanceType), CmmsWorkOrderVocabulary.Corrective, StringComparison.Ordinal))
        {
            var restored = move.RestoredAt.Value ?? now;
            var failed = order.DowntimeStartedAt ?? order.StartedAt.Value;
            if (restored < failed)
            {
                throw CmmsErrors.WorkOrderRestoredBeforeFailure();
            }

            order.DowntimeStartedAt = failed;
            order.DowntimeEndedAt = restored;
            order.DowntimeHours = AssetFormat.Round2((decimal)(restored - failed).TotalHours);
        }

        await LogActivityAsync(order, cancellationToken).ConfigureAwait(false);
        await AdvancePlanAsync(order, cancellationToken).ConfigureAwait(false);
    }

    private Task LogActivityAsync(MaintenanceWorkOrder order, CancellationToken cancellationToken)
    {
        var description = string.IsNullOrWhiteSpace(order.ResolutionNotes) ? "Completed maintenance execution" : order.ResolutionNotes;
        var activity = new MaintenanceActivity
        {
            WorkOrderId = order.Id,
            AssetId = order.AssetId,
            ActivityCode = AssetNumbering.Random("ACT"),
            ActivityType = string.Equals(CmmsWorkOrderVocabulary.Type(order.MaintenanceType), CmmsWorkOrderVocabulary.Preventive, StringComparison.Ordinal) ? "inspection" : "repair",
            Description = description[..Math.Min(description.Length, ActivityDescriptionLimit)],
            PerformedBy = user.UserId ?? order.AssignedTechnicianId,
            DurationHours = order.DowntimeHours,
            LaborCost = order.LaborCost,
            SparePartsCost = order.PartsCost,
            CompletedAt = order.CompletedAt,
        };
        activity.AssignCompany(order.TenantId);
        return activities.AddAsync(activity, cancellationToken);
    }

    private async Task AdvancePlanAsync(MaintenanceWorkOrder order, CancellationToken cancellationToken)
    {
        if (order.PlanId is not { } planId || await plans.GetByIdAsync(planId, cancellationToken).ConfigureAwait(false) is not { AssetId: not null } plan)
        {
            return;
        }

        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var detail = await planBook.DetailAsync(plan, cancellationToken).ConfigureAwait(false);
        plan.LastExecutedDate = today;
        if (!string.Equals(CmmsPlanVocabulary.ToTrigger(plan.TriggerType), CmmsPlanVocabulary.UsageTrigger, StringComparison.Ordinal))
        {
            plan.NextDueDate = CmmsPlanVocabulary.NextDate(today, detail.TimeInterval ?? plan.FrequencyDays, detail.TimeUnit ?? "days");
        }

        if (plan.MeterIntervalUnits is { } interval)
        {
            var reading = await evaluator.ReadingAsync(plan, cancellationToken).ConfigureAwait(false);
            plan.LastMeterReading = reading;
            plan.NextDueMeter = AssetFormat.Round2(reading + interval);
        }

        plans.Update(plan);
    }
}
