// <copyright file="BondedWarehousesOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// Settings of the bonded warehouse module ("BondedWarehouses" section).
/// </summary>
public sealed class BondedWarehousesOptions
{
    /// <summary>The configuration section.</summary>
    public const string SectionName = "BondedWarehouses";

    /// <summary>
    /// Gets or sets a value indicating whether accepted import declarations are registered at once when nothing is ambiguous.
    /// Off by default: a declaration may be for free circulation, so the warehouse keeper normally confirms.
    /// </summary>
    public bool AutoRegisterFromCustoms { get; set; }

    /// <summary>Gets or sets the VAT rate of automatic registrations; without it nothing is registered automatically.</summary>
    public decimal? AutoRegisterVatRatePercent { get; set; }
}
