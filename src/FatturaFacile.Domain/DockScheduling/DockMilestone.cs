// <copyright file="DockMilestone.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DockScheduling;

/// <summary>An append-only, hash chained dwell time milestone of a booking.</summary>
public sealed class DockMilestone : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>Gets or sets the tenant id.</summary>
    public Guid? TenantId { get; set; }

    /// <summary>Gets or sets the company id.</summary>
    public Guid? CompanyId { get; set; }

    /// <summary>Gets or sets the booking id.</summary>
    public Guid BookingId { get; set; }

    /// <summary>Gets or sets the sequence.</summary>
    public int Sequence { get; set; }

    /// <summary>Gets or sets the milestone.</summary>
    public string Milestone { get; set; } = string.Empty;

    /// <summary>Gets or sets the occurred at.</summary>
    public DateTime OccurredAt { get; set; }

    /// <summary>Gets or sets the previous hash.</summary>
    public string? PreviousHash { get; set; }

    /// <summary>Gets or sets the hash.</summary>
    public string Hash { get; set; } = string.Empty;

    /// <summary>Gets or sets the context.</summary>
    public string? Context { get; set; }

    /// <summary>Assign tenant.</summary>
    /// <param name="tenantId">The tenant id.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Assign company.</summary>
    /// <param name="companyId">The company id.</param>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
