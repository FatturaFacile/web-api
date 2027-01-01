// <copyright file="RtiPortalLink.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ReturnableItems;

/// <summary>The hashed token of a statement portal link.</summary>
public sealed class RtiPortalLink : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the counterparty type.</summary>
    public string CounterpartyType { get; set; } = RtiVocabulary.Customer;

    /// <summary>Gets or sets the counterparty id.</summary>
    public Guid CounterpartyId { get; set; }

    /// <summary>Gets or sets the token hash.</summary>
    public string TokenHash { get; set; } = string.Empty;

    /// <summary>Gets or sets the expires at.</summary>
    public DateTime ExpiresAt { get; set; }

    /// <summary>Gets or sets the last used at.</summary>
    public DateTime? LastUsedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
