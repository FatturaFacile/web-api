// <copyright file="CrmLeadDuplicateCandidate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Crm;

/// <summary>A record that may be the same party as a lead, waiting for a decision.</summary>
public sealed class CrmLeadDuplicateCandidate : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the lead.</summary>
    public Guid LeadId { get; set; }

    /// <summary>Gets or sets the other lead.</summary>
    public Guid? CandidateLeadId { get; set; }

    /// <summary>Gets or sets the matching contact.</summary>
    public Guid? ContactId { get; set; }

    /// <summary>Gets or sets the matching account.</summary>
    public Guid? AccountId { get; set; }

    /// <summary>Gets or sets what matched: "email", "phone", "vat" or "company_fuzzy".</summary>
    public string MatchType { get; set; } = "email";

    /// <summary>Gets or sets the confidence between 0 and 1.</summary>
    public decimal Confidence { get; set; }

    /// <summary>Gets or sets the state: "pending", "merged" or "dismissed".</summary>
    public string Status { get; set; } = "pending";

    /// <summary>Gets or sets who decided.</summary>
    public Guid? ResolvedBy { get; set; }

    /// <summary>Gets or sets when it was decided.</summary>
    public DateTime? ResolvedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
