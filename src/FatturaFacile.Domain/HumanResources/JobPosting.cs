// <copyright file="JobPosting.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>A vacancy of the company that candidates can apply for.</summary>
public sealed class JobPosting : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the department.</summary>
    public Guid? DepartmentId { get; set; }

    /// <summary>Gets or sets the position the vacancy fills.</summary>
    public Guid? PositionId { get; set; }

    /// <summary>Gets or sets the place of work.</summary>
    public string? Location { get; set; }

    /// <summary>Gets or sets the employment type.</summary>
    public string EmploymentType { get; set; } = "full_time";

    /// <summary>Gets or sets the status (see <see cref="JobPostingStatuses"/>).</summary>
    public string Status { get; set; } = JobPostingStatuses.Draft;

    /// <summary>Gets or sets the day the posting opens.</summary>
    public DateOnly? OpensOn { get; set; }

    /// <summary>Gets or sets the day the posting closes.</summary>
    public DateOnly? ClosesOn { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
