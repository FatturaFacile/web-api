// <copyright file="Position.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>A budgeted position of the organisation, with its succession plan.</summary>
public sealed class Position : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code, unique within the tenant.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the job title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the department.</summary>
    public Guid? DepartmentId { get; set; }

    /// <summary>Gets or sets the job grade.</summary>
    public Guid? JobGradeId { get; set; }

    /// <summary>Gets or sets the position this one reports to.</summary>
    public Guid? ReportsToPositionId { get; set; }

    /// <summary>Gets or sets the budgeted headcount.</summary>
    public int HeadcountBudget { get; set; } = 1;

    /// <summary>Gets or sets a value indicating whether the role is critical.</summary>
    public bool IsCriticalRole { get; set; }

    /// <summary>Gets or sets the designated successor.</summary>
    public Guid? SuccessorEmployeeId { get; set; }

    /// <summary>Gets or sets the readiness of the successor.</summary>
    public string? ReadinessLevel { get; set; }

    /// <summary>Gets or sets a value indicating whether the position is in use.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
