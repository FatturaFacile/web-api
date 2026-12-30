// <copyright file="FiscalDevicePresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.FiscalPrinters;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>Builds the representation of a device.</summary>
/// <param name="mapper">The mapper.</param>
public sealed class FiscalDevicePresenter(IMapper mapper)
{
    /// <summary>Presents a device.</summary>
    /// <param name="device">The device.</param>
    /// <returns>The representation.</returns>
    public FiscalDeviceDto Present(FiscalPrinterDevice device)
    {
        ArgumentNullException.ThrowIfNull(device);
        return mapper.Map<FiscalDeviceDto>(device) with
        {
            VatDepartmentMapping = string.Equals(device.CountryCode, "IT", StringComparison.Ordinal)
                ? ItalianVatDepartments.Mapping(FiscalJson.Read<Dictionary<string, int>>(device.VatDepartmentMappingJson)).AsReadOnly()
                : null,
            PaymentTerminalConfig = FiscalJson.Read<FiscalTerminalConfig>(device.PaymentTerminalConfigJson),
        };
    }
}
