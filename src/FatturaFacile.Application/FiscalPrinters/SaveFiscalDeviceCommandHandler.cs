// <copyright file="SaveFiscalDeviceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FiscalPrinters;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>
/// Handles <see cref="SaveFiscalDeviceCommand"/>. A device speaks a driver of its country; an Italian hardware RT carries its serial number,
/// a Swiss device its UID-MWST. Network targets are checked against <see cref="FiscalNetworkTarget"/> and credentials are stored protected.
/// </summary>
/// <param name="devices">The devices.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="terminals">The tills.</param>
/// <param name="gateway">The device gateway.</param>
/// <param name="protector">Protects the credentials.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveFiscalDeviceCommandHandler(
    IRepository<FiscalPrinterDevice> devices,
    IRepository<Warehouse> warehouses,
    IRepository<PosTerminal> terminals,
    FiscalDeviceGateway gateway,
    ISecretProtector protector,
    FiscalDevicePresenter presenter,
    IUnitOfWork unitOfWork) : IRequestHandler<SaveFiscalDeviceCommand, FiscalDeviceDto>
{
    private static readonly string[] DriverSettings = ["ade_base_url", "ade_client_id", "ade_client_secret", "webhook_secret", "terminal_api_key"];

    /// <inheritdoc/>
    public Task<FiscalDeviceDto> Handle(SaveFiscalDeviceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void ApplyCountry(SaveFiscalDeviceCommand request, FiscalPrinterDevice device)
    {
        if (!FiscalDriverProtocols.CountriesOf(device.DriverProtocol).Contains(device.CountryCode, StringComparer.Ordinal))
        {
            throw FiscalRule.Broken("driver_protocol", "driver_country_mismatch", "The driver cannot be used for this country.", ("driver", device.DriverProtocol), ("country", device.CountryCode));
        }

        if (string.Equals(device.CountryCode, "IT", StringComparison.Ordinal))
        {
            var matricola = (request.MatricolaRt ?? device.MatricolaRt)?.Trim().ToUpperInvariant();
            device.MatricolaRt = string.IsNullOrEmpty(matricola) ? null : matricola;
            if (device.MatricolaRt is null && !string.Equals(device.DriverProtocol, FiscalDriverProtocols.AdeCloud, StringComparison.Ordinal))
            {
                throw FiscalRule.Broken("matricola_rt", "matricola_required", "The RT serial number is required for an Italian fiscal printer.");
            }

            var custom = request.VatDepartmentMapping ?? FiscalJson.Read<Dictionary<string, int>>(device.VatDepartmentMappingJson);
            device.VatDepartmentMappingJson = FiscalJson.Write(ItalianVatDepartments.Mapping(custom));
            device.UidMwst = null;
            return;
        }

        var uid = request.UidMwst ?? device.UidMwst;
        device.UidMwst = SwissUidMwst.Normalize(uid)
            ?? throw FiscalRule.Broken("uid_mwst", "uid_mwst_invalid", "A valid UID-MWST is required, in the form CHE-123.456.789 MWST.");
        device.MatricolaRt = null;
        device.VatDepartmentMappingJson = null;
    }

    private static void CheckTarget(string? host, string field)
    {
        if (!string.IsNullOrWhiteSpace(host) && !FiscalNetworkTarget.IsAllowedHost(host))
        {
            throw FiscalRule.Broken(field, "address_not_allowed", "The network address is not allowed.");
        }
    }

    private static string? Terminal(FiscalTerminalConfig? config)
    {
        if (config is null || string.IsNullOrEmpty(config.Provider))
        {
            return null;
        }

        CheckTarget(config.Host, "payment_terminal_config.host");
        return FiscalJson.Write(config);
    }

    private async Task<FiscalDeviceDto> HandleCoreAsync(SaveFiscalDeviceCommand request, CancellationToken cancellationToken)
    {
        var device = request.Id is { } id
            ? await devices.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(FiscalPrinterDevice), id)
            : new FiscalPrinterDevice();

        await CheckReferencesAsync(request, cancellationToken).ConfigureAwait(false);
        device.Name = request.Name?.Trim() ?? device.Name;
        device.CountryCode = request.CountryCode ?? device.CountryCode;
        device.DriverProtocol = request.DriverProtocol ?? device.DriverProtocol;
        device.StoreWarehouseId = request.Sent(nameof(request.StoreWarehouseId)) ? request.StoreWarehouseId : device.StoreWarehouseId;
        device.PosTerminalId = request.Sent(nameof(request.PosTerminalId)) ? request.PosTerminalId : device.PosTerminalId;
        device.IpAddressOrSerialPort = request.Sent(nameof(request.IpAddressOrSerialPort)) ? request.IpAddressOrSerialPort?.Trim() : device.IpAddressOrSerialPort;
        device.Port = request.Sent(nameof(request.Port)) ? request.Port : device.Port;
        device.TimeoutMs = request.TimeoutMs ?? device.TimeoutMs;
        if (!FiscalNetworkTarget.IsLocalPort(device.IpAddressOrSerialPort))
        {
            CheckTarget(device.IpAddressOrSerialPort, "ip_address_or_serial_port");
        }

        ApplyCountry(request, device);
        if (request.Sent(nameof(request.PaymentTerminalConfig)))
        {
            device.PaymentTerminalConfigJson = Terminal(request.PaymentTerminalConfig);
        }

        ApplyCredentials(request, device);
        if (request.Id is null)
        {
            await devices.AddAsync(device, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return presenter.Present(device);
    }

    private void ApplyCredentials(SaveFiscalDeviceCommand request, FiscalPrinterDevice device)
    {
        if (request.DriverConfig is not { Count: > 0 } incoming)
        {
            return;
        }

        var config = gateway.Settings(device);
        foreach (var (key, value) in incoming.Where(p => DriverSettings.Contains(p.Key, StringComparer.Ordinal)))
        {
            if (string.IsNullOrEmpty(value))
            {
                _ = config.Remove(key);
            }
            else
            {
                config[key] = value;
            }
        }

        if (config.TryGetValue("ade_base_url", out var url)
            && !(Uri.TryCreate(url, UriKind.Absolute, out var uri) && string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.Ordinal) && FiscalNetworkTarget.IsAllowedHost(uri.Host.Trim('[', ']'))))
        {
            throw FiscalRule.Broken("driver_config.ade_base_url", "address_not_allowed", "The network address is not allowed.");
        }

        device.DriverConfigProtected = config.Count == 0 ? null : protector.Protect(FiscalJson.Write(config));
    }

    private async Task CheckReferencesAsync(SaveFiscalDeviceCommand request, CancellationToken cancellationToken)
    {
        if (request.StoreWarehouseId is { } warehouse && !await warehouses.AnyAsync(w => w.Id == warehouse, cancellationToken).ConfigureAwait(false))
        {
            throw FiscalRule.Broken("store_warehouse_id", "reference_not_found", "The selected record does not exist.");
        }

        if (request.PosTerminalId is { } terminal && !await terminals.AnyAsync(t => t.Id == terminal, cancellationToken).ConfigureAwait(false))
        {
            throw FiscalRule.Broken("pos_terminal_id", "reference_not_found", "The selected record does not exist.");
        }
    }
}
