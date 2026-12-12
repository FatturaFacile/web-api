// <copyright file="ScannerDevice.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// A handheld, wearable, RFID reader or phone registered to scan, table "wms_scanner_devices" (Laravel "WmsScannerDevice").
/// </summary>
public sealed class ScannerDevice : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>The longest device id.</summary>
    public const int DeviceUidMaxLength = 80;

    /// <summary>The longest name.</summary>
    public const int NameMaxLength = 120;

    /// <summary>The longest model.</summary>
    public const int ModelMaxLength = 80;

    /// <summary>The longest OS or app version.</summary>
    public const int VersionMaxLength = 40;

    /// <summary>The longest IP address.</summary>
    public const int IpMaxLength = 45;

    /// <summary>
    /// Initializes a new instance of the <see cref="ScannerDevice"/> class.
    /// </summary>
    /// <param name="deviceUid">The unique id of the terminal.</param>
    /// <param name="terms">The terms.</param>
    /// <param name="registeredAt">When the device registered, in UTC.</param>
    public ScannerDevice(string deviceUid, ScannerDeviceTerms terms, DateTime registeredAt)
    {
        DeviceUid = CatalogText.Required(deviceUid, DeviceUidMaxLength, nameof(deviceUid));
        Name = string.Empty;
        VendorDriver = string.Empty;
        Status = WmsScannerStatuses.Active;
        RegisteredAt = registeredAt;
        LastHeartbeatAt = registeredAt;
        Change(terms);
    }

    /// <summary>Initializes a new instance of the <see cref="ScannerDevice"/> class for the persistence layer.</summary>
    private ScannerDevice()
    {
        DeviceUid = string.Empty;
        Name = string.Empty;
        VendorDriver = string.Empty;
        Status = WmsScannerStatuses.Active;
    }

    /// <inheritdoc />
    public Guid? TenantId { get; private set; }

    /// <inheritdoc />
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the unique id of the terminal.</summary>
    public string DeviceUid { get; }

    /// <summary>Gets the name.</summary>
    public string Name { get; private set; }

    /// <summary>Gets the vendor driver.</summary>
    public string VendorDriver { get; private set; }

    /// <summary>Gets the model.</summary>
    public string? Model { get; private set; }

    /// <summary>Gets the operating system version.</summary>
    public string? OsVersion { get; private set; }

    /// <summary>Gets the app version.</summary>
    public string? AppVersion { get; private set; }

    /// <summary>Gets the status.</summary>
    public string Status { get; private set; }

    /// <summary>Gets the warehouse the device is assigned to.</summary>
    public Guid? WarehouseId { get; private set; }

    /// <summary>Gets the warehouse zone the device is assigned to.</summary>
    public Guid? WarehouseZoneId { get; private set; }

    /// <summary>Gets the scanner profile of the device.</summary>
    public Guid? ProfileId { get; private set; }

    /// <summary>Gets the operator the device is assigned to.</summary>
    public Guid? AssignedUserId { get; private set; }

    /// <summary>Gets the battery level in percent.</summary>
    public int? BatteryLevel { get; private set; }

    /// <summary>Gets a value indicating whether the device is charging.</summary>
    public bool IsCharging { get; private set; }

    /// <summary>Gets the reported connectivity.</summary>
    public string? Connectivity { get; private set; }

    /// <summary>Gets the IP address of the last contact.</summary>
    public string? LastIp { get; private set; }

    /// <summary>Gets when the device registered.</summary>
    public DateTime? RegisteredAt { get; private set; }

    /// <summary>Gets when the device last reported.</summary>
    public DateTime? LastHeartbeatAt { get; private set; }

    /// <summary>Gets the free-form telemetry, a JSON object.</summary>
    public string? TelemetryJson { get; private set; }

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc />
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>Replaces the editable values.</summary>
    /// <param name="terms">The terms.</param>
    /// <exception cref="ArgumentOutOfRangeException">The driver or the status is unknown.</exception>
    public void Change(ScannerDeviceTerms terms)
    {
        ArgumentNullException.ThrowIfNull(terms);
        Name = CatalogText.Required(terms.Name, NameMaxLength, nameof(terms));
        VendorDriver = WmsScannerDrivers.All.Contains(terms.VendorDriver, StringComparer.Ordinal) ? terms.VendorDriver : throw new ArgumentOutOfRangeException(nameof(terms), terms.VendorDriver, "Unknown scanner driver.");
        Model = CatalogText.Optional(terms.Model, ModelMaxLength, nameof(terms));
        OsVersion = CatalogText.Optional(terms.OsVersion, VersionMaxLength, nameof(terms));
        AppVersion = CatalogText.Optional(terms.AppVersion, VersionMaxLength, nameof(terms));
        WarehouseId = terms.WarehouseId;
        WarehouseZoneId = terms.WarehouseZoneId;
        ProfileId = terms.ProfileId;
        AssignedUserId = terms.AssignedUserId;
        Status = WmsScannerStatuses.All.Contains(terms.Status, StringComparer.Ordinal) ? terms.Status : throw new ArgumentOutOfRangeException(nameof(terms), terms.Status, "Unknown device status.");
    }

    /// <summary>Gives the device a profile.</summary>
    /// <param name="profileId">The profile.</param>
    public void AssignProfile(Guid profileId) => ProfileId = profileId;

    /// <summary>Notes a contact of the terminal, such as a registration that refreshes the record.</summary>
    /// <param name="at">When, in UTC.</param>
    /// <param name="ip">The IP address of the terminal.</param>
    public void Touch(DateTime at, string? ip)
    {
        LastHeartbeatAt = at;
        LastIp = CatalogText.Optional(ip, IpMaxLength, nameof(ip));
    }

    /// <summary>Stores the telemetry of a heartbeat.</summary>
    /// <param name="heartbeat">The telemetry.</param>
    /// <param name="at">When, in UTC.</param>
    /// <param name="ip">The IP address of the terminal.</param>
    public void RecordHeartbeat(ScannerHeartbeat heartbeat, DateTime at, string? ip)
    {
        ArgumentNullException.ThrowIfNull(heartbeat);
        BatteryLevel = heartbeat.BatteryLevel ?? BatteryLevel;
        IsCharging = heartbeat.IsCharging ?? IsCharging;
        Connectivity = heartbeat.Connectivity is null ? Connectivity : CatalogText.Required(heartbeat.Connectivity, VersionMaxLength, nameof(heartbeat));
        AppVersion = heartbeat.AppVersion is null ? AppVersion : CatalogText.Required(heartbeat.AppVersion, VersionMaxLength, nameof(heartbeat));
        TelemetryJson = heartbeat.TelemetryJson ?? TelemetryJson;
        Touch(at, ip);
    }

    /// <summary>Tells whether the device reported within the given minutes.</summary>
    /// <param name="now">The current time, in UTC.</param>
    /// <param name="withinMinutes">The minutes.</param>
    /// <returns>True when the last heartbeat is recent enough.</returns>
    public bool IsOnline(DateTime now, int withinMinutes) => LastHeartbeatAt is { } last && last >= now.AddMinutes(-withinMinutes);
}
