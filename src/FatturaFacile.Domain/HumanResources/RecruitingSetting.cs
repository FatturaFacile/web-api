// <copyright file="RecruitingSetting.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>The retention of the candidate data of a company (one row per company).</summary>
public sealed class RecruitingSetting : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The days an ended application is kept when the company has not chosen.</summary>
    public const int DefaultRetentionDays = 180;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the days an ended application is kept.</summary>
    public int RetentionDays { get; set; } = DefaultRetentionDays;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
