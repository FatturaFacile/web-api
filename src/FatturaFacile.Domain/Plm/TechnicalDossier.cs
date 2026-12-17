// <copyright file="TechnicalDossier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Plm;

/// <summary>The CE, UKCA and Swiss technical construction dossier of a revision.</summary>
public sealed class TechnicalDossier : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the manufacturing item.</summary>
    public Guid ItemId { get; set; }

    /// <summary>Gets or sets the revision.</summary>
    public Guid RevisionId { get; set; }

    /// <summary>Gets or sets the dossier code.</summary>
    public string DossierCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the code of the compliance strategy.</summary>
    public string StrategyCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the reference of the machinery rules.</summary>
    public string MachineryDirectiveRef { get; set; } = string.Empty;

    /// <summary>Gets or sets the state of the CE declaration.</summary>
    public string CeDeclarationStatus { get; set; } = string.Empty;

    /// <summary>Gets or sets the state of the UKCA declaration.</summary>
    public string UkcaDeclarationStatus { get; set; } = string.Empty;

    /// <summary>Gets or sets a value indicating whether the Swiss machinery ordinance and the CH-EU agreement are met.</summary>
    public bool OmacchMraChEuCompliant { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether RoHS is met.</summary>
    public bool RohsCompliant { get; set; }

    /// <summary>Gets or sets a value indicating whether REACH is met.</summary>
    public bool ReachSvhcCompliant { get; set; }

    /// <summary>Gets or sets a value indicating whether the conflict minerals rules are met.</summary>
    public bool ConflictMineralsCompliant { get; set; }

    /// <summary>Gets or sets the audited quality standards as a JSON list.</summary>
    public string? IsoAuditStandardsJson { get; set; }

    /// <summary>Gets or sets the checklist entered by the user as a JSON list.</summary>
    public string? ChecklistItemsJson { get; set; }

    /// <summary>Gets or sets the last evaluation as JSON.</summary>
    public string? BomComplianceRollupJson { get; set; }

    /// <summary>Gets or sets the time of the last evaluation.</summary>
    public DateTime? LastEvaluatedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
