// <copyright file="StatutoryNotes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.StatutoryFinancials;

/// <summary>The notes workspace (Nota Integrativa or Anhang) of a dossier (table "sfs_notes_workspaces").</summary>
public sealed class StatutoryNotes : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the dossier.</summary>
    public Guid DossierId { get; set; }

    /// <summary>Gets or sets the taxonomy release the notes were prepared for.</summary>
    public string TaxonomyVersion { get; set; } = string.Empty;

    /// <summary>Gets or sets the quantitative tables (JSON).</summary>
    public string TablesJson { get; set; } = "{}";

    /// <summary>Gets or sets the narrative sections (JSON).</summary>
    public string SectionsJson { get; set; } = "[]";

    /// <summary>Gets or sets the source of each table (JSON).</summary>
    public string SourcesJson { get; set; } = "{}";

    /// <summary>Gets or sets when the tables were last populated.</summary>
    public DateTime? PopulatedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
