// <copyright file="FiscalTerminalConfig.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>The payment terminal of a device.</summary>
public sealed record FiscalTerminalConfig
{
    /// <summary>Gets the provider.</summary>
    public string? Provider { get; init; }

    /// <summary>Gets the terminal identifier.</summary>
    public string? TerminalId { get; init; }

    /// <summary>Gets the host.</summary>
    public string? Host { get; init; }

    /// <summary>Gets the port.</summary>
    public int? Port { get; init; }

    /// <summary>Gets the merchant identifier.</summary>
    public string? MerchantId { get; init; }

    /// <summary>Gets the reader identifier.</summary>
    public string? ReaderId { get; init; }
}
