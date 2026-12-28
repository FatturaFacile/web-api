// <copyright file="FiscalReceiptDeviceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>The device of a receipt.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Name">The name.</param>
/// <param name="CountryCode">The country.</param>
/// <param name="DriverProtocol">The driver.</param>
public sealed record FiscalReceiptDeviceDto(Guid Id, string Name, string CountryCode, string DriverProtocol);
