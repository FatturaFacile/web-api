// <copyright file="MigrationJobDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.DataMigration;

/// <summary>A migration job.</summary>
public sealed record MigrationJobDto
{
    /// <summary>Gets the job.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; init; }

    /// <summary>Gets the company.</summary>
    public Guid? LegalEntityId { get; init; }

    /// <summary>Gets the member who uploaded the file.</summary>
    public Guid? CreatedByUserId { get; init; }

    /// <summary>Gets the source system.</summary>
    public string SourceSystem { get; init; } = string.Empty;

    /// <summary>Gets the target entities.</summary>
    public IReadOnlyList<string> TargetEntities { get; init; } = [];

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the last dry run passed.</summary>
    public bool DryRunPassed { get; init; }

    /// <summary>Gets the rows.</summary>
    public int TotalRows { get; init; }

    /// <summary>Gets the imported rows.</summary>
    public int ImportedRows { get; init; }

    /// <summary>Gets the rows with errors.</summary>
    public int ErrorRows { get; init; }

    /// <summary>Gets the file, mapping and formats.</summary>
    public JsonElement? SourceMetadataJson { get; init; }

    /// <summary>Gets the last dry run.</summary>
    public JsonElement? DryRunSummaryJson { get; init; }

    /// <summary>Gets the created records.</summary>
    public JsonElement? RollbackManifestJson { get; init; }

    /// <summary>Gets when the last dry run ran.</summary>
    public DateTime? DryRunAt { get; init; }

    /// <summary>Gets when the rows were imported.</summary>
    public DateTime? CompletedAt { get; init; }

    /// <summary>Gets when the import was rolled back.</summary>
    public DateTime? RolledBackAt { get; init; }

    /// <summary>Gets when the file was uploaded.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets when the job last changed.</summary>
    public DateTime? UpdatedAt { get; init; }
}
