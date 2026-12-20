// <copyright file="ArubaStorageOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.Aruba;

/// <summary>Where the files of the Aruba e-invoicing module are kept.</summary>
public sealed class ArubaStorageOptions
{
    /// <summary>The configuration section.</summary>
    public const string SectionName = "ArubaEInvoicing:Storage";

    /// <summary>Gets or sets the directory; "App_Data/aruba" under the application when empty.</summary>
    public string? Directory { get; set; }
}
