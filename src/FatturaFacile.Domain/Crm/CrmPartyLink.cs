// <copyright file="CrmPartyLink.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Crm;

/// <summary>The decision taken when an account was linked to the contact master (table "crm_party_link_logs").</summary>
public sealed class CrmPartyLink : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the account id.</summary>
    public Guid AccountId { get; set; }

    /// <summary>Gets or sets the contact id.</summary>
    public Guid? ContactId { get; set; }

    /// <summary>Gets or sets the outcome.</summary>
    public string Outcome { get; set; } = CrmPartyLinkOutcomes.Linked;

    /// <summary>Gets or sets the matched on.</summary>
    public string? MatchedOn { get; set; }

    /// <summary>Gets or sets the candidate contact ids.</summary>
    public string? CandidateContactIds { get; set; }

    /// <summary>Gets or sets the note.</summary>
    public string? Note { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
