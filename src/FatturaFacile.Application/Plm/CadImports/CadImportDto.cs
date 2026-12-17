// <copyright file="CadImportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Plm.Revisions;

namespace FatturaFacile.Application.Plm.CadImports;

/// <summary>A CAD import session.</summary>
public sealed record CadImportDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the session code.</summary>
    public string SessionCode { get; init; } = string.Empty;

    /// <summary>Gets the product item.</summary>
    public Guid? ProductId { get; init; }

    /// <summary>Gets the product summary.</summary>
    public RevisionItemDto? Product { get; init; }

    /// <summary>Gets the target revision.</summary>
    public Guid? TargetRevisionId { get; init; }

    /// <summary>Gets the target manufacturing bill.</summary>
    public Guid? TargetMbomId { get; init; }

    /// <summary>Gets the CAD system.</summary>
    public string CadSourceSystem { get; init; } = string.Empty;

    /// <summary>Gets the source file metadata.</summary>
    public JsonElement? SourceFileMetadata { get; init; }

    /// <summary>Gets the parsed parts.</summary>
    public JsonElement ParsedPartListJson { get; init; }

    /// <summary>Gets the number of created items.</summary>
    public int NewPartsToCreateCount { get; init; }

    /// <summary>Gets the created items.</summary>
    public JsonElement CreatedPartsJson { get; init; }

    /// <summary>Gets the changed quantities.</summary>
    public JsonElement ChangedQuantitiesDiffList { get; init; }

    /// <summary>Gets the removed parts.</summary>
    public JsonElement RemovedPartsList { get; init; }

    /// <summary>Gets the side by side comparison.</summary>
    public JsonElement? SideBySideDiffJson { get; init; }

    /// <summary>Gets the cost comparison.</summary>
    public JsonElement? CostRollupComparisonJson { get; init; }

    /// <summary>Gets the warnings.</summary>
    public JsonElement ValidationWarningsJson { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the commit time.</summary>
    public DateTime? CommittedAt { get; init; }

    /// <summary>Gets the creation time.</summary>
    public DateTime? CreatedAt { get; init; }
}
