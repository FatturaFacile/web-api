// <copyright file="CmmsWorkOrderSelection.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Cmms;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Cmms.WorkOrders;

/// <summary>Builds the query of the work order list.</summary>
/// <param name="orders">The work orders.</param>
/// <param name="qualityDetails">The titles and statuses.</param>
/// <param name="details">The CMMS work order details.</param>
/// <param name="calendar">The company calendar.</param>
public sealed class CmmsWorkOrderSelection(
    IRepository<MaintenanceWorkOrder> orders,
    IRepository<QmcWorkOrderDetail> qualityDetails,
    IRepository<CmmsWorkOrderDetail> details,
    ITenantCalendar calendar)
{
    /// <summary>Selects the work orders, the most urgent and newest first.</summary>
    /// <param name="filters">The filters.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The query.</returns>
    public Task<IQueryable<MaintenanceWorkOrder>> SelectAsync(CmmsWorkOrderFilters filters, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filters);
        return SelectCoreAsync(filters, cancellationToken);
    }

    private static IQueryable<MaintenanceWorkOrder> OfType(IQueryable<MaintenanceWorkOrder> query, string type) => type switch
    {
        CmmsWorkOrderVocabulary.Predictive => query.Where(x => x.MaintenanceType == "predictive" || x.MaintenanceType == "condition_based"),
        CmmsWorkOrderVocabulary.Corrective => query.Where(x => x.MaintenanceType == "corrective" || x.MaintenanceType == "emergency"),
        CmmsWorkOrderVocabulary.Preventive => query.Where(x => x.MaintenanceType != "predictive" && x.MaintenanceType != "condition_based"
            && x.MaintenanceType != "corrective" && x.MaintenanceType != "emergency"),
        _ => query.Take(0),
    };

    [SuppressMessage("Globalization", "CA1304:Specify CultureInfo", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Usage", "MA0001:StringComparison is missing", Justification = "The expression is translated to SQL by EF Core.")]
    private IQueryable<MaintenanceWorkOrder> Search(IQueryable<MaintenanceWorkOrder> query, string term)
    {
        var titled = qualityDetails.Query().Where(x => x.Title != null && x.Title.ToLower().Contains(term)).Select(x => x.WorkOrderId);
        return query.Where(x => x.WorkOrderNumber.ToLower().Contains(term) || titled.Contains(x.Id));
    }

    private IQueryable<Guid> WithExtended(string status) => qualityDetails.Query().Where(x => x.ExtendedStatus == status).Select(x => x.WorkOrderId);

    private IQueryable<MaintenanceWorkOrder> InStatus(IQueryable<MaintenanceWorkOrder> query, string status)
    {
        var waiting = query.Where(x => x.Status == MaintenanceStatuses.Scheduled || x.Status == MaintenanceStatuses.PendingApproval);
        var drafts = WithExtended(CmmsWorkOrderVocabulary.Draft);
        var opened = WithExtended(CmmsWorkOrderVocabulary.Open);
        var parts = WithExtended(CmmsWorkOrderVocabulary.WaitingParts);
        var verified = WithExtended("verified");
        return status switch
        {
            CmmsWorkOrderVocabulary.Draft => waiting.Where(x => drafts.Contains(x.Id)),
            CmmsWorkOrderVocabulary.Open => waiting.Where(x => opened.Contains(x.Id)),
            CmmsWorkOrderVocabulary.Scheduled => waiting.Where(x => !drafts.Contains(x.Id) && !opened.Contains(x.Id)),
            CmmsWorkOrderVocabulary.InProgress => query.Where(x => x.Status == MaintenanceStatuses.InProgress && !parts.Contains(x.Id)),
            CmmsWorkOrderVocabulary.WaitingParts => query.Where(x => x.Status == MaintenanceStatuses.InProgress && parts.Contains(x.Id)),
            CmmsWorkOrderVocabulary.Completed => query.Where(x => x.Status == MaintenanceStatuses.Completed && !verified.Contains(x.Id)),
            CmmsWorkOrderVocabulary.Closed => query.Where(x => x.Status == MaintenanceStatuses.Completed && verified.Contains(x.Id)),
            CmmsWorkOrderVocabulary.Cancelled => query.Where(x => x.Status == MaintenanceStatuses.Cancelled),
            _ => query.Take(0),
        };
    }

    private async Task<IQueryable<MaintenanceWorkOrder>> SelectCoreAsync(CmmsWorkOrderFilters filters, CancellationToken cancellationToken)
    {
        var query = orders.Query();
        if (filters.Type is { } type)
        {
            query = OfType(query, type);
        }

        if (filters.Status is { } status)
        {
            query = InStatus(query, status);
        }

        if (filters.Priority is { } priority)
        {
            var stored = CmmsPlanVocabulary.ToOrderPriority(priority);
            query = query.Where(x => x.Priority == stored);
        }

        if (filters.AssetId is { } asset)
        {
            query = query.Where(x => x.AssetId == asset);
        }

        if (filters.PlanId is { } plan)
        {
            query = query.Where(x => x.PlanId == plan);
        }

        if (filters.AssignedToUserId is { } user)
        {
            var assigned = details.Query().Where(x => x.AssignedToUserId == user).Select(x => x.WorkOrderId);
            query = query.Where(x => assigned.Contains(x.Id));
        }

        if (filters.From is { } from)
        {
            var start = from.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            query = query.Where(x => x.CreatedAt >= start);
        }

        if (filters.To is { } to)
        {
            var end = to.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            query = query.Where(x => x.CreatedAt < end);
        }

        if (filters.Overdue)
        {
            var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
            var open = MaintenanceStatuses.Open;
            var own = details.Query().Select(x => x.WorkOrderId);
            var late = details.Query().Where(x => x.DueDate < today).Select(x => x.WorkOrderId);
            query = query.Where(x => open.Contains(x.Status) && (late.Contains(x.Id) || (!own.Contains(x.Id) && x.ScheduledDate < today)));
        }

        if (filters.Search is { } search)
        {
            query = Search(query, search.Trim().ToLowerInvariant());
        }

        return query
            .OrderBy(x => x.Priority == "critical" ? 0 : x.Priority == "high" ? 1 : x.Priority == "medium" ? 2 : 3)
            .ThenByDescending(x => x.CreatedAt);
    }
}
