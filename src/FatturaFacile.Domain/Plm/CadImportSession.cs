// <copyright file="CadImportSession.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Plm;

/// <summary>A CAD bill of materials import with its comparison against the manufacturing bill.</summary>
public sealed class CadImportSession : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the session code.</summary>
    public string SessionCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the product item.</summary>
    public Guid? ProductId { get; set; }

    /// <summary>Gets or sets the target revision.</summary>
    public Guid? TargetRevisionId { get; set; }

    /// <summary>Gets or sets the target manufacturing bill.</summary>
    public Guid? TargetMbomId { get; set; }

    /// <summary>Gets or sets the CAD system.</summary>
    public string CadSourceSystem { get; set; } = string.Empty;

    /// <summary>Gets or sets the metadata of the source file as JSON.</summary>
    public string? SourceFileMetadataJson { get; set; }

    /// <summary>Gets or sets the parsed parts as a JSON list.</summary>
    public string ParsedPartListJson { get; set; } = "[]";

    /// <summary>Gets or sets the number of items created by the import.</summary>
    public int NewPartsToCreateCount { get; set; }

    /// <summary>Gets or sets the created items as a JSON list.</summary>
    public string? CreatedPartsJson { get; set; }

    /// <summary>Gets or sets the changed quantities as a JSON list.</summary>
    public string? ChangedQuantitiesJson { get; set; }

    /// <summary>Gets or sets the removed parts as a JSON list.</summary>
    public string? RemovedPartsJson { get; set; }

    /// <summary>Gets or sets the side by side comparison as JSON.</summary>
    public string? SideBySideDiffJson { get; set; }

    /// <summary>Gets or sets the cost comparison as JSON.</summary>
    public string? CostRollupJson { get; set; }

    /// <summary>Gets or sets the warnings as a JSON list.</summary>
    public string? ValidationWarningsJson { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = PlmVocabulary.CadParsed;

    /// <summary>Gets or sets the time of the commit to the manufacturing bill.</summary>
    public DateTime? CommittedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
