// <copyright file="PrjTaskDependency.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ProjectManagement;

/// <summary>A logical link between two tasks of a project (table "prj_task_dependencies").</summary>
public sealed class PrjTaskDependency : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the predecessor.</summary>
    public Guid PredecessorTaskId { get; set; }

    /// <summary>Gets or sets the successor.</summary>
    public Guid SuccessorTaskId { get; set; }

    /// <summary>Gets or sets the type of link.</summary>
    public string DependencyType { get; set; } = "finish_to_start";

    /// <summary>Gets or sets the lag in calendar days.</summary>
    public int LagDays { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
