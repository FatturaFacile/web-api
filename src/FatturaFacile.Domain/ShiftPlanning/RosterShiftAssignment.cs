// <copyright file="RosterShiftAssignment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ShiftPlanning;

/// <summary>A shift of a roster period; without an employee it is an open shift.</summary>
public sealed class RosterShiftAssignment : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the roster period.</summary>
    public Guid RosterSchedulePeriodId { get; set; }

    /// <summary>Gets or sets the employee, or null for an open shift.</summary>
    public Guid? EmployeeId { get; set; }

    /// <summary>Gets or sets the local day of the shift.</summary>
    public DateOnly ShiftDate { get; set; }

    /// <summary>Gets or sets the shift template.</summary>
    public Guid ShiftTemplateId { get; set; }

    /// <summary>Gets or sets the start (UTC).</summary>
    public DateTime StartAt { get; set; }

    /// <summary>Gets or sets the end (UTC).</summary>
    public DateTime EndAt { get; set; }

    /// <summary>Gets or sets the role or skill the shift requires.</summary>
    public Guid? RequiredRoleOrSkillId { get; set; }

    /// <summary>Gets or sets the estimated labour cost.</summary>
    public decimal EstimatedLaborCost { get; set; }

    /// <summary>Gets or sets the surcharge breakdown as JSON.</summary>
    public string? SurchargeBreakdownJson { get; set; }

    /// <summary>Gets or sets the findings of the compliance rules as a JSON array.</summary>
    public string? ComplianceWarningsJson { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
