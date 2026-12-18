// <copyright file="Timesheet.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>The hours an employee worked on a day, with their labour cost, waiting for approval.</summary>
public sealed class Timesheet : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the employee.</summary>
    public Guid EmployeeId { get; set; }

    /// <summary>Gets or sets the project the hours belong to.</summary>
    public Guid? ProjectId { get; set; }

    /// <summary>Gets or sets the task the hours belong to.</summary>
    public Guid? TaskId { get; set; }

    /// <summary>Gets or sets the cost center the labour cost is charged to.</summary>
    public Guid? CostCenterId { get; set; }

    /// <summary>Gets or sets the number shown to people, unique within the tenant.</summary>
    public string TimesheetNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the day worked.</summary>
    public DateOnly WorkDate { get; set; }

    /// <summary>Gets or sets the regular hours.</summary>
    public decimal RegularHours { get; set; }

    /// <summary>Gets or sets the overtime hours.</summary>
    public decimal OvertimeHours { get; set; }

    /// <summary>Gets or sets the regular and the overtime hours together.</summary>
    public decimal TotalHours { get; set; }

    /// <summary>Gets or sets the hours that can be billed.</summary>
    public decimal BillableHours { get; set; }

    /// <summary>Gets or sets the hourly cost of the employee on the day.</summary>
    public decimal HourlyCostRate { get; set; }

    /// <summary>Gets or sets the labour cost of the hours.</summary>
    public decimal TotalLaborCost { get; set; }

    /// <summary>Gets or sets the status, see <see cref="TimesheetStatuses"/>.</summary>
    public string Status { get; set; } = TimesheetStatuses.Submitted;

    /// <summary>Gets or sets the workflow that decides the timesheet.</summary>
    public Guid? WorkflowInstanceId { get; set; }

    /// <summary>Gets or sets a value indicating whether a workflow holds the timesheet.</summary>
    public bool IsLocked { get; set; }

    /// <summary>Gets or sets the user who approved.</summary>
    public Guid? ApprovedByUserId { get; set; }

    /// <summary>Gets or sets the moment of the approval, in UTC.</summary>
    public DateTime? ApprovedAt { get; set; }

    /// <summary>Gets or sets what was worked on.</summary>
    public string? Description { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
