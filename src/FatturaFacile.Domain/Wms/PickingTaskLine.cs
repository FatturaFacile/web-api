// <copyright file="PickingTaskLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// One stop of a pick task, table "picking_task_lines" (Laravel "PickingTaskLine"). A batch stop has no order of its own: the orders
/// it serves are in the <see cref="PickingTaskLineAllocation"/> rows.
/// </summary>
public sealed class PickingTaskLine : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PickingTaskLine"/> class.
    /// </summary>
    /// <param name="pickingTaskId">The task.</param>
    /// <param name="pickingWaveId">The wave.</param>
    /// <param name="stockItemId">The stock item.</param>
    /// <param name="sourceBinId">The bin to take from.</param>
    /// <param name="quantityRequested">The quantity to take.</param>
    public PickingTaskLine(Guid pickingTaskId, Guid pickingWaveId, Guid stockItemId, Guid sourceBinId, decimal quantityRequested)
    {
        PickingTaskId = pickingTaskId;
        PickingWaveId = pickingWaveId;
        StockItemId = stockItemId;
        SourceBinId = sourceBinId;
        QuantityRequested = quantityRequested;
    }

    private PickingTaskLine()
    {
    }

    /// <inheritdoc />
    public Guid? TenantId { get; private set; }

    /// <inheritdoc />
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the task.</summary>
    public Guid PickingTaskId { get; }

    /// <summary>Gets the wave.</summary>
    public Guid PickingWaveId { get; }

    /// <summary>Gets the sales order of a single-order stop.</summary>
    public Guid? SalesOrderId { get; private set; }

    /// <summary>Gets the sales order line of a single-order stop.</summary>
    public Guid? SalesOrderItemId { get; private set; }

    /// <summary>Gets the product.</summary>
    public Guid ProductId { get; private set; }

    /// <summary>Gets the stock item.</summary>
    public Guid StockItemId { get; }

    /// <summary>Gets the lot.</summary>
    public Guid? LotId { get; private set; }

    /// <summary>Gets the bin to take from.</summary>
    public Guid SourceBinId { get; }

    /// <summary>Gets the cart compartment the goods go to.</summary>
    public Guid? TargetCartSlotId { get; private set; }

    /// <summary>Gets the position in the walk.</summary>
    public int RouteSequence { get; private set; }

    /// <summary>Gets the walk from the previous stop, in meters.</summary>
    public decimal StepDistanceMeters { get; private set; }

    /// <summary>Gets the quantity to take.</summary>
    public decimal QuantityRequested { get; }

    /// <summary>Gets the quantity taken.</summary>
    public decimal QuantityPicked { get; }

    /// <summary>Gets the status.</summary>
    public string Status { get; } = WmsPickingItemStatuses.Pending;

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc />
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>Records what the stop serves.</summary>
    /// <param name="productId">The product.</param>
    /// <param name="lotId">The lot.</param>
    /// <param name="salesOrderId">The sales order.</param>
    /// <param name="salesOrderItemId">The sales order line.</param>
    public void Serve(Guid productId, Guid? lotId, Guid? salesOrderId, Guid? salesOrderItemId)
    {
        ProductId = productId;
        LotId = lotId;
        SalesOrderId = salesOrderId;
        SalesOrderItemId = salesOrderItemId;
    }

    /// <summary>Records the position in the walk.</summary>
    /// <param name="sequence">The position.</param>
    /// <param name="stepDistance">The walk from the previous stop.</param>
    public void Routed(int sequence, decimal stepDistance)
    {
        RouteSequence = sequence;
        StepDistanceMeters = stepDistance;
    }

    /// <summary>Sets the cart compartment.</summary>
    /// <param name="slotId">The compartment.</param>
    public void Target(Guid? slotId) => TargetCartSlotId = slotId;
}
