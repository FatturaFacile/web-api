// <copyright file="SaveFiscalDeviceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using MediatR;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>Creates or changes a device; on a change only the values sent are applied.</summary>
public sealed class SaveFiscalDeviceCommand : IRequest<FiscalDeviceDto>
{
    private readonly HashSet<string> _sent = [with(StringComparer.Ordinal)];

    /// <summary>Gets the device to change.</summary>
    [JsonIgnore]
    public Guid? Id { get; private set; }

    /// <summary>Gets the name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the country.</summary>
    public string? CountryCode { get; init; }

    /// <summary>Gets the driver.</summary>
    public string? DriverProtocol { get; init; }

    /// <summary>Gets the warehouse.</summary>
    public Guid? StoreWarehouseId
    {
        get;
        init
        {
            field = value;
            _ = _sent.Add(nameof(StoreWarehouseId));
        }
    }

    /// <summary>Gets the till.</summary>
    public Guid? PosTerminalId
    {
        get;
        init
        {
            field = value;
            _ = _sent.Add(nameof(PosTerminalId));
        }
    }

    /// <summary>Gets the address.</summary>
    public string? IpAddressOrSerialPort
    {
        get;
        init
        {
            field = value;
            _ = _sent.Add(nameof(IpAddressOrSerialPort));
        }
    }

    /// <summary>Gets the port.</summary>
    public int? Port
    {
        get;
        init
        {
            field = value;
            _ = _sent.Add(nameof(Port));
        }
    }

    /// <summary>Gets the payment terminal.</summary>
    public FiscalTerminalConfig? PaymentTerminalConfig
    {
        get;
        init
        {
            field = value;
            _ = _sent.Add(nameof(PaymentTerminalConfig));
        }
    }

    /// <summary>Gets the timeout.</summary>
    public int? TimeoutMs { get; init; }

    /// <summary>Gets the RT serial number.</summary>
    public string? MatricolaRt { get; init; }

    /// <summary>Gets the UID-MWST.</summary>
    public string? UidMwst { get; init; }

    /// <summary>Gets the RT departments.</summary>
    public IReadOnlyDictionary<string, int>? VatDepartmentMapping { get; init; }

    /// <summary>Gets the credentials; a sent one replaces the stored one, an empty one removes it.</summary>
    public IReadOnlyDictionary<string, string?>? DriverConfig { get; init; }

    /// <summary>Tells whether an optional value was in the request.</summary>
    /// <param name="property">The property name.</param>
    /// <returns>True when sent.</returns>
    public bool Sent(string property) => _sent.Contains(property);

    /// <summary>Targets an existing device.</summary>
    /// <param name="id">The device.</param>
    /// <returns>The command.</returns>
    public SaveFiscalDeviceCommand For(Guid id)
    {
        Id = id;
        return this;
    }
}
