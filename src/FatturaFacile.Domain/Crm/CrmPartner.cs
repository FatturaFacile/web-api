// <copyright file="CrmPartner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Crm;

/// <summary>A sales partner.</summary>
public sealed class CrmPartner : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the account.</summary>
    public Guid? AccountId { get; set; }

    /// <summary>Gets or sets the tier.</summary>
    public Guid? TierId { get; set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the type.</summary>
    public string PartnerType { get; set; } = CrmPartnerTypes.Reseller;

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = CrmPartnerStatuses.Prospect;

    /// <summary>Gets or sets the contact address.</summary>
    public string? ContactEmail { get; set; }

    /// <summary>Gets or sets when the partner joined.</summary>
    public DateOnly? JoinedOn { get; set; }

    /// <summary>Gets or sets the revenue won in the last twelve months.</summary>
    public decimal ClosedRevenue { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
