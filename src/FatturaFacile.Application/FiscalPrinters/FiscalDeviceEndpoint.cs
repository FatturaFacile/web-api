// <copyright file="FiscalDeviceEndpoint.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>Where and how to reach a device.</summary>
/// <param name="Protocol">The driver.</param>
/// <param name="Host">The host name or address.</param>
/// <param name="Port">The port.</param>
/// <param name="TimeoutMs">The timeout in milliseconds.</param>
/// <param name="Settings">The driver credentials.</param>
public sealed record FiscalDeviceEndpoint(string Protocol, string? Host, int? Port, int TimeoutMs, IReadOnlyDictionary<string, string> Settings);
