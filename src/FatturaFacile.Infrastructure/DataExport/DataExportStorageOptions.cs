// <copyright file="DataExportStorageOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.DataExport;

/// <summary>Where the files of the data exports are kept.</summary>
public sealed class DataExportStorageOptions
{
    /// <summary>The configuration section.</summary>
    public const string SectionName = "DataExport:Storage";

    /// <summary>Gets or sets the directory; empty means App_Data/data-exports.</summary>
    public string? Directory { get; set; }
}
