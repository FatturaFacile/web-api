// <copyright file="DockBooking.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DockScheduling;

/// <summary>
/// A dock scheduling appointment with its carrier, cargo, yard movement and dwell data. A confirmed slot is mirrored on the WMS dock calendar
/// through <see cref="WmsAppointmentId"/>.
/// </summary>
public sealed class DockBooking : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>Gets or sets the tenant id.</summary>
    public Guid? TenantId { get; set; }

    /// <summary>Gets or sets the company id.</summary>
    public Guid? CompanyId { get; set; }

    /// <summary>Gets or sets the warehouse id.</summary>
    public Guid WarehouseId { get; set; }

    /// <summary>Gets or sets the dock door id.</summary>
    public Guid? DockDoorId { get; set; }

    /// <summary>Gets or sets the wms appointment id.</summary>
    public Guid? WmsAppointmentId { get; set; }

    /// <summary>Gets or sets the booking reference.</summary>
    public string BookingReference { get; set; } = string.Empty;

    /// <summary>Gets or sets the reference type.</summary>
    public string ReferenceType { get; set; } = DockStatuses.Manual;

    /// <summary>Gets or sets the reference id.</summary>
    public Guid? ReferenceId { get; set; }

    /// <summary>Gets or sets the reference number.</summary>
    public string? ReferenceNumber { get; set; }

    /// <summary>Gets or sets the direction.</summary>
    public string Direction { get; set; } = "inbound";

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = DockStatuses.PendingCarrier;

    /// <summary>Gets or sets the scheduled start at.</summary>
    public DateTime? ScheduledStartAt { get; set; }

    /// <summary>Gets or sets the scheduled end at.</summary>
    public DateTime? ScheduledEndAt { get; set; }

    /// <summary>Gets or sets the duration minutes.</summary>
    public int DurationMinutes { get; set; }

    /// <summary>Gets or sets the pallet count.</summary>
    public int PalletCount { get; set; }

    /// <summary>Gets or sets the parcel count.</summary>
    public int ParcelCount { get; set; }

    /// <summary>Gets or sets the cargo notes.</summary>
    public string? CargoNotes { get; set; }

    /// <summary>Gets or sets a value indicating whether requires cold chain.</summary>
    public bool RequiresColdChain { get; set; }

    /// <summary>Gets or sets the equipment.</summary>
    public string? Equipment { get; set; }

    /// <summary>Gets or sets the adr items.</summary>
    public string? AdrItems { get; set; }

    /// <summary>Gets or sets the adr assessment.</summary>
    public string? AdrAssessment { get; set; }

    /// <summary>Gets or sets the adr checked at.</summary>
    public DateTime? AdrCheckedAt { get; set; }

    /// <summary>Gets or sets the carrier company name.</summary>
    public string? CarrierCompanyName { get; set; }

    /// <summary>Gets or sets the tractor plate.</summary>
    public string? TractorPlate { get; set; }

    /// <summary>Gets or sets the trailer plate.</summary>
    public string? TrailerPlate { get; set; }

    /// <summary>Gets or sets the driver name.</summary>
    public string? DriverName { get; set; }

    /// <summary>Gets or sets the driver phone.</summary>
    public string? DriverPhone { get; set; }

    /// <summary>Gets or sets the driver email.</summary>
    public string? DriverEmail { get; set; }

    /// <summary>Gets or sets the driver language.</summary>
    public string DriverLanguage { get; set; } = "en";

    /// <summary>Gets or sets the cancellation reason.</summary>
    public string? CancellationReason { get; set; }

    /// <summary>Gets or sets the token hash.</summary>
    public string? TokenHash { get; set; }

    /// <summary>Gets or sets the token expires at.</summary>
    public DateTime? TokenExpiresAt { get; set; }

    /// <summary>Gets or sets the qr access code.</summary>
    public string? QrAccessCode { get; set; }

    /// <summary>Gets or sets the waiting bay.</summary>
    public string? WaitingBay { get; set; }

    /// <summary>Gets or sets the called dock door id.</summary>
    public Guid? CalledDockDoorId { get; set; }

    /// <summary>Gets or sets the gate check in at.</summary>
    public DateTime? GateCheckInAt { get; set; }

    /// <summary>Gets or sets the called to dock at.</summary>
    public DateTime? CalledToDockAt { get; set; }

    /// <summary>Gets or sets the operations started at.</summary>
    public DateTime? OperationsStartedAt { get; set; }

    /// <summary>Gets or sets the operations completed at.</summary>
    public DateTime? OperationsCompletedAt { get; set; }

    /// <summary>Gets or sets the gate exit at.</summary>
    public DateTime? GateExitAt { get; set; }

    /// <summary>Gets or sets the safety data.</summary>
    public string? SafetyData { get; set; }

    /// <summary>Gets or sets the notification log.</summary>
    public string? NotificationLog { get; set; }

    /// <summary>Gets or sets the grace period minutes.</summary>
    public int? GracePeriodMinutes { get; set; }

    /// <summary>Gets or sets the force majeure reason.</summary>
    public string? ForceMajeureReason { get; set; }

    /// <summary>Assign tenant.</summary>
    /// <param name="tenantId">The tenant id.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Assign company.</summary>
    /// <param name="companyId">The company id.</param>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
