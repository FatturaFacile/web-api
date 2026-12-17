// <copyright file="CmmsWorkOrderWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Application.Cmms.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Cmms;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Cmms.WorkOrders;

/// <summary>Creates work orders and applies changes to them.</summary>
/// <param name="assets">The managed assets.</param>
/// <param name="orders">The work orders.</param>
/// <param name="qualityDetails">The titles, statuses and causes.</param>
/// <param name="details">The CMMS work order details.</param>
/// <param name="assetSync">Keeps the asset in step.</param>
/// <param name="calendar">The company calendar.</param>
/// <param name="clock">The clock.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class CmmsWorkOrderWriter(
    IRepository<ManagedAsset> assets,
    IRepository<MaintenanceWorkOrder> orders,
    IRepository<QmcWorkOrderDetail> qualityDetails,
    IRepository<CmmsWorkOrderDetail> details,
    CmmsWorkOrderAssetSync assetSync,
    ITenantCalendar calendar,
    IDateTimeProvider clock)
{
    /// <summary>Applies the sent fields to a work order and its companions; the caller saves.</summary>
    /// <param name="order">The work order.</param>
    /// <param name="quality">Its quality data.</param>
    /// <param name="detail">Its CMMS data.</param>
    /// <param name="fields">The values.</param>
    public static void Apply(MaintenanceWorkOrder order, QmcWorkOrderDetail quality, CmmsWorkOrderDetail detail, CmmsWorkOrderFields fields)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(quality);
        ArgumentNullException.ThrowIfNull(detail);
        ArgumentNullException.ThrowIfNull(fields);
        quality.Title = fields.Title.Value ?? quality.Title;
        quality.FailureCode = fields.FailureMode.Or(quality.FailureCode);
        quality.Symptom = fields.Symptom.Or(quality.Symptom);
        quality.Cause = fields.RootCause.Or(quality.Cause);
        order.ProblemDescription = fields.Description.Or(order.ProblemDescription);
        order.ResolutionNotes = fields.ResolutionNotes.Or(order.ResolutionNotes);
        order.Priority = fields.Priority.Value is { } priority ? CmmsPlanVocabulary.ToOrderPriority(priority) : order.Priority;
        order.AssignedTechnicianId = fields.TechnicianId.Or(order.AssignedTechnicianId);
        order.DowntimeStartedAt = fields.FailedAt.Or(order.DowntimeStartedAt);
        detail.AssignedToUserId = fields.AssignedToUserId.Or(detail.AssignedToUserId);
        detail.ScheduledFor = fields.ScheduledFor.Or(detail.ScheduledFor);
        detail.DueDate = fields.DueDate.Or(detail.DueDate);
        order.ScheduledDate = detail.DueDate ?? (detail.ScheduledFor is { } planned ? DateOnly.FromDateTime(planned) : order.ScheduledDate);
    }

    /// <summary>Adds a work order; the caller saves.</summary>
    /// <param name="fields">The values.</param>
    /// <param name="type">The type.</param>
    /// <param name="status">The initial status, draft or open.</param>
    /// <param name="priority">The priority when none is sent.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The work order.</returns>
    public Task<MaintenanceWorkOrder> CreateAsync(CmmsWorkOrderFields fields, string type, string status, string priority, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(fields);
        return CreateCoreAsync(fields, type, status, priority, cancellationToken);
    }

    private async Task<MaintenanceWorkOrder> CreateCoreAsync(CmmsWorkOrderFields fields, string type, string status, string priority, CancellationToken cancellationToken)
    {
        var asset = await assets.GetByIdAsync(fields.AssetId.Value!.Value, cancellationToken).ConfigureAwait(false) ?? throw CmmsErrors.AssetNotFound();
        if (AssetStatuses.ClosedStatuses.Contains(asset.Status, StringComparer.Ordinal))
        {
            throw AssetManagementErrors.MaintenanceAssetClosed(asset.AssetNumber);
        }

        var order = new MaintenanceWorkOrder
        {
            AssetId = asset.Id,
            WorkOrderNumber = AssetNumbering.Dated("MWO", clock.UtcNow),
            MaintenanceType = type,
            Priority = CmmsPlanVocabulary.ToOrderPriority(priority),
            ScheduledDate = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false),
            DowntimeStartedAt = string.Equals(type, CmmsWorkOrderVocabulary.Corrective, StringComparison.Ordinal) ? clock.UtcNow : null,
        };
        order.EnsureIdentity();
        var quality = new QmcWorkOrderDetail { WorkOrderId = order.Id, Kind = type, ExtendedStatus = status };
        var detail = new CmmsWorkOrderDetail { WorkOrderId = order.Id };
        var sent = string.Equals(type, CmmsWorkOrderVocabulary.Corrective, StringComparison.Ordinal) && fields.FailedAt.Value is null ? fields with { FailedAt = default } : fields;
        Apply(order, quality, detail, sent);
        await orders.AddAsync(order, cancellationToken).ConfigureAwait(false);
        await qualityDetails.AddAsync(quality, cancellationToken).ConfigureAwait(false);
        await details.AddAsync(detail, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(status, CmmsWorkOrderVocabulary.Draft, StringComparison.Ordinal))
        {
            await assetSync.StopAsync(order, cancellationToken).ConfigureAwait(false);
        }

        return order;
    }
}
