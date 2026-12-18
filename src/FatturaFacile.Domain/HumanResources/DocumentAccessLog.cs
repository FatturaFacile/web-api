// <copyright file="DocumentAccessLog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>Append-only proof of what happened to a delivered document.</summary>
public sealed class DocumentAccessLog : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the delivery.</summary>
    public Guid DeliveryId { get; set; }

    /// <summary>Gets or sets the employee the document belongs to.</summary>
    public Guid EmployeeId { get; set; }

    /// <summary>Gets or sets the user who acted.</summary>
    public Guid? ActorUserId { get; set; }

    /// <summary>Gets or sets the action, see <see cref="DocumentAccessActions"/>.</summary>
    public string Action { get; set; } = string.Empty;

    /// <summary>Gets or sets the address of the actor.</summary>
    public string? IpAddress { get; set; }

    /// <summary>Gets or sets the user agent of the actor.</summary>
    public string? UserAgent { get; set; }

    /// <summary>Gets or sets when it happened.</summary>
    public DateTime OccurredAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
