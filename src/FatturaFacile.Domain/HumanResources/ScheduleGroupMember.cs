// <copyright file="ScheduleGroupMember.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>The membership of a user in a schedule group over a period.</summary>
public sealed class ScheduleGroupMember : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the group.</summary>
    public Guid ScheduleGroupId { get; set; }

    /// <summary>Gets or sets the user.</summary>
    public Guid UserId { get; set; }

    /// <summary>Gets or sets the first day of the membership.</summary>
    public DateOnly ValidFrom { get; set; }

    /// <summary>Gets or sets the last day of the membership, or null when it is open.</summary>
    public DateOnly? ValidTo { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
