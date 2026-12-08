// <copyright file="SdiStorageOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.Sdi;

/// <summary>
/// Where the XML files of the envelopes and of the receipts are stored.
/// </summary>
public sealed class SdiStorageOptions
{
    /// <summary>
    /// The configuration section.
    /// </summary>
    public const string SectionName = "SdiStorage";

    /// <summary>
    /// Gets or sets the storage directory ("App_Data/sdi" under the application directory when empty).
    /// </summary>
    public string? Directory { get; set; }
}
