// <copyright file="PrintAssetStorageOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.PrintDesigner;

/// <summary>Where the pictures of the letterhead profiles (the logos) are stored.</summary>
public sealed class PrintAssetStorageOptions
{
    /// <summary>The configuration section.</summary>
    public const string SectionName = "PrintAssetStorage";

    /// <summary>Gets or sets the directory; "App_Data/print-assets" beside the application when empty. Every company has its own sub-directory.</summary>
    public string? Directory { get; set; }

    /// <summary>Gets or sets the largest picture that is read, in bytes.</summary>
    public long MaxBytes { get; set; } = 2L * 1024 * 1024;
}
