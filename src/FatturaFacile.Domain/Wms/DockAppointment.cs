// <copyright file="DockAppointment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// A carrier slot on a dock door, table "wms_dock_appointments" (Laravel "WmsDockAppointment"). Two active appointments never overlap on
/// the same door.
/// </summary>
public sealed class DockAppointment : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>The longest carrier name.</summary>
    public const int CarrierNameMaxLength = 160;

    /// <summary>The longest reference.</summary>
    public const int ReferenceMaxLength = 100;

    /// <summary>The longest notes.</summary>
    public const int NotesMaxLength = 5000;

    /// <summary>
    /// Initializes a new instance of the <see cref="DockAppointment"/> class.
    /// </summary>
    /// <param name="dockDoorId">The door.</param>
    /// <param name="warehouseId">The warehouse of the door.</param>
    /// <param name="slot">The slot to book.</param>
    public DockAppointment(Guid dockDoorId, Guid warehouseId, DockAppointmentSlot slot)
    {
        DockDoorId = dockDoorId;
        WarehouseId = warehouseId;
        CarrierName = string.Empty;
        Direction = WmsDockDirections.Inbound;
        Status = WmsDockAppointmentStatuses.Scheduled;
        Reschedule(slot);
    }

    /// <summary>Initializes a new instance of the <see cref="DockAppointment"/> class for the persistence layer.</summary>
    private DockAppointment()
    {
        CarrierName = string.Empty;
        Direction = WmsDockDirections.Inbound;
        Status = WmsDockAppointmentStatuses.Scheduled;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the door.</summary>
    public Guid DockDoorId { get; }

    /// <summary>Gets the warehouse of the door.</summary>
    public Guid WarehouseId { get; }

    /// <summary>Gets the carrier name.</summary>
    public string CarrierName { get; private set; }

    /// <summary>Gets the reference of the carrier or the order.</summary>
    public string? Reference { get; private set; }

    /// <summary>Gets the direction (inbound or outbound).</summary>
    public string Direction { get; private set; }

    /// <summary>Gets the start of the slot.</summary>
    public DateTime StartsAt { get; private set; }

    /// <summary>Gets the end of the slot.</summary>
    public DateTime EndsAt { get; private set; }

    /// <summary>Gets the status, see <see cref="WmsDockAppointmentStatuses"/>.</summary>
    public string Status { get; private set; }

    /// <summary>Gets when the carrier checked in.</summary>
    public DateTime? CheckedInAt { get; private set; }

    /// <summary>Gets when the carrier was done.</summary>
    public DateTime? CompletedAt { get; private set; }

    /// <summary>Gets the cross-dock order the slot serves.</summary>
    public Guid? CrossDockOrderId { get; private set; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>Changes the slot of a scheduled appointment.</summary>
    /// <param name="slot">The new slot.</param>
    /// <exception cref="ArgumentOutOfRangeException">The direction is not inbound or outbound, or the slot does not end after it starts.</exception>
    public void Reschedule(DockAppointmentSlot slot)
    {
        ArgumentNullException.ThrowIfNull(slot);
        CarrierName = CatalogText.Required(slot.CarrierName, CarrierNameMaxLength, nameof(slot));
        Reference = CatalogText.Optional(slot.Reference, ReferenceMaxLength, nameof(slot));
        Direction = string.Equals(slot.Direction, WmsDockDirections.Inbound, StringComparison.Ordinal) || string.Equals(slot.Direction, WmsDockDirections.Outbound, StringComparison.Ordinal)
            ? slot.Direction
            : throw new ArgumentOutOfRangeException(nameof(slot), slot.Direction, "An appointment is inbound or outbound.");
        StartsAt = slot.StartsAt;
        EndsAt = slot.EndsAt > slot.StartsAt
            ? slot.EndsAt
            : throw new ArgumentOutOfRangeException(nameof(slot), slot.EndsAt, "The slot must end after it starts.");
        CrossDockOrderId = slot.CrossDockOrderId;
        Notes = CatalogText.Optional(slot.Notes, NotesMaxLength, nameof(slot));
    }

    /// <summary>Records that the carrier arrived.</summary>
    /// <param name="at">When.</param>
    /// <exception cref="InvalidOperationException">The appointment is not scheduled.</exception>
    public void CheckIn(DateTime at)
    {
        Require(WmsDockAppointmentStatuses.Scheduled);
        Status = WmsDockAppointmentStatuses.CheckedIn;
        CheckedInAt = at;
    }

    /// <summary>Records that the carrier is done.</summary>
    /// <param name="at">When.</param>
    /// <exception cref="InvalidOperationException">The carrier is not checked in.</exception>
    public void Complete(DateTime at)
    {
        Require(WmsDockAppointmentStatuses.CheckedIn);
        Status = WmsDockAppointmentStatuses.Completed;
        CompletedAt = at;
    }

    /// <summary>Cancels the booking.</summary>
    /// <exception cref="InvalidOperationException">The appointment is not scheduled.</exception>
    public void Cancel()
    {
        Require(WmsDockAppointmentStatuses.Scheduled);
        Status = WmsDockAppointmentStatuses.Cancelled;
    }

    /// <summary>Records that the carrier never came.</summary>
    /// <exception cref="InvalidOperationException">The appointment is not scheduled.</exception>
    public void MarkNoShow()
    {
        Require(WmsDockAppointmentStatuses.Scheduled);
        Status = WmsDockAppointmentStatuses.NoShow;
    }

    private void Require(string status)
    {
        if (!string.Equals(Status, status, StringComparison.Ordinal))
        {
            throw new InvalidOperationException($"The appointment is {Status}, not {status}.");
        }
    }
}
