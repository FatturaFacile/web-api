// <copyright file="PortfolioScanStorageOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.BillsPortfolio;

/// <summary>
/// Where the scans of the portfolio are stored.
/// </summary>
public sealed class PortfolioScanStorageOptions
{
    /// <summary>The configuration section.</summary>
    public const string SectionName = "PortfolioScanStorage";

    /// <summary>Gets or sets the directory; "App_Data/bills-portfolio" beside the application when empty.</summary>
    public string? Directory { get; set; }
}
