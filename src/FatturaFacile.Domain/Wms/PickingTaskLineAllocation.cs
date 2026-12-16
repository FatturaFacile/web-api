// <copyright file="PickingTaskLineAllocation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// The share of one sales order line in a batch stop, table "picking_task_line_allocations" (Laravel "PickingTaskLineAllocation").
/// </summary>
public sealed class PickingTaskLineAllocation : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PickingTaskLineAllocation"/> class.
    /// </summary>
    /// <param name="pickingTaskLineId">The stop.</param>
    /// <param name="salesOrderId">The sales order.</param>
    /// <param name="salesOrderItemId">The sales order line.</param>
    /// <param name="quantity">The share.</param>
    public PickingTaskLineAllocation(Guid pickingTaskLineId, Guid salesOrderId, Guid salesOrderItemId, decimal quantity)
    {
        PickingTaskLineId = pickingTaskLineId;
        SalesOrderId = salesOrderId;
        SalesOrderItemId = salesOrderItemId;
        Quantity = quantity;
    }

    private PickingTaskLineAllocation()
    {
    }

    /// <inheritdoc />
    public Guid? TenantId { get; private set; }

    /// <inheritdoc />
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the stop.</summary>
    public Guid PickingTaskLineId { get; }

    /// <summary>Gets the sales order.</summary>
    public Guid SalesOrderId { get; }

    /// <summary>Gets the sales order line.</summary>
    public Guid SalesOrderItemId { get; }

    /// <summary>Gets the order inside the wave.</summary>
    public Guid? PickingWaveOrderId { get; private set; }

    /// <summary>Gets the cart compartment.</summary>
    public Guid? TargetCartSlotId { get; private set; }

    /// <summary>Gets the share.</summary>
    public decimal Quantity { get; }

    /// <summary>Gets the quantity taken.</summary>
    public decimal QuantityPicked { get; private set; }

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc />
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>Records what was taken for the share.</summary>
    /// <param name="taken">The quantity taken.</param>
    public void Picked(decimal taken) => QuantityPicked = taken;

    /// <summary>Links the share to the order of the wave and its compartment.</summary>
    /// <param name="waveOrderId">The order inside the wave.</param>
    /// <param name="slotId">The compartment.</param>
    public void Sort(Guid? waveOrderId, Guid? slotId)
    {
        PickingWaveOrderId = waveOrderId;
        TargetCartSlotId = slotId;
    }
}
