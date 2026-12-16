// <copyright file="CompleteWorkOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AssetManagement.Books;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Application.AssetManagement.Lifecycle;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AssetManagement.Maintenance;

/// <summary>
/// Handles <see cref="CompleteWorkOrderCommand"/>: costs and downtime, the activity log, the status of the asset, the next date of
/// the plan and, for an upgrade, the higher cost of the asset books with its journal entry.
/// </summary>
/// <param name="orders">The work orders.</param>
/// <param name="assets">The assets.</param>
/// <param name="plans">The plans.</param>
/// <param name="activities">The activity log.</param>
/// <param name="meters">The meter readings.</param>
/// <param name="stopper">The status keeper of the assets.</param>
/// <param name="books">The asset books.</param>
/// <param name="poster">The general ledger poster.</param>
/// <param name="currentUser">The user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CompleteWorkOrderCommandHandler(
    IRepository<MaintenanceWorkOrder> orders,
    IRepository<ManagedAsset> assets,
    IRepository<MaintenancePlan> plans,
    IRepository<MaintenanceActivity> activities,
    AssetMeterLookup meters,
    MaintenanceAssetStopper stopper,
    AssetBookKeeper books,
    AssetLedgerPoster poster,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<CompleteWorkOrderCommand, MaintenanceWorkOrderDto>
{
    private const int ActivityDescriptionLimit = 250;

    /// <inheritdoc/>
    public Task<MaintenanceWorkOrderDto> Handle(CompleteWorkOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Close(MaintenanceWorkOrder order, CompleteWorkOrderCommand request, DateTime completedAt)
    {
        var given = request.DowntimeHours.Value ?? 0m;
        var downtime = given > 0m || order.DowntimeStartedAt is not { } stopped ? given : (decimal)(completedAt - stopped).TotalHours;
        order.Status = MaintenanceStatuses.Completed;
        order.CompletedAt = completedAt;
        order.DowntimeEndedAt = order.DowntimeStartedAt is null ? null : completedAt;
        order.DowntimeHours = AssetFormat.Round2(downtime);
        order.LaborCost = AssetFormat.Round2(request.LaborCost.Value ?? 0m);
        order.PartsCost = AssetFormat.Round2(order.PartsCost + (request.PartsCost.Value ?? 0m));
        order.ExternalServiceCost = AssetFormat.Round2(request.ExternalServiceCost.Value ?? 0m);
        order.TotalCost = AssetFormat.Round2(order.LaborCost + order.PartsCost + order.ExternalServiceCost);
        order.CapitalizeAsUpgrade = request.CapitalizeAsUpgrade.Value ?? false;
        order.ConditionAfterMaintenance = request.ConditionAfterMaintenance.Value ?? "good";
        order.ResolutionNotes = request.ResolutionNotes.Value;
        order.PartsConsumedJson = request.PartsConsumed.Value is { Count: > 0 } parts
            ? JsonSerializer.Serialize(parts.Select(p => new { description = p.Description, quantity = p.Quantity }))
            : null;
        order.MeterReadingAtCompletion = request.MeterReading.Value is { } reading ? AssetFormat.Round2(reading) : null;
    }

    private async Task<MaintenanceWorkOrderDto> HandleCoreAsync(CompleteWorkOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await orders.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw AssetManagementErrors.WorkOrderNotFound();
        if (MaintenanceStatuses.IsClosed(order.Status))
        {
            throw AssetManagementErrors.WorkOrderClosed(order.WorkOrderNumber, order.Status);
        }

        if (order.IsLocked)
        {
            throw AssetManagementErrors.WorkOrderLocked(order.WorkOrderNumber);
        }

        var asset = await assets.GetByIdAsync(order.AssetId, cancellationToken).ConfigureAwait(false) ?? throw AssetManagementErrors.AssetNotFound();
        Close(order, request, clock.UtcNow);
        orders.Update(order);
        var capitalize = order.CapitalizeAsUpgrade && order.TotalCost > 0m;

        // An asset under maintenance counts as capitalized by status, so the capitalization date decides.
        if (capitalize && (asset.CapitalizationDate is null || AssetStatuses.ClosedStatuses.Contains(asset.Status, StringComparer.Ordinal)))
        {
            throw AssetManagementErrors.MaintenanceNotCapitalizable();
        }

        await LogActivityAsync(order, asset, cancellationToken).ConfigureAwait(false);
        asset.Condition = order.ConditionAfterMaintenance!;
        await stopper.RestoreAsync(asset, order.Id, cancellationToken).ConfigureAwait(false);
        if (capitalize)
        {
            await CapitalizeAsync(order, asset, cancellationToken).ConfigureAwait(false);
        }

        assets.Update(asset);
        await AdvancePlanAsync(order, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<MaintenanceWorkOrderDto>(order);
    }

    private Task LogActivityAsync(MaintenanceWorkOrder order, ManagedAsset asset, CancellationToken cancellationToken)
    {
        var description = string.IsNullOrWhiteSpace(order.ResolutionNotes) ? "Completed maintenance execution" : order.ResolutionNotes;
        var activity = new MaintenanceActivity
        {
            WorkOrderId = order.Id,
            AssetId = asset.Id,
            ActivityCode = AssetNumbering.Random("ACT"),
            ActivityType = string.Equals(order.MaintenanceType, "preventive", StringComparison.Ordinal) ? "inspection" : "repair",
            Description = description[..Math.Min(description.Length, ActivityDescriptionLimit)],
            PerformedBy = currentUser.UserId ?? order.AssignedTechnicianId,
            DurationHours = order.DowntimeHours,
            LaborCost = order.LaborCost,
            SparePartsCost = order.PartsCost,
            SparePartsConsumedJson = order.PartsConsumedJson,
            CompletedAt = order.CompletedAt,
        };
        activity.AssignCompany(asset.CompanyId ?? order.TenantId);
        return activities.AddAsync(activity, cancellationToken);
    }

    private async Task CapitalizeAsync(MaintenanceWorkOrder order, ManagedAsset asset, CancellationToken cancellationToken)
    {
        var total = order.TotalCost;
        var carrying = AssetFormat.Round2(asset.CarryingAmount + total);
        AssetBookKeeper.RebaseOnRemainingLife(asset, carrying, DateOnly.FromDateTime(order.CompletedAt!.Value));
        asset.CapitalizedCost = AssetFormat.Round2(asset.CapitalizedCost + total);
        asset.CarryingAmount = carrying;
        asset.IsFullyDepreciated = false;
        await books.AddCostAsync(asset, total, affectsTaxBook: true, extendsUsefulLifeMonths: 0, cancellationToken).ConfigureAwait(false);
        _ = await poster.PostWorkOrderImprovementAsync(order, asset, cancellationToken).ConfigureAwait(false);
    }

    private async Task AdvancePlanAsync(MaintenanceWorkOrder order, CancellationToken cancellationToken)
    {
        if (order.PlanId is not { } planId || await plans.GetByIdAsync(planId, cancellationToken).ConfigureAwait(false) is not { } plan)
        {
            return;
        }

        var today = DateOnly.FromDateTime(clock.UtcNow);
        plan.LastExecutedDate = today;
        plan.NextDueDate = today.AddDays(Math.Max(1, plan.FrequencyDays));
        if (plan.MeterIntervalUnits is { } interval && plan.MeterCode is { } code)
        {
            var reading = order.MeterReadingAtCompletion
                ?? (plan.AssetId is { } assetId ? await meters.LatestAsync(assetId, code, cancellationToken).ConfigureAwait(false) : null);
            if (reading is { } meter)
            {
                plan.LastMeterReading = meter;
                plan.NextDueMeter = AssetFormat.Round2(meter + interval);
            }
        }

        plans.Update(plan);
    }
}
