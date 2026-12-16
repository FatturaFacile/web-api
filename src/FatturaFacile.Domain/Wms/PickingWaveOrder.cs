// <copyright file="PickingWaveOrder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// A sales order inside a picking wave, table "picking_wave_orders" (Laravel "PickingWaveOrder").
/// </summary>
public sealed class PickingWaveOrder : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PickingWaveOrder"/> class.
    /// </summary>
    /// <param name="pickingWaveId">The wave.</param>
    /// <param name="salesOrderId">The sales order.</param>
    /// <param name="sequenceNo">The position in the wave, from 1.</param>
    /// <param name="toteBarcode">The barcode of the tote.</param>
    public PickingWaveOrder(Guid pickingWaveId, Guid salesOrderId, int sequenceNo, string toteBarcode)
    {
        PickingWaveId = pickingWaveId;
        SalesOrderId = salesOrderId;
        SequenceNo = sequenceNo;
        ToteBarcode = toteBarcode;
    }

    private PickingWaveOrder()
    {
        ToteBarcode = string.Empty;
    }

    /// <inheritdoc />
    public Guid? TenantId { get; private set; }

    /// <inheritdoc />
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the wave.</summary>
    public Guid PickingWaveId { get; }

    /// <summary>Gets the sales order.</summary>
    public Guid SalesOrderId { get; }

    /// <summary>Gets the position in the wave.</summary>
    public int SequenceNo { get; }

    /// <summary>Gets the barcode of the tote.</summary>
    public string ToteBarcode { get; }

    /// <summary>Gets the code of the cart compartment.</summary>
    public string? CartSlotCode { get; private set; }

    /// <summary>Gets the cart compartment.</summary>
    public Guid? PickingCartSlotId { get; private set; }

    /// <summary>Gets the status.</summary>
    public string Status { get; private set; } = WmsPickingItemStatuses.Pending;

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc />
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>Moves the order to a status of the picking progress.</summary>
    /// <param name="status">The status.</param>
    public void Advance(string status) => Status = status;

    /// <summary>Puts the order in a cart compartment.</summary>
    /// <param name="slotId">The compartment.</param>
    /// <param name="slotCode">Its code.</param>
    public void Seat(Guid? slotId, string? slotCode)
    {
        PickingCartSlotId = slotId;
        CartSlotCode = slotCode;
    }
}
