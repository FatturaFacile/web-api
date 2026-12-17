// <copyright file="QualityEvidenceStorageOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.Quality;

/// <summary>Where the evidence files of the quality module are stored.</summary>
public sealed class QualityEvidenceStorageOptions
{
    /// <summary>The configuration section.</summary>
    public const string SectionName = "QualityEvidenceStorage";

    /// <summary>Gets or sets the storage directory ("App_Data/quality-evidence" under the application directory when empty).</summary>
    public string? Directory { get; set; }
}
