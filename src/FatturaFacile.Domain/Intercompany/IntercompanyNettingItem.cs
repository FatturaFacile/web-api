// <copyright file="IntercompanyNettingItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Intercompany;

/// <summary>
/// One open document that a netting run offsets.
/// </summary>
public sealed class IntercompanyNettingItem : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant that owns the group.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the netting run.</summary>
    public Guid NettingRunId { get; set; }

    /// <summary>Gets or sets the order of settlement within the side: the oldest document first.</summary>
    public int Position { get; set; }

    /// <summary>Gets or sets the transaction link.</summary>
    public Guid? TransactionId { get; set; }

    /// <summary>Gets or sets the side: "a" (issued by the first entity) or "b".</summary>
    public string Side { get; set; } = IntercompanyVocabulary.SideA;

    /// <summary>Gets or sets the number of the issued document.</summary>
    public string DocumentNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the currency of the document.</summary>
    public string Currency { get; set; } = string.Empty;

    /// <summary>Gets or sets the open amount in the document currency; negative for a credit note.</summary>
    public decimal OpenAmount { get; set; }

    /// <summary>Gets or sets the offset amount in the netting currency.</summary>
    public decimal AppliedAmount { get; set; }

    /// <summary>Gets or sets the units of the netting currency for one unit of the document currency.</summary>
    public decimal FxRate { get; set; } = 1m;

    /// <summary>Gets or sets the difference made by the conversion.</summary>
    public decimal Variance { get; set; }

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
