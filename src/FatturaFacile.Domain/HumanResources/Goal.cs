// <copyright file="Goal.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>
/// A goal of the company, of a team or of an employee. A goal may cascade from a parent goal of a higher level and its progress
/// comes from its key results, or from its child goals.
/// </summary>
public sealed class Goal : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the cycle.</summary>
    public Guid GoalCycleId { get; set; }

    /// <summary>Gets or sets the goal this one cascades from.</summary>
    public Guid? ParentGoalId { get; set; }

    /// <summary>Gets or sets the level (see <see cref="GoalLevels"/>).</summary>
    public string Level { get; set; } = GoalLevels.Employee;

    /// <summary>Gets or sets the employee of an employee goal.</summary>
    public Guid? EmployeeId { get; set; }

    /// <summary>Gets or sets the team of a team goal.</summary>
    public Guid? TeamId { get; set; }

    /// <summary>Gets or sets the title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the weight of the goal among its siblings.</summary>
    public decimal Weight { get; set; } = 1m;

    /// <summary>Gets or sets the due day.</summary>
    public DateOnly? DueOn { get; set; }

    /// <summary>Gets or sets the status (see <see cref="GoalStatuses"/>).</summary>
    public string Status { get; set; } = GoalStatuses.Draft;

    /// <summary>Gets or sets the progress, from 0 to 100.</summary>
    public decimal Progress { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
