// <copyright file="FiscalDeviceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>A fiscal device; credentials are never returned.</summary>
public sealed record FiscalDeviceDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the country.</summary>
    public string CountryCode { get; init; } = string.Empty;

    /// <summary>Gets the driver.</summary>
    public string DriverProtocol { get; init; } = string.Empty;

    /// <summary>Gets the warehouse.</summary>
    public Guid? StoreWarehouseId { get; init; }

    /// <summary>Gets the till.</summary>
    public Guid? PosTerminalId { get; init; }

    /// <summary>Gets the RT serial number.</summary>
    public string? MatricolaRt { get; init; }

    /// <summary>Gets the address.</summary>
    public string? IpAddressOrSerialPort { get; init; }

    /// <summary>Gets the port.</summary>
    public int? Port { get; init; }

    /// <summary>Gets the timeout.</summary>
    public int TimeoutMs { get; init; }

    /// <summary>Gets the UID-MWST.</summary>
    public string? UidMwst { get; init; }

    /// <summary>Gets the effective RT departments of an Italian device.</summary>
    public IReadOnlyDictionary<string, int>? VatDepartmentMapping { get; init; }

    /// <summary>Gets the payment terminal.</summary>
    public FiscalTerminalConfig? PaymentTerminalConfig { get; init; }

    /// <summary>Gets a value indicating whether driver credentials are stored.</summary>
    public bool HasDriverConfig { get; init; }

    /// <summary>Gets the state.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the last answer.</summary>
    public DateTime? LastPingAt { get; init; }

    /// <summary>Gets the last Z closure.</summary>
    public DateTime? LastZClosureAt { get; init; }

    /// <summary>Gets the creation instant.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the last change.</summary>
    public DateTime? UpdatedAt { get; init; }
}
