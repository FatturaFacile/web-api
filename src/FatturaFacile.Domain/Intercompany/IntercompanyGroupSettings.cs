// <copyright file="IntercompanyGroupSettings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Intercompany;

/// <summary>
/// Intercompany settings of a consolidation group.
/// </summary>
public sealed class IntercompanyGroupSettings : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant that owns the group.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the consolidation group.</summary>
    public Guid GroupId { get; set; }

    /// <summary>Gets or sets whether a mirror is left as a draft or posted at once.</summary>
    public string MirrorMode { get; set; } = IntercompanyVocabulary.Draft;

    /// <summary>Gets or sets a value indicating whether documents are mirrored automatically.</summary>
    public bool AutoMirror { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether payments are carried to the mirrors.</summary>
    public bool SyncPayments { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether netting is allowed.</summary>
    public bool NettingEnabled { get; set; } = true;

    /// <summary>Gets or sets the amount difference accepted by the reconciliation.</summary>
    public decimal AmountTolerance { get; set; } = 1m;

    /// <summary>Gets or sets the date difference, in days, accepted by the reconciliation.</summary>
    public int DateToleranceDays { get; set; } = 5;

    /// <summary>Gets or sets the accounting standard of the statements.</summary>
    public string DefaultStandard { get; set; } = IntercompanyVocabulary.Fer30;

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
