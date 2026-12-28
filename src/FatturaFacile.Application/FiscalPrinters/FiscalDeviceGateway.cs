// <copyright file="FiscalDeviceGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.FiscalPrinters;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>The one door to a fiscal device: simulated, over the network, or through the local bridge.</summary>
/// <param name="options">The settings.</param>
/// <param name="builders">The driver dialects.</param>
/// <param name="connection">The network connection.</param>
/// <param name="protector">Protects the driver credentials.</param>
public sealed class FiscalDeviceGateway(IOptions<FiscalPrinterOptions> options, IEnumerable<IFiscalProtocolBuilder> builders, IFiscalDeviceConnection connection, ISecretProtector protector)
{
    /// <summary>Nothing is sent.</summary>
    public const string Simulated = "simulated";

    /// <summary>The server talks to the device.</summary>
    public const string Network = "network";

    /// <summary>The local bridge prints and confirms.</summary>
    public const string Bridge = "bridge";

    /// <summary>The dialect of a device.</summary>
    /// <param name="device">The device.</param>
    /// <returns>The builder.</returns>
    public IFiscalProtocolBuilder Builder(FiscalPrinterDevice device)
    {
        ArgumentNullException.ThrowIfNull(device);
        return builders.First(b => string.Equals(b.Protocol, device.DriverProtocol, StringComparison.Ordinal));
    }

    /// <summary>How a device is reached.</summary>
    /// <param name="device">The device.</param>
    /// <returns>The transport.</returns>
    public string Mode(FiscalPrinterDevice device)
    {
        ArgumentNullException.ThrowIfNull(device);
        var local = FiscalNetworkTarget.IsLocalPort(device.IpAddressOrSerialPort) && !string.Equals(device.DriverProtocol, FiscalDriverProtocols.AdeCloud, StringComparison.Ordinal);
        var reached = local ? Bridge : Network;
        return string.Equals(options.Value.Transport, Network, StringComparison.OrdinalIgnoreCase) ? reached : Simulated;
    }

    /// <summary>Sends a payload over the network.</summary>
    /// <param name="device">The device.</param>
    /// <param name="operation">"receipt" or "status".</param>
    /// <param name="payload">The payload.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The raw answer.</returns>
    public Task<string> ExchangeAsync(FiscalPrinterDevice device, string operation, string payload, CancellationToken cancellationToken) =>
        connection.ExchangeAsync(Endpoint(device), operation, payload, cancellationToken);

    /// <summary>Connects without printing.</summary>
    /// <param name="device">The device.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task ProbeAsync(FiscalPrinterDevice device, CancellationToken cancellationToken) =>
        connection.ProbeAsync(Endpoint(device), cancellationToken);

    /// <summary>Reads the stored driver credentials.</summary>
    /// <param name="device">The device.</param>
    /// <returns>The credentials.</returns>
    public IDictionary<string, string> Settings(FiscalPrinterDevice device)
    {
        ArgumentNullException.ThrowIfNull(device);
        var stored = device.DriverConfigProtected is { } value ? FiscalJson.Read<Dictionary<string, string>>(protector.Unprotect(value)) : null;
        return stored ?? (IDictionary<string, string>)new SortedDictionary<string, string>(StringComparer.Ordinal);
    }

    private FiscalDeviceEndpoint Endpoint(FiscalPrinterDevice device)
    {
        ArgumentNullException.ThrowIfNull(device);
        return new FiscalDeviceEndpoint(device.DriverProtocol, device.IpAddressOrSerialPort?.Trim(), device.Port, device.TimeoutMs, Settings(device).AsReadOnly());
    }
}
