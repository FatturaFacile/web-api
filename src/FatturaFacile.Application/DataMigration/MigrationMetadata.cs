// <copyright file="MigrationMetadata.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DataMigration;

/// <summary>The stored description of the file and its mapping.</summary>
public sealed class MigrationMetadata
{
    /// <summary>Gets or sets the file name.</summary>
    public string? FileName { get; set; }

    /// <summary>Gets or sets the file kind.</summary>
    public string? Extension { get; set; }

    /// <summary>Gets the columns of every entity.</summary>
    public IDictionary<string, List<string>> HeadersByEntity { get; init; } = new Dictionary<string, List<string>>(StringComparer.Ordinal);

    /// <summary>Gets the documents that could not be read.</summary>
    public IList<string> SkippedDocuments { get; init; } = [];

    /// <summary>Gets or sets the saved mapping applied, if any.</summary>
    public Guid? MatchedTemplateId { get; set; }

    /// <summary>Gets the mapping of every entity and field.</summary>
    public IDictionary<string, Dictionary<string, MigrationColumnMapping>> MappingsByEntity { get; init; } =
        new Dictionary<string, Dictionary<string, MigrationColumnMapping>>(StringComparer.Ordinal);

    /// <summary>Gets or sets the formats of the file.</summary>
    public MigrationTransformations ValueTransformations { get; set; } = new();
}
