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
}
