// <copyright file="PackingSession.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// A packing session at a packing station. The packing workbench routes extend it.
/// </summary>
public sealed class PackingSession : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PackingSession"/> class.
    /// </summary>
    /// <param name="packingStationId">The packing station.</param>
    public PackingSession(Guid packingStationId)
    {
        PackingStationId = packingStationId;
        Status = WmsPackingSessionStatuses.Open;
    }

    private PackingSession()
    {
        Status = WmsPackingSessionStatuses.Open;
    }

    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the company.</summary>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the packing station.</summary>
    public Guid PackingStationId { get; }

    /// <summary>Gets the picking wave the session packs.</summary>
    public Guid? PickingWaveId { get; private set; }

    /// <summary>Gets the sales order the session packs.</summary>
    public Guid? SalesOrderId { get; private set; }

    /// <summary>Gets the state.</summary>
    public string Status { get; private set; }

    /// <summary>Gets the operator who packs.</summary>
    public Guid? OperatorUserId { get; private set; }

    /// <summary>Gets when the packing started.</summary>
    public DateTime? StartedAt { get; private set; }

    /// <summary>Gets when the session was closed or cancelled.</summary>
    public DateTime? ClosedAt { get; private set; }

    /// <summary>Gets the delivery note issued for the packed order.</summary>
    public Guid? DeliveryNoteId { get; private set; }

    /// <summary>Gets the number of the delivery note.</summary>
    public string? DeliveryNoteNumber { get; private set; }

    /// <summary>Gets the packing list kept when the order was closed, as JSON.</summary>
    public string? PackingListPayload { get; private set; }

    /// <summary>Sets the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Sets the company.</summary>
    /// <param name="companyId">The company.</param>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>Binds the session to the order it packs.</summary>
    /// <param name="pickingWaveId">The picking wave the goods come from.</param>
    /// <param name="salesOrderId">The sales order.</param>
    public void Pack(Guid? pickingWaveId, Guid? salesOrderId)
    {
        PickingWaveId = pickingWaveId;
        SalesOrderId = salesOrderId;
    }

    /// <summary>Closes the session.</summary>
    public void Close() => Status = WmsPackingSessionStatuses.Closed;

    /// <summary>Records who packs and since when.</summary>
    /// <param name="operatorUserId">The operator.</param>
    /// <param name="at">The moment.</param>
    public void Begin(Guid? operatorUserId, DateTime at)
    {
        OperatorUserId = operatorUserId;
        StartedAt = at;
    }

    /// <summary>Marks the session as waiting for weights; only an open session moves.</summary>
    public void Weigh()
    {
        if (string.Equals(Status, WmsPackingSessionStatuses.Open, StringComparison.Ordinal))
        {
            Status = WmsPackingSessionStatuses.Weighing;
        }
    }

    /// <summary>Takes a weighing session back to open.</summary>
    public void Resume()
    {
        if (string.Equals(Status, WmsPackingSessionStatuses.Weighing, StringComparison.Ordinal))
        {
            Status = WmsPackingSessionStatuses.Open;
        }
    }

    /// <summary>Closes the session with the delivery note of the packed order.</summary>
    /// <param name="deliveryNoteId">The delivery note.</param>
    /// <param name="deliveryNoteNumber">The number of the delivery note.</param>
    /// <param name="at">The moment.</param>
    public void Finish(Guid deliveryNoteId, string? deliveryNoteNumber, DateTime at)
    {
        Status = WmsPackingSessionStatuses.Closed;
        ClosedAt = at;
        DeliveryNoteId = deliveryNoteId;
        DeliveryNoteNumber = deliveryNoteNumber;
    }

    /// <summary>Keeps the packing list of the closed order.</summary>
    /// <param name="payload">The packing list as JSON.</param>
    public void KeepPackingList(string payload) => PackingListPayload = payload;

    /// <summary>Cancels the session.</summary>
    /// <param name="at">The moment.</param>
    public void Cancel(DateTime at)
    {
        Status = WmsPackingSessionStatuses.Cancelled;
        ClosedAt = at;
    }
}
