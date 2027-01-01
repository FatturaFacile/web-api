// <copyright file="SupplierOriginStorageOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.SupplierCatalogs;

/// <summary>Where the proofs of origin are kept.</summary>
public sealed class SupplierOriginStorageOptions
{
    /// <summary>The configuration section.</summary>
    public const string SectionName = "SupplierOriginStorage";

    /// <summary>Gets or sets the directory.</summary>
    public string? Directory { get; set; }
}
