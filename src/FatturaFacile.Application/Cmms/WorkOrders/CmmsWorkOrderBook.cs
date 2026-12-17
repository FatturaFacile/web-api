// <copyright file="CmmsWorkOrderBook.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using AutoMapper;
using FatturaFacile.Application.Cmms.Plans;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Cmms;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Cmms.WorkOrders;

/// <summary>Describes work orders with their quality and CMMS data.</summary>
/// <param name="qualityDetails">The titles, statuses and causes.</param>
/// <param name="details">The CMMS work order details.</param>
/// <param name="tasks">The checklists.</param>
/// <param name="taskDetails">The measurement specifications and results.</param>
/// <param name="parts">The planned parts.</param>
/// <param name="timeLogs">The labour.</param>
/// <param name="assets">The managed assets.</param>
/// <param name="products">The catalogue products.</param>
/// <param name="mapper">The mapper.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class CmmsWorkOrderBook(
    IRepository<QmcWorkOrderDetail> qualityDetails,
    IRepository<CmmsWorkOrderDetail> details,
    IRepository<QmcWorkOrderTask> tasks,
    IRepository<CmmsWorkOrderTaskDetail> taskDetails,
    IRepository<CmmsWorkOrderPlannedPart> parts,
    IRepository<CmmsWorkOrderTimeLog> timeLogs,
    IRepository<ManagedAsset> assets,
    IRepository<CatalogProduct> products,
    IMapper mapper)
{
    /// <summary>Describes a work order with checklist, labour and parts.</summary>
    /// <param name="order">The work order.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The description.</returns>
    public Task<CmmsWorkOrderSheetDto> DescribeAsync(MaintenanceWorkOrder order, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        return DescribeFullAsync(order, cancellationToken);
    }

    /// <summary>Describes work orders without checklist, labour and parts.</summary>
    /// <param name="orders">The work orders.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The descriptions, in the order given.</returns>
    public Task<IReadOnlyList<CmmsWorkOrderSheetDto>> ListAsync(IReadOnlyList<MaintenanceWorkOrder> orders, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(orders);
        return ListCoreAsync(orders, cancellationToken);
    }

    private static CmmsWorkOrderSheetDto Describe(MaintenanceWorkOrder order, QmcWorkOrderDetail? quality, CmmsWorkOrderDetail? detail, ManagedAsset? asset, int laborMinutes)
    {
        var status = CmmsWorkOrderVocabulary.Status(order.Status, quality?.ExtendedStatus);
        var downtime = order is { DowntimeStartedAt: { } stopped, DowntimeEndedAt: { } restarted }
            ? (int)Math.Round((restarted - stopped).TotalMinutes, MidpointRounding.AwayFromZero)
            : (int)Math.Round(order.DowntimeHours * 60m, MidpointRounding.AwayFromZero);
        return new CmmsWorkOrderSheetDto
        {
            Id = order.Id,
            Number = order.WorkOrderNumber,
            Type = CmmsWorkOrderVocabulary.Type(order.MaintenanceType),
            Status = status,
            Priority = CmmsWorkOrderVocabulary.Priority(order.Priority),
            AssetId = order.AssetId,
            Asset = asset is null ? null : new CmmsAssetReferenceDto(asset.Id, asset.AssetNumber, asset.Name),
            PlanId = order.PlanId,
            Title = quality?.Title ?? order.WorkOrderNumber,
            Description = order.ProblemDescription,
            FailureMode = quality?.FailureCode,
            Symptom = quality?.Symptom,
            RootCause = quality?.Cause,
            ResolutionNotes = order.ResolutionNotes,
            WaitingReason = detail?.WaitingReason,
            FailedAt = order.DowntimeStartedAt,
            ScheduledFor = detail?.ScheduledFor,
            DueDate = detail is null ? order.ScheduledDate : detail.DueDate,
            StartedAt = order.StartedAt,
            CompletedAt = order.CompletedAt,
            RestoredAt = order.DowntimeEndedAt,
            ClosedAt = quality?.VerifiedAt,
            DowntimeMinutes = downtime,
            LaborMinutes = laborMinutes,
            LaborCost = order.LaborCost,
            PartsCost = order.PartsCost,
            TotalCost = order.TotalCost,
            AssignedToUserId = detail?.AssignedToUserId,
            TechnicianId = order.AssignedTechnicianId,
            RequestedBy = order.CreatedBy,
            AllowedTransitions = CmmsWorkOrderVocabulary.Next(status),
            CreatedAt = order.CreatedAt,
        };
    }

    private async Task<CmmsWorkOrderSheetDto> DescribeFullAsync(MaintenanceWorkOrder order, CancellationToken cancellationToken)
    {
        var id = order.Id;
        var described = (await ListCoreAsync([order], cancellationToken).ConfigureAwait(false))[0];
        var logs = await timeLogs.ListAsync(x => x.WorkOrderId == id, cancellationToken).ConfigureAwait(false);
        return described with
        {
            Tasks = await TasksAsync(id, cancellationToken).ConfigureAwait(false),
            TimeLogs = [.. logs.OrderBy(x => x.StartedAt).Select(mapper.Map<CmmsWorkOrderTimeLogDto>)],
            Parts = await PartsAsync(id, cancellationToken).ConfigureAwait(false),
        };
    }

    private async Task<IReadOnlyList<CmmsWorkOrderSheetDto>> ListCoreAsync(IReadOnlyList<MaintenanceWorkOrder> orders, CancellationToken cancellationToken)
    {
        var ids = orders.Select(x => x.Id).ToList();
        var assetIds = orders.Select(x => x.AssetId).Distinct().ToList();
        var quality = (await qualityDetails.ListAsync(x => ids.Contains(x.WorkOrderId), cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.WorkOrderId);
        var own = (await details.ListAsync(x => ids.Contains(x.WorkOrderId), cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.WorkOrderId);
        var assetById = (await assets.ListAsync(x => assetIds.Contains(x.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id);
        var minutes = (await timeLogs.ListAsync(x => ids.Contains(x.WorkOrderId), cancellationToken).ConfigureAwait(false))
            .GroupBy(x => x.WorkOrderId)
            .ToDictionary(x => x.Key, x => x.Sum(y => y.Minutes));
        return [.. orders.Select(x => Describe(x, quality.GetValueOrDefault(x.Id), own.GetValueOrDefault(x.Id), assetById.GetValueOrDefault(x.AssetId), minutes.GetValueOrDefault(x.Id)))];
    }

    private async Task<IReadOnlyList<CmmsWorkOrderTaskDto>> TasksAsync(Guid orderId, CancellationToken cancellationToken)
    {
        var steps = (await tasks.ListAsync(x => x.WorkOrderId == orderId, cancellationToken).ConfigureAwait(false)).OrderBy(x => x.SortOrder).ToList();
        var ids = steps.ConvertAll(x => x.Id);
        var specifications = (await taskDetails.ListAsync(x => ids.Contains(x.TaskId), cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.TaskId);
        return
        [
            .. steps.Select((x, index) =>
            {
                var specification = specifications.GetValueOrDefault(x.Id);
                return new CmmsWorkOrderTaskDto
                {
                    Id = x.Id,
                    Sequence = index + 1,
                    Title = x.Title,
                    Description = specification?.Description,
                    TaskType = specification?.TaskType ?? CmmsPlanVocabulary.BooleanTask,
                    Unit = specification?.Unit,
                    MinValue = specification?.MinValue,
                    MaxValue = specification?.MaxValue,
                    IsRequired = x.IsRequired,
                    ResultBoolean = specification?.ResultBoolean,
                    ResultValue = specification?.ResultValue,
                    ResultText = specification?.ResultText,
                    IsOk = specification?.IsOk,
                    Notes = x.Notes,
                    CompletedAt = x.DoneAt,
                };
            }),
        ];
    }

    private async Task<IReadOnlyList<CmmsWorkOrderMaterialDto>> PartsAsync(Guid orderId, CancellationToken cancellationToken)
    {
        var rows = await parts.ListAsync(x => x.WorkOrderId == orderId, cancellationToken).ConfigureAwait(false);
        var ids = rows.Select(x => x.ProductId).ToList();
        var byId = (await products.ListAsync(x => ids.Contains(x.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id);
        return
        [
            .. rows.Select(x => mapper.Map<CmmsWorkOrderMaterialDto>(x) with
            {
                Sku = byId.GetValueOrDefault(x.ProductId)?.Sku,
                Name = byId.GetValueOrDefault(x.ProductId)?.Name,
            }),
        ];
    }
}
