// <copyright file="StatutoryPackage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.StatutoryFinancials;

/// <summary>The deposit package of a dossier (table "sfs_deposit_packages").</summary>
public sealed class StatutoryPackage : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the dossier.</summary>
    public Guid DossierId { get; set; }

    /// <summary>Gets or sets the last XBRL instance.</summary>
    public Guid? XbrlArtifactId { get; set; }

    /// <summary>Gets or sets the validation report of that instance (JSON).</summary>
    public string? ValidationReportJson { get; set; }

    /// <summary>Gets or sets the outcome of that validation.</summary>
    public string? ValidationStatus { get; set; }

    /// <summary>Gets or sets the last management report.</summary>
    public Guid? ManagementReportArtifactId { get; set; }

    /// <summary>Gets or sets the last minutes of the shareholders.</summary>
    public Guid? ShareholdersMinutesArtifactId { get; set; }

    /// <summary>Gets or sets the last minutes of the board.</summary>
    public Guid? BoardMinutesArtifactId { get; set; }

    /// <summary>Gets or sets the last dossier document.</summary>
    public Guid? DossierArtifactId { get; set; }

    /// <summary>Gets or sets the stored ratios and crisis indicators (JSON).</summary>
    public string? RatiosJson { get; set; }

    /// <summary>Gets or sets the generation of the statements the stored ratios were computed from.</summary>
    public DateTime? RatiosGeneratedAt { get; set; }

    /// <summary>Gets or sets when the XBRL instance was exported.</summary>
    public DateTime? ExportedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
