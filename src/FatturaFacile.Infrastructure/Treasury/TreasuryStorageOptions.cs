// <copyright file="TreasuryStorageOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.Treasury;

/// <summary>Where the private files of the treasury module are kept.</summary>
public sealed class TreasuryStorageOptions
{
    /// <summary>The configuration section.</summary>
    public const string SectionName = "Treasury:Storage";

    /// <summary>Gets or sets the directory; "App_Data/treasury" under the application when empty.</summary>
    public string? Directory { get; set; }
}
