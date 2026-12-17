// <copyright file="EmployeeLifecycleEvent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>An entry of the employment history: hiring, probation, promotion, transfer, termination.</summary>
public sealed class EmployeeLifecycleEvent : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the employee.</summary>
    public Guid EmployeeId { get; set; }

    /// <summary>Gets or sets the kind of event.</summary>
    public string EventType { get; set; } = string.Empty;

    /// <summary>Gets or sets the date the change takes effect.</summary>
    public DateOnly EffectiveDate { get; set; }

    /// <summary>Gets or sets the status before the event.</summary>
    public string? FromStatus { get; set; }

    /// <summary>Gets or sets the status after the event.</summary>
    public string ToStatus { get; set; } = string.Empty;

    /// <summary>Gets or sets the department before the event.</summary>
    public Guid? FromDepartmentId { get; set; }

    /// <summary>Gets or sets the position before the event.</summary>
    public Guid? FromPositionId { get; set; }

    /// <summary>Gets or sets the job grade before the event.</summary>
    public Guid? FromJobGradeId { get; set; }

    /// <summary>Gets or sets further facts of the event as a JSON object.</summary>
    public string? Snapshot { get; set; }

    /// <summary>Gets or sets the department after the event.</summary>
    public Guid? ToDepartmentId { get; set; }

    /// <summary>Gets or sets the position after the event.</summary>
    public Guid? ToPositionId { get; set; }

    /// <summary>Gets or sets the job grade after the event.</summary>
    public Guid? ToJobGradeId { get; set; }

    /// <summary>Gets or sets the salary before the event.</summary>
    public decimal? FromSalary { get; set; }

    /// <summary>Gets or sets the salary after the event.</summary>
    public decimal? ToSalary { get; set; }

    /// <summary>Gets or sets the reason.</summary>
    public string? Reason { get; set; }

    /// <summary>Gets or sets the user who started the change.</summary>
    public Guid? InitiatedByUserId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
