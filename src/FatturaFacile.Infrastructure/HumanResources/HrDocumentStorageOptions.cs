// <copyright file="HrDocumentStorageOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.HumanResources;

/// <summary>Where the files of the personnel files are kept.</summary>
public sealed class HrDocumentStorageOptions
{
    /// <summary>The configuration section.</summary>
    public const string SectionName = "HrDocumentStorage";

    /// <summary>Gets or sets the directory; empty for "App_Data/hr-documents" next to the application.</summary>
    public string? Directory { get; set; }
}
