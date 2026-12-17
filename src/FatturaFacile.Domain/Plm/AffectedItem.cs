// <copyright file="AffectedItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Plm;

/// <summary>An item that gets a new revision through a change order.</summary>
public sealed class AffectedItem : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the change order.</summary>
    public Guid ChangeOrderId { get; set; }

    /// <summary>Gets or sets the manufacturing item.</summary>
    public Guid ItemId { get; set; }

    /// <summary>Gets or sets the revision label the item gets.</summary>
    public string ToRevision { get; set; } = string.Empty;

    /// <summary>Gets or sets the summary of the change.</summary>
    public string? ChangeSummary { get; set; }

    /// <summary>Gets or sets the stock disposition that overrides the one of the order.</summary>
    public string? DispositionRule { get; set; }

    /// <summary>Gets or sets the cutover mode.</summary>
    public string? CutoverMode { get; set; }

    /// <summary>Gets or sets the effective date that overrides the one of the order.</summary>
    public DateOnly? EffectiveDate { get; set; }

    /// <summary>Gets or sets the first lot or serial with the change.</summary>
    public string? LotSerialCutover { get; set; }

    /// <summary>Gets or sets the revision that was replaced.</summary>
    public Guid? FromRevisionId { get; set; }

    /// <summary>Gets or sets the revision that was released.</summary>
    public Guid? TargetRevisionId { get; set; }

    /// <summary>Gets or sets the number of lots quarantined by the cutover.</summary>
    public int QuarantinedLotsCount { get; set; }

    /// <summary>Gets or sets the number of shop floor drawings and open orders made obsolete.</summary>
    public int MesDrawingsObsoletedCount { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
