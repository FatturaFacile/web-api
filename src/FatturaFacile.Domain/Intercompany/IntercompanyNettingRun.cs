// <copyright file="IntercompanyNettingRun.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Intercompany;

/// <summary>
/// A proposal or application of the netting of the open items of two entities of a group.
/// </summary>
public sealed class IntercompanyNettingRun : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant that owns the group.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the consolidation group.</summary>
    public Guid GroupId { get; set; }

    /// <summary>Gets or sets the first entity.</summary>
    public Guid EntityATenantId { get; set; }

    /// <summary>Gets or sets the second entity.</summary>
    public Guid EntityBTenantId { get; set; }

    /// <summary>Gets or sets the date of the netting.</summary>
    public DateOnly AsOfDate { get; set; }

    /// <summary>Gets or sets the netting currency.</summary>
    public string Currency { get; set; } = string.Empty;

    /// <summary>Gets or sets the status: draft, confirmed or cancelled.</summary>
    public string Status { get; set; } = IntercompanyVocabulary.Draft;

    /// <summary>Gets or sets what the second entity owes the first.</summary>
    public decimal ReceivableTotal { get; set; }

    /// <summary>Gets or sets what the first entity owes the second.</summary>
    public decimal PayableTotal { get; set; }

    /// <summary>Gets or sets what is left to pay after the offset.</summary>
    public decimal NetAmount { get; set; }

    /// <summary>Gets or sets who pays: a_pays_b, b_pays_a or balanced.</summary>
    public string NetDirection { get; set; } = IntercompanyVocabulary.Balanced;

    /// <summary>Gets or sets the difference made by the conversion of foreign items.</summary>
    public decimal FxVariance { get; set; }

    /// <summary>Gets or sets the difference closed as rounding.</summary>
    public decimal AmountVariance { get; set; }

    /// <summary>Gets or sets why it was cancelled.</summary>
    public string? CancelReason { get; set; }

    /// <summary>Gets or sets when it was applied.</summary>
    public DateTime? ConfirmedAt { get; set; }

    /// <summary>Gets or sets the version, raised by every change of state.</summary>
    public int Version { get; set; } = 1;

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
