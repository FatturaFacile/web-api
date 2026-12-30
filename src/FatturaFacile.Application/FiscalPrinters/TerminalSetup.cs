// <copyright file="TerminalSetup.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FiscalPrinters;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>Reads the terminal settings of a device and builds the errors of the terminals.</summary>
public static class TerminalSetup
{
    /// <summary>The configured terminal.</summary>
    /// <param name="device">The device.</param>
    /// <returns>The settings, empty when none.</returns>
    public static FiscalTerminalConfig Of(FiscalPrinterDevice device)
    {
        ArgumentNullException.ThrowIfNull(device);
        return FiscalJson.Read<FiscalTerminalConfig>(device.PaymentTerminalConfigJson) ?? new FiscalTerminalConfig();
    }

    /// <summary>A value the terminal needs.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The same text.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">It is not configured.</exception>
    public static string Required(string? value) => string.IsNullOrEmpty(value) ? throw NotConfigured() : value;

    /// <summary>No terminal, or an incomplete one.</summary>
    /// <returns>The exception to throw.</returns>
    public static Domain.Exceptions.FieldRuleViolationException NotConfigured() =>
        FiscalRule.Broken("fiscal_device_id", "terminal_not_configured", "No payment terminal is configured on this device.");

    /// <summary>The terminal did not answer.</summary>
    /// <param name="message">Why.</param>
    /// <returns>The error to raise.</returns>
    public static Domain.Exceptions.FieldRuleViolationException Unreachable(string message) =>
        FiscalRule.Broken("fiscal_device_id", "terminal_unreachable", "The payment terminal did not answer.", ("message", message));
}
