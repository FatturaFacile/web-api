// <copyright file="SafetySheetStorageOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.Inventory;

/// <summary>
/// Where the files of the safety data sheets are stored.
/// </summary>
public sealed class SafetySheetStorageOptions
{
    /// <summary>
    /// The configuration section.
    /// </summary>
    public const string SectionName = "SafetySheetStorage";

    /// <summary>
    /// Gets or sets the storage directory ("App_Data/safety-sheets" under the application directory when empty).
    /// </summary>
    public string? Directory { get; set; }
}
