// <copyright file="PlmDocumentStorageOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.Plm;

/// <summary>Where the files of the technical documents are stored.</summary>
public sealed class PlmDocumentStorageOptions
{
    /// <summary>The configuration section.</summary>
    public const string SectionName = "PlmDocumentStorage";

    /// <summary>Gets or sets the storage directory ("App_Data/plm-documents" under the application directory when empty).</summary>
    public string? Directory { get; set; }
}
