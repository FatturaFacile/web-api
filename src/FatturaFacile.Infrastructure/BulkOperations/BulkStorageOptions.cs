// <copyright file="BulkStorageOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.BulkOperations;

/// <summary>Where the files of bulk operations are stored.</summary>
public sealed class BulkStorageOptions
{
    /// <summary>The configuration section.</summary>
    public const string SectionName = "BulkOperationStorage";

    /// <summary>Gets or sets the storage directory ("App_Data/bulk-operations" under the application directory when empty).</summary>
    public string? Directory { get; set; }
}
