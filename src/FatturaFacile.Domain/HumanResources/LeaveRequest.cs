// <copyright file="LeaveRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>A request of absence.</summary>
public sealed class LeaveRequest : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the employee.</summary>
    public Guid EmployeeId { get; set; }

    /// <summary>Gets or sets the leave type.</summary>
    public Guid LeaveTypeId { get; set; }

    /// <summary>Gets or sets the number shown to people, unique within the tenant.</summary>
    public string RequestNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the first day of absence.</summary>
    public DateOnly StartDate { get; set; }

    /// <summary>Gets or sets the last day of absence.</summary>
    public DateOnly EndDate { get; set; }

    /// <summary>Gets or sets the requested hours.</summary>
    public decimal TotalHours { get; set; }

    /// <summary>Gets or sets the requested days, from the daily hours of the contract.</summary>
    public decimal TotalDays { get; set; }

    /// <summary>Gets or sets the status, see <see cref="LeaveRequestStatuses"/>.</summary>
    public string Status { get; set; } = LeaveRequestStatuses.Pending;

    /// <summary>Gets or sets the reason, encrypted: it may reveal health data.</summary>
    public string? Reason { get; set; }

    /// <summary>Gets or sets the medical certificate reference, encrypted.</summary>
    public string? MedicalCertificateRef { get; set; }

    /// <summary>Gets or sets a value indicating whether a workflow decides the request.</summary>
    public bool IsLocked { get; set; }

    /// <summary>Gets or sets the user who approved.</summary>
    public Guid? ApprovedByUserId { get; set; }

    /// <summary>Gets or sets the moment of the approval.</summary>
    public DateTime? ApprovedAt { get; set; }

    /// <summary>Gets or sets the reason of the refusal.</summary>
    public string? RejectionReason { get; set; }

    /// <summary>Gets or sets the moment of the cancellation.</summary>
    public DateTime? CancelledAt { get; set; }

    /// <summary>Gets or sets the user who cancelled.</summary>
    public Guid? CancelledByUserId { get; set; }

    /// <summary>Gets or sets the reason of the cancellation.</summary>
    public string? CancellationReason { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
