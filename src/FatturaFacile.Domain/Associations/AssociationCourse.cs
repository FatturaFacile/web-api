// <copyright file="AssociationCourse.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>
/// A recurring course or one-off event ("assoc_courses").
/// </summary>
public sealed class AssociationCourse : BaseEnterpriseEntity, ITenantEntity, IOptimisticallyLocked
{
    /// <summary>Status for an active course.</summary>
    public const string ActiveStatus = "active";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the course kind ("recurring" or "event").</summary>
    public string Kind { get; set; } = "recurring";

    /// <summary>Gets or sets the optional course code.</summary>
    public string? Code { get; set; }

    /// <summary>Gets or sets the course title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the optional description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the optional location.</summary>
    public string? Location { get; set; }

    /// <summary>Gets or sets the optional associative year identifier.</summary>
    public Guid? YearId { get; set; }

    /// <summary>Gets or sets the optional discipline identifier.</summary>
    public Guid? DisciplineId { get; set; }

    /// <summary>Gets or sets the optional department identifier.</summary>
    public Guid? DepartmentId { get; set; }

    /// <summary>Gets or sets the optional default resource identifier.</summary>
    public Guid? ResourceId { get; set; }

    /// <summary>Gets or sets the optional access area identifier.</summary>
    public Guid? AccessAreaId { get; set; }

    /// <summary>Gets or sets the optional cost center identifier.</summary>
    public Guid? CostCenterId { get; set; }

    /// <summary>Gets or sets the optional fee plan identifier.</summary>
    public Guid? FeePlanId { get; set; }

    /// <summary>Gets or sets the inclusive start date.</summary>
    public DateOnly StartsOn { get; set; }

    /// <summary>Gets or sets the optional inclusive end date.</summary>
    public DateOnly? EndsOn { get; set; }

    /// <summary>Gets or sets the optional participant capacity.</summary>
    public int? Capacity { get; set; }

    /// <summary>Gets or sets a value indicating whether waitlist is enabled.</summary>
    public bool WaitlistEnabled { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether registrations close automatically when full.</summary>
    public bool AutoCloseWhenFull { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether registrations are currently open.</summary>
    public bool RegistrationsOpen { get; set; } = true;

    /// <summary>Gets or sets the optional required medical certificate kind.</summary>
    public string? RequiredCertificate { get; set; }

    /// <summary>Gets or sets the status ("active", "closed", "cancelled").</summary>
    public string Status { get; set; } = ActiveStatus;

    /// <inheritdoc/>
    public int LockVersion { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
