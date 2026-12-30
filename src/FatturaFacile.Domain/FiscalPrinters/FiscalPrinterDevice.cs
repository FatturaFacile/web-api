// <copyright file="FiscalPrinterDevice.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.FiscalPrinters;

/// <summary>A fiscal printer (Italian RT), the AdE cloud channel or a Swiss receipt printer (table "fiscal_printer_devices").</summary>
public sealed class FiscalPrinterDevice : BaseEnterpriseEntity, ITenantEntity, IOptimisticallyLocked
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the store warehouse.</summary>
    public Guid? StoreWarehouseId { get; set; }

    /// <summary>Gets or sets the till the device serves.</summary>
    public Guid? PosTerminalId { get; set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the country, "IT" or "CH".</summary>
    public string CountryCode { get; set; } = "IT";

    /// <summary>Gets or sets the driver, one of <see cref="FiscalDriverProtocols"/>.</summary>
    public string DriverProtocol { get; set; } = string.Empty;

    /// <summary>Gets or sets the serial number of an Italian RT.</summary>
    public string? MatricolaRt { get; set; }

    /// <summary>Gets or sets the host name, IP address or local port.</summary>
    public string? IpAddressOrSerialPort { get; set; }

    /// <summary>Gets or sets the network port.</summary>
    public int? Port { get; set; }

    /// <summary>Gets or sets the timeout in milliseconds.</summary>
    public int TimeoutMs { get; set; } = 5000;

    /// <summary>Gets or sets the UID-MWST of a Swiss device.</summary>
    public string? UidMwst { get; set; }

    /// <summary>Gets or sets the RT department of each VAT rate or nature, as JSON.</summary>
    public string? VatDepartmentMappingJson { get; set; }

    /// <summary>Gets or sets the payment terminal settings, as JSON.</summary>
    public string? PaymentTerminalConfigJson { get; set; }

    /// <summary>Gets or sets the protected driver credentials.</summary>
    public string? DriverConfigProtected { get; set; }

    /// <summary>Gets or sets the state, one of <see cref="FiscalDeviceStatuses"/>.</summary>
    public string Status { get; set; } = FiscalDeviceStatuses.Offline;

    /// <summary>Gets or sets the last time the device answered.</summary>
    public DateTime? LastPingAt { get; set; }

    /// <summary>Gets or sets the last Z closure.</summary>
    public DateTime? LastZClosureAt { get; set; }

    /// <summary>Gets or sets the last time a document was recorded on the device; changing it serialises concurrent issues.</summary>
    public DateTime? LastIssuedAt { get; set; }

    /// <summary>Gets the concurrency version.</summary>
    public int LockVersion { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
