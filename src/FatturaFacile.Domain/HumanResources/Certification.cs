// <copyright file="Certification.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>A certification held by an employee, or a certification of the catalog when it has no employee.</summary>
public sealed class Certification : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the employee, or null for a catalog entry.</summary>
    public Guid? EmployeeId { get; set; }

    /// <summary>Gets or sets the course that grants it.</summary>
    public Guid? CourseId { get; set; }

    /// <summary>Gets or sets the code.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the number of the certificate.</summary>
    public string? CertificateNumber { get; set; }

    /// <summary>Gets or sets the issuing authority.</summary>
    public string IssuingAuthority { get; set; } = "National Safety Board";

    /// <summary>Gets or sets the day it was issued.</summary>
    public DateOnly? IssueDate { get; set; }

    /// <summary>Gets or sets the day it expires.</summary>
    public DateOnly? ExpiryDate { get; set; }

    /// <summary>Gets or sets the status (catalog, active, expiring_soon, expired, revoked).</summary>
    public string Status { get; set; } = "active";

    /// <summary>Gets or sets a value indicating whether the certification is mandatory.</summary>
    public bool IsMandatory { get; set; }

    /// <summary>Gets or sets the instant the renewal alert was sent.</summary>
    public DateTime? RenewalAlertSentAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
