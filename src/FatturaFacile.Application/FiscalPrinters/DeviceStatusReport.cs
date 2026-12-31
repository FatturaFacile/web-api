// <copyright file="DeviceStatusReport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>The state a device reports.</summary>
/// <param name="Status">The state.</param>
/// <param name="FirmwareVersion">The firmware.</param>
/// <param name="FiscalMemoryUsedPercent">The used fiscal memory.</param>
/// <param name="PaperOk">Whether there is paper.</param>
/// <param name="ZClosureRequired">Whether a closure is due.</param>
public sealed record DeviceStatusReport(string Status, string? FirmwareVersion, int FiscalMemoryUsedPercent, bool PaperOk, bool ZClosureRequired);
