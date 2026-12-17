// <copyright file="CmmsWorkOrderDesk.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Application.Cmms.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Cmms;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.Cmms.WorkOrders;

/// <summary>Loads work orders, their companion records and their costs.</summary>
/// <param name="orders">The work orders.</param>
/// <param name="qualityDetails">The titles, statuses and causes.</param>
/// <param name="details">The CMMS work order details.</param>
/// <param name="timeLogs">The labour.</param>
/// <param name="employees">The employees, for the hourly cost of the technician.</param>
/// <param name="book">The work order reader.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="options">The settings.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class CmmsWorkOrderDesk(
    IRepository<MaintenanceWorkOrder> orders,
    IRepository<QmcWorkOrderDetail> qualityDetails,
    IRepository<CmmsWorkOrderDetail> details,
    IRepository<CmmsWorkOrderTimeLog> timeLogs,
    IRepository<Employee> employees,
    CmmsWorkOrderBook book,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork,
    IOptions<CmmsOptions> options)
{
    /// <summary>Gets the booked minutes between two times, at least one.</summary>
    /// <param name="start">The start.</param>
    /// <param name="end">The end.</param>
    /// <returns>The minutes.</returns>
    public static int Minutes(DateTime start, DateTime end) => Math.Max(1, (int)Math.Round((end - start).Duration().TotalMinutes, MidpointRounding.AwayFromZero));

    /// <summary>Loads a work order.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The work order.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">It does not exist.</exception>
    public async Task<MaintenanceWorkOrder> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await orders.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw AssetManagementErrors.WorkOrderNotFound();

    /// <summary>Loads a work order whose content can still change.</summary>
    /// <param name="id">The identifier of the open order.</param>
    /// <param name="cancellationToken">Cancels the load.</param>
    /// <returns>The work order, still open.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">It is completed, closed or cancelled.</exception>
    public async Task<MaintenanceWorkOrder> RequireEditableAsync(Guid id, CancellationToken cancellationToken)
    {
        var order = await RequireAsync(id, cancellationToken).ConfigureAwait(false);
        var status = await StatusAsync(order, cancellationToken).ConfigureAwait(false);
        return CmmsWorkOrderVocabulary.IsEditable(status) ? order : throw CmmsErrors.WorkOrderNotEditable(status);
    }

    /// <summary>Gets the CMMS status of a work order.</summary>
    /// <param name="order">The work order.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The status.</returns>
    public Task<string> StatusAsync(MaintenanceWorkOrder order, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        return StatusCoreAsync(order, cancellationToken);
    }

    /// <summary>Gets the quality data of a work order, adding and saving them for one opened elsewhere.</summary>
    /// <param name="order">The work order.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The data.</returns>
    public Task<QmcWorkOrderDetail> QualityAsync(MaintenanceWorkOrder order, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        return QualityCoreAsync(order, cancellationToken);
    }

    /// <summary>Gets the CMMS data of a work order, adding and saving them for one opened elsewhere.</summary>
    /// <param name="order">The work order.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The CMMS data.</returns>
    public Task<CmmsWorkOrderDetail> DetailAsync(MaintenanceWorkOrder order, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        return DetailCoreAsync(order, cancellationToken);
    }

    /// <summary>Recomputes the labour and total cost from the booked minutes and saves.</summary>
    /// <param name="order">The work order.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>A task.</returns>
    public Task RecalculateAsync(MaintenanceWorkOrder order, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        return RecalculateCoreAsync(order, cancellationToken);
    }

    /// <summary>Ends the running timers of a work order; the caller saves.</summary>
    /// <param name="workOrderId">The work order.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>A task.</returns>
    public async Task StopTimersAsync(Guid workOrderId, CancellationToken cancellationToken)
    {
        foreach (var log in await timeLogs.ListAsync(x => x.WorkOrderId == workOrderId && x.EndedAt == null, cancellationToken).ConfigureAwait(false))
        {
            CloseLog(log);
        }
    }

    /// <summary>Ends a running timer; the caller saves.</summary>
    /// <param name="log">The labour.</param>
    public void CloseLog(CmmsWorkOrderTimeLog log)
    {
        ArgumentNullException.ThrowIfNull(log);
        log.EndedAt = clock.UtcNow;
        log.Minutes = Minutes(log.StartedAt, clock.UtcNow);
        timeLogs.Update(log);
    }

    /// <summary>Saves and describes a work order.</summary>
    /// <param name="order">The work order.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The description.</returns>
    public async Task<CmmsWorkOrderSheetDto> SaveAndDescribeAsync(MaintenanceWorkOrder order, CancellationToken cancellationToken)
    {
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(order, cancellationToken).ConfigureAwait(false);
    }

    private async Task<string> StatusCoreAsync(MaintenanceWorkOrder order, CancellationToken cancellationToken)
    {
        var id = order.Id;
        var rows = await qualityDetails.ListAsync(x => x.WorkOrderId == id, cancellationToken).ConfigureAwait(false);
        return CmmsWorkOrderVocabulary.Status(order.Status, rows.Count > 0 ? rows[0].ExtendedStatus : null);
    }

    private async Task<QmcWorkOrderDetail> QualityCoreAsync(MaintenanceWorkOrder order, CancellationToken cancellationToken)
    {
        var id = order.Id;
        var rows = await qualityDetails.ListAsync(x => x.WorkOrderId == id, cancellationToken).ConfigureAwait(false);
        if (rows.Count > 0)
        {
            return rows[0];
        }

        var created = new QmcWorkOrderDetail { WorkOrderId = id, Kind = CmmsWorkOrderVocabulary.Type(order.MaintenanceType) };
        await qualityDetails.AddAsync(created, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return created;
    }

    private async Task<CmmsWorkOrderDetail> DetailCoreAsync(MaintenanceWorkOrder order, CancellationToken cancellationToken)
    {
        var id = order.Id;
        var rows = await details.ListAsync(x => x.WorkOrderId == id, cancellationToken).ConfigureAwait(false);
        if (rows.Count > 0)
        {
            return rows[0];
        }

        var created = new CmmsWorkOrderDetail { WorkOrderId = id, DueDate = order.ScheduledDate };
        await details.AddAsync(created, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return created;
    }

    private async Task RecalculateCoreAsync(MaintenanceWorkOrder order, CancellationToken cancellationToken)
    {
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var id = order.Id;
        var minutes = (await timeLogs.ListAsync(x => x.WorkOrderId == id, cancellationToken).ConfigureAwait(false)).Sum(x => x.Minutes);

        // Without booked time the labour cost another module recorded stays.
        if (minutes > 0)
        {
            var rate = options.Value.DefaultHourlyLaborRate;
            if (order.AssignedTechnicianId is { } technician)
            {
                var own = await employees.ListAsync(x => x.UserId == technician && x.HourlyCostRate > 0m, cancellationToken).ConfigureAwait(false);
                rate = own.Count > 0 ? own[0].HourlyCostRate : rate;
            }

            order.LaborCost = AssetFormat.Round2(minutes / 60m * rate);
        }

        order.TotalCost = AssetFormat.Round2(order.LaborCost + order.PartsCost + order.ExternalServiceCost);
        orders.Update(order);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
