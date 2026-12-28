// <copyright file="FiscalPrinterOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>Settings of the fiscal printers (section "FiscalPrinters").</summary>
public sealed class FiscalPrinterOptions
{
    /// <summary>The configuration section.</summary>
    public const string SectionName = "FiscalPrinters";

    /// <summary>Gets or sets "simulated" (nothing is sent) or "network".</summary>
    public string Transport { get; set; } = "simulated";

    /// <summary>Gets or sets the transport of the payment terminals; the one of the printers when empty.</summary>
    public string? TerminalTransport { get; set; }

    /// <summary>Gets or sets the seconds an unfinished terminal payment waits for the customer.</summary>
    public int TerminalTimeoutSeconds { get; set; } = 120;

    /// <summary>Gets or sets the SumUp API address.</summary>
    public string SumUpUrl { get; set; } = "https://api.sumup.com";

    /// <summary>Gets or sets the Stripe API address.</summary>
    public string StripeUrl { get; set; } = "https://api.stripe.com";

    /// <summary>Gets or sets how old a signed terminal callback may be, in seconds.</summary>
    public int CallbackToleranceSeconds { get; set; } = 300;
}
