// <copyright file="IntercompanyPartyLink.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Intercompany;

/// <summary>
/// Says which contact of an entity stands for another entity of the group.
/// </summary>
public sealed class IntercompanyPartyLink : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant that owns the group.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the consolidation group.</summary>
    public Guid GroupId { get; set; }

    /// <summary>Gets or sets the entity whose books hold the contact.</summary>
    public Guid EntityTenantId { get; set; }

    /// <summary>Gets or sets the entity the contact stands for.</summary>
    public Guid CounterpartyTenantId { get; set; }

    /// <summary>Gets or sets the contact in the books of the entity.</summary>
    public Guid ContactId { get; set; }

    /// <summary>Gets or sets the role of the contact: customer or supplier.</summary>
    public string Role { get; set; } = IntercompanyVocabulary.Customer;

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
