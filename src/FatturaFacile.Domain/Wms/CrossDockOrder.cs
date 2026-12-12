// <copyright file="CrossDockOrder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// Goods that go from an inbound receipt to an outbound shipment without being stored, table "wms_cross_dock_orders"
/// (Laravel "WmsCrossDockOrder").
/// </summary>
public sealed class CrossDockOrder : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity, IOptimisticallyLocked
{
    /// <summary>The longest number.</summary>
    public const int NumberMaxLength = 30;

    /// <summary>The longest reference.</summary>
    public const int ReferenceMaxLength = 100;

    /// <summary>The longest notes.</summary>
    public const int NotesMaxLength = 5000;

    /// <summary>
    /// Initializes a new instance of the <see cref="CrossDockOrder"/> class, planned.
    /// </summary>
    /// <param name="warehouseId">The warehouse.</param>
    /// <param name="number">The number.</param>
    /// <param name="header">The editable fields.</param>
    public CrossDockOrder(Guid warehouseId, string number, CrossDockHeader header)
    {
        WarehouseId = warehouseId;
        Number = CatalogText.Required(number, NumberMaxLength, nameof(number));
        InboundReference = string.Empty;
        OutboundReference = string.Empty;
        Status = WmsCrossDockStatuses.Planned;
        Change(header);
    }

    /// <summary>Initializes a new instance of the <see cref="CrossDockOrder"/> class for the persistence layer.</summary>
    private CrossDockOrder()
    {
        Number = string.Empty;
        InboundReference = string.Empty;
        OutboundReference = string.Empty;
        Status = WmsCrossDockStatuses.Planned;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <inheritdoc/>
    public int LockVersion { get; }

    /// <summary>Gets the warehouse.</summary>
    public Guid WarehouseId { get; }

    /// <summary>Gets the number.</summary>
    public string Number { get; }

    /// <summary>Gets the reference of the inbound side.</summary>
    public string InboundReference { get; private set; }

    /// <summary>Gets the reference of the outbound side.</summary>
    public string OutboundReference { get; private set; }

    /// <summary>Gets the inbound dock door.</summary>
    public Guid? InboundDoorId { get; private set; }

    /// <summary>Gets the outbound dock door.</summary>
    public Guid? OutboundDoorId { get; private set; }

    /// <summary>Gets the status, see <see cref="WmsCrossDockStatuses"/>.</summary>
    public string Status { get; private set; }

    /// <summary>Gets when the goods are expected.</summary>
    public DateTime? PlannedInboundAt { get; private set; }

    /// <summary>Gets when the goods should leave.</summary>
    public DateTime? PlannedOutboundAt { get; private set; }

    /// <summary>Gets when the goods arrived.</summary>
    public DateTime? ReceivedAt { get; private set; }

    /// <summary>Gets when the goods left.</summary>
    public DateTime? ShippedAt { get; private set; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; private set; }

    /// <summary>Gets a value indicating whether the load carries dangerous goods.</summary>
    public bool AdrHasDangerousGoods { get; private set; }

    /// <summary>Gets the ADR points total.</summary>
    public decimal AdrTotalPoints { get; private set; }

    /// <summary>Gets a value indicating whether the full ADR rules apply.</summary>
    public bool AdrRequiresFullAdr { get; private set; }

    /// <summary>Gets a value indicating whether the goods must not be loaded together.</summary>
    public bool AdrBlocked { get; private set; }

    /// <summary>Gets the full ADR assessment as JSON.</summary>
    public string? AdrAssessment { get; private set; }

    /// <summary>Gets when the ADR assessment was made.</summary>
    public DateTime? AdrCheckedAt { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>Changes the editable fields.</summary>
    /// <param name="header">The fields.</param>
    public void Change(CrossDockHeader header)
    {
        ArgumentNullException.ThrowIfNull(header);
        InboundReference = CatalogText.Required(header.InboundReference, ReferenceMaxLength, nameof(header));
        OutboundReference = CatalogText.Required(header.OutboundReference, ReferenceMaxLength, nameof(header));
        InboundDoorId = header.InboundDoorId;
        OutboundDoorId = header.OutboundDoorId;
        PlannedInboundAt = header.PlannedInboundAt;
        PlannedOutboundAt = header.PlannedOutboundAt;
        Notes = CatalogText.Optional(header.Notes, NotesMaxLength, nameof(header));
    }

    /// <summary>Records that the inbound goods arrived.</summary>
    /// <param name="at">The current UTC time.</param>
    public void Receive(DateTime at)
    {
        Status = WmsCrossDockStatuses.Received;
        ReceivedAt = at;
    }

    /// <summary>Records that the matched goods left.</summary>
    /// <param name="at">The current UTC time.</param>
    public void Ship(DateTime at)
    {
        Status = WmsCrossDockStatuses.Shipped;
        ShippedAt = at;
    }

    /// <summary>Cancels the order.</summary>
    public void Cancel() => Status = WmsCrossDockStatuses.Cancelled;

    /// <summary>Stores an ADR assessment.</summary>
    /// <param name="adr">The assessment.</param>
    /// <param name="at">The current UTC time.</param>
    public void StoreAdr(CrossDockAdr adr, DateTime at)
    {
        ArgumentNullException.ThrowIfNull(adr);
        AdrHasDangerousGoods = adr.HasDangerousGoods;
        AdrTotalPoints = adr.TotalPoints;
        AdrRequiresFullAdr = adr.RequiresFullAdr;
        AdrBlocked = adr.Blocked;
        AdrAssessment = adr.Assessment;
        AdrCheckedAt = at;
    }
}
