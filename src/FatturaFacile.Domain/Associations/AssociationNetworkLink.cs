// <copyright file="AssociationNetworkLink.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>
/// The affiliation of a company to a parent body ("assoc_network_links"). The row belongs to the affiliate: the
/// tenant filter hides it from the parent.
/// </summary>
public sealed class AssociationNetworkLink : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>A request waiting for the consent of the affiliate.</summary>
    public const string PendingStatus = "pending";

    /// <summary>A consent in force.</summary>
    public const string ActiveStatus = "active";

    /// <summary>A withdrawn consent.</summary>
    public const string WithdrawnStatus = "withdrawn";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the parent body.</summary>
    public Guid ParentTenantId { get; set; }

    /// <summary>Gets or sets the status: pending, active or withdrawn.</summary>
    public string Status { get; set; } = PendingStatus;

    /// <summary>Gets or sets when the parent asked (UTC).</summary>
    public DateTime RequestedAt { get; set; }

    /// <summary>Gets or sets when the consent was given (UTC).</summary>
    public DateTime? ConsentGrantedAt { get; set; }

    /// <summary>Gets or sets who gave the consent.</summary>
    public Guid? ConsentGrantedBy { get; set; }

    /// <summary>Gets or sets when the consent was withdrawn (UTC).</summary>
    public DateTime? ConsentWithdrawnAt { get; set; }

    /// <summary>Gets or sets who withdrew the consent.</summary>
    public Guid? ConsentWithdrawnBy { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
