// <copyright file="QmcWorkOrderBook.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using AutoMapper;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Application.AssetManagement.Maintenance;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Settings.TenantUsers;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.QualityMaintenance.WorkOrders;

/// <summary>Describes maintenance work orders with their quality and maintenance data.</summary>
/// <param name="details">The work order details.</param>
/// <param name="tasks">The tasks.</param>
/// <param name="technicians">The technicians.</param>
/// <param name="parts">The consumed parts.</param>
/// <param name="assets">The assets.</param>
/// <param name="users">The users.</param>
/// <param name="calendar">The calendar of the company.</param>
/// <param name="mapper">The mapper.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "Constructor injection of the repositories the view joins.")]
public sealed class QmcWorkOrderBook(
    IRepository<QmcWorkOrderDetail> details,
    IRepository<QmcWorkOrderTask> tasks,
    IRepository<QmcWorkOrderTechnician> technicians,
    IRepository<WorkOrderPart> parts,
    IRepository<ManagedAsset> assets,
    IMemberDirectory users,
    ITenantCalendar calendar,
    IMapper mapper)
{
    /// <summary>Describes work orders.</summary>
    /// <param name="orders">The work orders.</param>
    /// <param name="full">Whether tasks and parts are listed.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The descriptions, in the order given.</returns>
    public Task<IReadOnlyList<QmcWorkOrderDto>> DescribeAsync(IReadOnlyList<MaintenanceWorkOrder> orders, bool full, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(orders);
        return DescribeCoreAsync(orders, full, cancellationToken);
    }

    private static string StatusOf(MaintenanceWorkOrder order, QmcWorkOrderDetail? detail) => order.Status switch
    {
        MaintenanceStatuses.Cancelled => MaintenanceStatuses.Cancelled,
        MaintenanceStatuses.Completed => string.Equals(detail?.ExtendedStatus, "verified", StringComparison.Ordinal) ? "verified" : MaintenanceStatuses.Completed,
        MaintenanceStatuses.InProgress => string.Equals(detail?.ExtendedStatus, "waiting_parts", StringComparison.Ordinal) ? "waiting_parts" : MaintenanceStatuses.InProgress,
        _ => string.Equals(detail?.ExtendedStatus, "draft", StringComparison.Ordinal) ? "draft" : MaintenanceStatuses.Scheduled,
    };

    private static string KindOf(string maintenanceType) => maintenanceType switch
    {
        "predictive" or "condition_based" => "predictive",
        "corrective" => "corrective",
        "emergency" => "breakdown",
        "calibration" => "calibration",
        _ => "preventive",
    };

    private async Task<IReadOnlyList<QmcWorkOrderDto>> DescribeCoreAsync(IReadOnlyList<MaintenanceWorkOrder> orders, bool full, CancellationToken cancellationToken)
    {
        var ids = orders.Select(x => x.Id).ToList();
        var assetIds = orders.Select(x => x.AssetId).Distinct().ToList();
        var detailById = (await details.ListAsync(x => ids.Contains(x.WorkOrderId), cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.WorkOrderId);
        var assetById = (await assets.ListAsync(x => assetIds.Contains(x.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id);
        var taskRows = await tasks.ListAsync(x => ids.Contains(x.WorkOrderId), cancellationToken).ConfigureAwait(false);
        var technicianRows = await technicians.ListAsync(x => ids.Contains(x.WorkOrderId), cancellationToken).ConfigureAwait(false);
        var userIds = technicianRows.Select(x => x.UserId).Distinct().ToList();
        var names = (await users.ListAsync(userIds, cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id, x => x.Name);
        var partRows = full ? await parts.ListAsync(x => ids.Contains(x.WorkOrderId), cancellationToken).ConfigureAwait(false) : [];
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);

        var described = orders.Select(order =>
        {
            var detail = detailById.GetValueOrDefault(order.Id);
            var asset = assetById.GetValueOrDefault(order.AssetId);
            var own = taskRows.Where(x => x.WorkOrderId == order.Id).OrderBy(x => x.SortOrder).ToList();
            return new QmcWorkOrderDto
            {
                Id = order.Id,
                WorkOrderNumber = order.WorkOrderNumber,
                Kind = detail?.Kind ?? KindOf(order.MaintenanceType),
                Status = StatusOf(order, detail),
                BaseStatus = order.Status,
                MaintenanceType = order.MaintenanceType,
                Priority = order.Priority,
                Title = detail?.Title,
                AssetId = order.AssetId,
                Asset = asset is null ? null : new QmcWorkOrderAssetDto { Id = asset.Id, Code = asset.AssetNumber, Name = asset.Name },
                PlanId = order.PlanId,
                ScheduledDate = order.ScheduledDate,
                IsOverdue = MaintenanceStatuses.Open.Contains(order.Status, StringComparer.Ordinal) && order.ScheduledDate < today,
                StartedAt = order.StartedAt,
                CompletedAt = order.CompletedAt,
                AssignedTechnicianId = order.AssignedTechnicianId,
                Technicians = [.. technicianRows.Where(x => x.WorkOrderId == order.Id).Select(x => new QmcTechnicianDto { UserId = x.UserId, Name = names.GetValueOrDefault(x.UserId) })],
                ProblemDescription = order.ProblemDescription,
                ResolutionNotes = order.ResolutionNotes,
                FailureCode = detail?.FailureCode,
                Symptom = detail?.Symptom,
                Cause = detail?.Cause,
                Remedy = detail?.Remedy,
                NcrId = detail?.NcrId,
                ConditionRuleId = detail?.ConditionRuleId,
                StopsAsset = detail?.StopsAsset ?? false,
                WaitingPartsSince = detail?.WaitingPartsSince,
                VerifiedBy = detail?.VerifiedBy,
                VerifiedAt = detail?.VerifiedAt,
                IsLocked = order.IsLocked,
                DowntimeHours = AssetFormat.Money(order.DowntimeHours),
                ManualDowntimeMinutes = detail?.ManualDowntimeMinutes ?? 0,
                EstimatedCost = AssetFormat.Money(order.EstimatedCost),
                LaborCost = AssetFormat.Money(order.LaborCost),
                PartsCost = AssetFormat.Money(order.PartsCost),
                ExternalServiceCost = AssetFormat.Money(order.ExternalServiceCost),
                TotalCost = AssetFormat.Money(order.TotalCost),
                TasksTotal = own.Count,
                TasksDone = own.Count(x => x.IsDone),
                RequiredTasksPending = own.Count(x => x.IsRequired && !x.IsDone),
                Tasks = full ? [.. own.Select(mapper.Map<QmcWorkOrderTaskDto>)] : null,
                Parts = full ? [.. partRows.Where(x => x.WorkOrderId == order.Id).OrderBy(x => x.ConsumedAt).Select(mapper.Map<WorkOrderPartDto>)] : null,
            };
        });
        return [.. described];
    }
}
