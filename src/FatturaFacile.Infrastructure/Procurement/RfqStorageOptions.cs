// <copyright file="RfqStorageOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.Procurement;

/// <summary>
/// Where the files of the requests for quotation (attachments and supplier quote documents) are stored.
/// </summary>
public sealed class RfqStorageOptions
{
    /// <summary>
    /// The configuration section.
    /// </summary>
    public const string SectionName = "RfqStorage";

    /// <summary>
    /// Gets or sets the storage directory ("App_Data/rfq" under the application directory when empty).
    /// </summary>
    public string? Directory { get; set; }
}
