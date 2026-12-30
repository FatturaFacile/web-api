// <copyright file="DeviceReceiptResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>What a device answered to a document.</summary>
/// <param name="Understood">False when the answer could not be read, so it is unknown whether it printed.</param>
/// <param name="Accepted">Whether the device printed.</param>
/// <param name="ProgressiveNumber">The number it gave.</param>
/// <param name="ZClosureNumber">The Z closure it belongs to.</param>
/// <param name="Message">The message of the device.</param>
public sealed record DeviceReceiptResult(bool Understood, bool Accepted, int? ProgressiveNumber = null, int? ZClosureNumber = null, string? Message = null);
