// <copyright file="QmcWorkOrderSelection.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.QualityMaintenance.WorkOrders;

/// <summary>Selects and orders the work orders of a list or board.</summary>
/// <param name="orders">The work orders.</param>
/// <param name="details">The work order details.</param>
/// <param name="technicians">The technicians.</param>
/// <param name="calendar">The calendar of the company.</param>
public sealed class QmcWorkOrderSelection(
    IRepository<MaintenanceWorkOrder> orders,
    IRepository<QmcWorkOrderDetail> details,
    IRepository<QmcWorkOrderTechnician> technicians,
    ITenantCalendar calendar)
{
    /// <summary>Builds the query of the filtered work orders.</summary>
    /// <param name="filters">The filters.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The ordered query.</returns>
    public Task<IQueryable<MaintenanceWorkOrder>> QueryAsync(QmcWorkOrderFilters filters, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filters);
        return QueryCoreAsync(filters, cancellationToken);
    }

    [SuppressMessage("Globalization", "CA1304:Specify CultureInfo", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Usage", "MA0001:StringComparison is missing", Justification = "The expression is translated to SQL by EF Core.")]
    private IQueryable<MaintenanceWorkOrder> Search(IQueryable<MaintenanceWorkOrder> query, string term)
    {
        var titled = details.Query().Where(x => x.Title != null && x.Title.ToLower().Contains(term)).Select(x => x.WorkOrderId);
        return query.Where(x => x.WorkOrderNumber.ToLower().Contains(term)
            || (x.ProblemDescription != null && x.ProblemDescription.ToLower().Contains(term))
            || titled.Contains(x.Id));
    }

    private IQueryable<MaintenanceWorkOrder> OfStatus(IQueryable<MaintenanceWorkOrder> query, string status)
    {
        var verified = Marked("verified");
        var waiting = Marked("waiting_parts");
        var draft = Marked("draft");
        return status switch
        {
            "cancelled" => query.Where(x => x.Status == MaintenanceStatuses.Cancelled),
            "completed" => query.Where(x => x.Status == MaintenanceStatuses.Completed && !verified.Contains(x.Id)),
            "verified" => query.Where(x => x.Status == MaintenanceStatuses.Completed && verified.Contains(x.Id)),
            "in_progress" => query.Where(x => x.Status == MaintenanceStatuses.InProgress && !waiting.Contains(x.Id)),
            "waiting_parts" => query.Where(x => x.Status == MaintenanceStatuses.InProgress && waiting.Contains(x.Id)),
            "draft" => query.Where(x => (x.Status == MaintenanceStatuses.Scheduled || x.Status == MaintenanceStatuses.PendingApproval) && draft.Contains(x.Id)),
            "scheduled" => query.Where(x => (x.Status == MaintenanceStatuses.Scheduled || x.Status == MaintenanceStatuses.PendingApproval) && !draft.Contains(x.Id)),
            _ => query.Take(0),
        };
    }

    private IQueryable<Guid> Marked(string extendedStatus) => details.Query().Where(x => x.ExtendedStatus == extendedStatus).Select(x => x.WorkOrderId);

    private IQueryable<MaintenanceWorkOrder> OfKind(IQueryable<MaintenanceWorkOrder> query, string kind)
    {
        var matching = details.Query().Where(x => x.Kind == kind).Select(x => x.WorkOrderId);
        var described = details.Query().Select(x => x.WorkOrderId);
        var types = QmcWorkOrderKinds.TypesOf(kind);
        return query.Where(x => matching.Contains(x.Id) || (!described.Contains(x.Id) && types.Contains(x.MaintenanceType)));
    }

    private async Task<IQueryable<MaintenanceWorkOrder>> QueryCoreAsync(QmcWorkOrderFilters filters, CancellationToken cancellationToken)
    {
        var query = orders.Query();
        if (filters.Priority is { } priority)
        {
            query = query.Where(x => x.Priority == priority);
        }

        if (filters.AssetId is { } asset)
        {
            query = query.Where(x => x.AssetId == asset);
        }

        if (filters.Kind is { } kind)
        {
            query = OfKind(query, kind);
        }

        if (filters.Status is { } status)
        {
            query = OfStatus(query, status);
        }

        if (filters.AssigneeId is { } assignee)
        {
            var joined = technicians.Query().Where(x => x.UserId == assignee).Select(x => x.WorkOrderId);
            query = query.Where(x => x.AssignedTechnicianId == assignee || joined.Contains(x.Id));
        }

        if (filters.From is { } from)
        {
            query = query.Where(x => x.ScheduledDate >= from);
        }

        if (filters.To is { } to)
        {
            query = query.Where(x => x.ScheduledDate <= to);
        }

        if (filters.Overdue)
        {
            var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
            var statuses = MaintenanceStatuses.Open;
            query = query.Where(x => statuses.Contains(x.Status) && x.ScheduledDate < today);
        }

        if (filters.Search is { } search)
        {
            query = Search(query, search.Trim().ToLowerInvariant());
        }

        return query.OrderBy(x => x.ScheduledDate).ThenByDescending(x => x.CreatedAt);
    }
}
