// <copyright file="PrjPhase.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ProjectManagement;

/// <summary>A phase of a project (table "prj_phases").</summary>
public sealed class PrjPhase : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the project.</summary>
    public Guid ProjectId { get; set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the position in the project.</summary>
    public int SequenceOrder { get; set; } = 1;

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = PrjVocabulary.PhasePending;

    /// <summary>Gets or sets the planned start.</summary>
    public DateOnly PlannedStartDate { get; set; }

    /// <summary>Gets or sets the planned end.</summary>
    public DateOnly PlannedEndDate { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
