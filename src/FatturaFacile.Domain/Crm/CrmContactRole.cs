// <copyright file="CrmContactRole.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Crm;

/// <summary>The role a contact plays in an account (table "crm_contact_roles").</summary>
public sealed class CrmContactRole : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the account id.</summary>
    public Guid AccountId { get; set; }

    /// <summary>Gets or sets the contact id.</summary>
    public Guid ContactId { get; set; }

    /// <summary>Gets or sets the role.</summary>
    public string Role { get; set; } = CrmContactRoles.Evaluator;

    /// <summary>Gets or sets a value indicating whether the record has the "is primary" flag.</summary>
    public bool IsPrimary { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
