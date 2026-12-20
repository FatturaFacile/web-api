// <copyright file="ArubaEInvoicingOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>The settings of the Aruba e-invoicing module.</summary>
public sealed class ArubaEInvoicingOptions
{
    /// <summary>The configuration section name.</summary>
    public const string SectionName = "ArubaEInvoicing";

    /// <summary>Gets or sets the largest file sent to Aruba, in bytes.</summary>
    public int MaxFileBytes { get; set; } = 5 * 1024 * 1024;
}
