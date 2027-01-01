// <copyright file="CrmConsentRecord.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Crm;

/// <summary>What the CRM knows about a consent entry of the privacy ledger: where it came from and who recorded it.</summary>
public sealed class CrmConsentRecord : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the entry of the consent ledger.</summary>
    public Guid LedgerEntryId { get; set; }

    /// <summary>Gets or sets the source.</summary>
    public string Source { get; set; } = string.Empty;

    /// <summary>Gets or sets the evidence.</summary>
    public string? Evidence { get; set; }

    /// <summary>Gets or sets the user who recorded it.</summary>
    public Guid? RecordedByUserId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
