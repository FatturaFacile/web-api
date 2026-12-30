// <copyright file="IntercompanyReconciliationItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Intercompany;

/// <summary>
/// A document of entity A compared with the supplier document of entity B that should mirror it.
/// </summary>
public sealed class IntercompanyReconciliationItem : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant that owns the group.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the batch.</summary>
    public Guid BatchId { get; set; }

    /// <summary>Gets or sets the consolidation group.</summary>
    public Guid GroupId { get; set; }

    /// <summary>Gets or sets the issuing entity.</summary>
    public Guid EntityATenantId { get; set; }

    /// <summary>Gets or sets the receiving entity.</summary>
    public Guid EntityBTenantId { get; set; }

    /// <summary>Gets or sets the issued document.</summary>
    public Guid? ADocumentId { get; set; }

    /// <summary>Gets or sets the number of the issued document.</summary>
    public string? ADocumentNumber { get; set; }

    /// <summary>Gets or sets the date of the issued document.</summary>
    public DateOnly? ADocumentDate { get; set; }

    /// <summary>Gets or sets the currency of the issued document.</summary>
    public string? ACurrency { get; set; }

    /// <summary>Gets or sets the gross amount of the issued document.</summary>
    public decimal? AAmount { get; set; }

    /// <summary>Gets or sets the tax of the issued document.</summary>
    public decimal? ATax { get; set; }

    /// <summary>Gets or sets the supplier document.</summary>
    public Guid? BDocumentId { get; set; }

    /// <summary>Gets or sets the number of the supplier document.</summary>
    public string? BDocumentNumber { get; set; }

    /// <summary>Gets or sets the date of the supplier document.</summary>
    public DateOnly? BDocumentDate { get; set; }

    /// <summary>Gets or sets the currency of the supplier document.</summary>
    public string? BCurrency { get; set; }

    /// <summary>Gets or sets the gross amount of the supplier document.</summary>
    public decimal? BAmount { get; set; }

    /// <summary>Gets or sets the tax of the supplier document.</summary>
    public decimal? BTax { get; set; }

    /// <summary>Gets or sets the difference in the document currency.</summary>
    public decimal Difference { get; set; }

    /// <summary>Gets or sets the difference in the group currency.</summary>
    public decimal DifferenceGroupCurrency { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = IntercompanyVocabulary.Unmatched;

    /// <summary>Gets or sets the anomaly type.</summary>
    public string AnomalyType { get; set; } = IntercompanyVocabulary.NoAnomaly;

    /// <summary>Gets or sets the anomaly reason code.</summary>
    public string? AnomalyReason { get; set; }

    /// <summary>Gets or sets how the pair was matched: exact, tolerance or manual.</summary>
    public string? MatchKind { get; set; }

    /// <summary>Gets or sets why the item was disputed, written off or adjusted.</summary>
    public string? ResolutionReason { get; set; }

    /// <summary>Gets or sets the amount of the adjustment.</summary>
    public decimal? AdjustmentAmount { get; set; }

    /// <summary>Gets or sets who resolved the item.</summary>
    public Guid? ResolvedBy { get; set; }

    /// <summary>Gets or sets when the item was resolved.</summary>
    public DateTime? ResolvedAt { get; set; }

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
