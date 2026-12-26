// <copyright file="MigrationStagingRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.DataMigration;

/// <summary>A staged row.</summary>
public sealed record MigrationStagingRowDto
{
    /// <summary>Gets the row.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the job.</summary>
    public Guid MigrationJobId { get; init; }

    /// <summary>Gets the row number.</summary>
    public int RowIndex { get; init; }

    /// <summary>Gets the target entity.</summary>
    public string EntityType { get; init; } = string.Empty;

    /// <summary>Gets the identifier in the source system.</summary>
    public string? SourceRecordIdentifier { get; init; }

    /// <summary>Gets the values of the file.</summary>
    public JsonElement? RawPayloadJson { get; init; }

    /// <summary>Gets the mapped values.</summary>
    public JsonElement? MappedPayloadJson { get; init; }

    /// <summary>Gets a value indicating whether the row passed.</summary>
    public bool IsValid { get; init; }

    /// <summary>Gets a value indicating whether the row was imported.</summary>
    public bool IsImported { get; init; }

    /// <summary>Gets the created record.</summary>
    public Guid? ImportedRecordId { get; init; }
}
