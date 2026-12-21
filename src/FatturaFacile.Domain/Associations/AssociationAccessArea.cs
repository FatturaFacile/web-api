// <copyright file="AssociationAccessArea.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>
/// A physical area or facility controlled by badge/QR readers ("assoc_access_areas").
/// </summary>
public sealed class AssociationAccessArea : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the optional department identifier.</summary>
    public Guid? DepartmentId { get; set; }

    /// <summary>Gets or sets the unique area code within the tenant.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the display name of the area.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the optional maximum occupancy capacity.</summary>
    public int? Capacity { get; set; }

    /// <summary>Gets or sets a value indicating whether overdue fees deny entry.</summary>
    public bool CheckFee { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether a valid medical certificate is required.</summary>
    public bool CheckCertificate { get; set; }

    /// <summary>Gets or sets the optional required certificate kind ("non_competitive" or "competitive").</summary>
    public string? RequiredCertificate { get; set; }

    /// <summary>Gets or sets a value indicating whether entry requires an active course lesson now.</summary>
    public bool CheckCourse { get; set; }

    /// <summary>Gets or sets the grace window in minutes before and after a lesson.</summary>
    public int CourseMarginMinutes { get; set; } = 30;

    /// <summary>Gets or sets a value indicating whether this area is active.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
