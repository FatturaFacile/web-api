// <copyright file="TrainingRecord.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>The enrollment of an employee in a training course.</summary>
public sealed class TrainingRecord : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the employee.</summary>
    public Guid EmployeeId { get; set; }

    /// <summary>Gets or sets the course.</summary>
    public Guid CourseId { get; set; }

    /// <summary>Gets or sets the enrollment number.</summary>
    public string EnrollmentNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the status (assigned, pending_approval, in_progress, completed, expired, cancelled).</summary>
    public string Status { get; set; } = "assigned";

    /// <summary>Gets or sets the day the course was assigned.</summary>
    public DateOnly AssignedDate { get; set; }

    /// <summary>Gets or sets the day the course is scheduled.</summary>
    public DateOnly? ScheduledDate { get; set; }

    /// <summary>Gets or sets the day the course was completed.</summary>
    public DateOnly? CompletedDate { get; set; }

    /// <summary>Gets or sets the score.</summary>
    public decimal? Score { get; set; }

    /// <summary>Gets or sets the cost.</summary>
    public decimal CostAmount { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = "EUR";

    /// <summary>Gets or sets a value indicating whether the record can no longer be changed.</summary>
    public bool IsLocked { get; set; }

    /// <summary>Gets or sets a value indicating whether the certificate was issued.</summary>
    public bool CertificateIssued { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
