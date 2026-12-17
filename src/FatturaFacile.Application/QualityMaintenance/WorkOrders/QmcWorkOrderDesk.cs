// <copyright file="QmcWorkOrderDesk.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.QualityMaintenance.WorkOrders;

/// <summary>The work orders handled by the technicians: loading, their quality data and their description.</summary>
/// <param name="orders">The work orders.</param>
/// <param name="details">The work order details.</param>
/// <param name="technicians">The technicians.</param>
/// <param name="book">The work order book.</param>
public sealed class QmcWorkOrderDesk(
    IRepository<MaintenanceWorkOrder> orders,
    IRepository<QmcWorkOrderDetail> details,
    IRepository<QmcWorkOrderTechnician> technicians,
    QmcWorkOrderBook book)
{
    /// <summary>Loads a work order.</summary>
    /// <param name="id">The work order.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The work order found.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">When it does not exist.</exception>
    public async Task<MaintenanceWorkOrder> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await orders.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw AssetManagementErrors.WorkOrderNotFound();

    /// <summary>Loads a work order that is neither completed nor cancelled.</summary>
    /// <param name="id">The open work order.</param>
    /// <param name="cancellationToken">Cancels the load.</param>
    /// <returns>The work order, still open.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">When it is completed or cancelled.</exception>
    public async Task<MaintenanceWorkOrder> RequireOpenAsync(Guid id, CancellationToken cancellationToken)
    {
        var order = await RequireAsync(id, cancellationToken).ConfigureAwait(false);
        return MaintenanceStatuses.IsClosed(order.Status) ? throw AssetManagementErrors.WorkOrderClosed(order.WorkOrderNumber, order.Status) : order;
    }

    /// <summary>Loads the quality data of a work order, adding them for one opened by the asset module; the caller saves.</summary>
    /// <param name="order">The work order.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The data.</returns>
    public Task<QmcWorkOrderDetail> DetailAsync(MaintenanceWorkOrder order, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        return DetailCoreAsync(order, cancellationToken);
    }

    /// <summary>Sets the technicians of a work order; the caller saves.</summary>
    /// <param name="workOrderId">The work order.</param>
    /// <param name="userIds">The technicians wanted.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>A task.</returns>
    public Task SetTechniciansAsync(Guid workOrderId, IEnumerable<Guid> userIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(userIds);
        return SetTechniciansCoreAsync(workOrderId, [.. userIds.Distinct()], cancellationToken);
    }

    /// <summary>Describes a work order with its tasks and parts.</summary>
    /// <param name="order">The work order.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The description.</returns>
    public async Task<QmcWorkOrderDto> DescribeAsync(MaintenanceWorkOrder order, CancellationToken cancellationToken) =>
        (await book.DescribeAsync([order], full: true, cancellationToken).ConfigureAwait(false))[0];

    private async Task<QmcWorkOrderDetail> DetailCoreAsync(MaintenanceWorkOrder order, CancellationToken cancellationToken)
    {
        var id = order.Id;
        var rows = await details.ListAsync(x => x.WorkOrderId == id, cancellationToken).ConfigureAwait(false);
        if (rows.Count > 0)
        {
            return rows[0];
        }

        var detail = new QmcWorkOrderDetail
        {
            WorkOrderId = id,
            Kind = QmcWorkOrderKinds.OfType(order.MaintenanceType),
            StopsAsset = string.Equals(order.MaintenanceType, "corrective", StringComparison.Ordinal) || string.Equals(order.MaintenanceType, "emergency", StringComparison.Ordinal),
        };
        await details.AddAsync(detail, cancellationToken).ConfigureAwait(false);
        return detail;
    }

    private async Task SetTechniciansCoreAsync(Guid workOrderId, List<Guid> userIds, CancellationToken cancellationToken)
    {
        var present = await technicians.ListAsync(x => x.WorkOrderId == workOrderId, cancellationToken).ConfigureAwait(false);
        foreach (var row in present.Where(x => !userIds.Contains(x.UserId)))
        {
            technicians.Remove(row);
        }

        foreach (var userId in userIds.Where(x => present.All(p => p.UserId != x)))
        {
            await technicians.AddAsync(new QmcWorkOrderTechnician { WorkOrderId = workOrderId, UserId = userId }, cancellationToken).ConfigureAwait(false);
        }
    }
}
