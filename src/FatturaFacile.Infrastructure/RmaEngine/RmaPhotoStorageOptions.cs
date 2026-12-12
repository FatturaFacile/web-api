// <copyright file="RmaPhotoStorageOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.RmaEngine;

/// <summary>
/// Where the evidence photos of the returns are stored.
/// </summary>
public sealed class RmaPhotoStorageOptions
{
    /// <summary>
    /// The configuration section.
    /// </summary>
    public const string SectionName = "RmaPhotoStorage";

    /// <summary>
    /// Gets or sets the storage directory ("App_Data/rma-photos" under the application directory when empty).
    /// </summary>
    public string? Directory { get; set; }
}
