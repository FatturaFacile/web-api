// <copyright file="JobOpening.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>A job opening of the company, linked to a budgeted position, with its texts by language.</summary>
public sealed class JobOpening : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the reference shown to candidates (JOB-year-code).</summary>
    public string Reference { get; set; } = string.Empty;

    /// <summary>Gets or sets the position the opening fills.</summary>
    public Guid PositionId { get; set; }

    /// <summary>Gets or sets the department of the position when the opening was written.</summary>
    public Guid? DepartmentId { get; set; }

    /// <summary>Gets or sets the place of work.</summary>
    public string LocationSite { get; set; } = string.Empty;

    /// <summary>Gets or sets the employment type.</summary>
    public string EmploymentType { get; set; } = "full_time";

    /// <summary>Gets or sets the seats to fill.</summary>
    public int OpeningsCount { get; set; } = 1;

    /// <summary>Gets or sets the seats filled so far.</summary>
    public int HiresCount { get; set; }

    /// <summary>Gets or sets the lowest public yearly salary.</summary>
    public decimal? SalaryMin { get; set; }

    /// <summary>Gets or sets the highest public yearly salary.</summary>
    public decimal? SalaryMax { get; set; }

    /// <summary>Gets or sets the currency of the public salary range.</summary>
    public string? SalaryCurrency { get; set; }

    /// <summary>Gets or sets the status (see <see cref="JobOpeningStatuses"/>).</summary>
    public string Status { get; set; } = JobOpeningStatuses.Draft;

    /// <summary>Gets or sets the languages the opening is published in, as a JSON array of locales.</summary>
    public string PublishedLanguages { get; set; } = "[]";

    /// <summary>Gets or sets the texts by locale (title, description, requirements, benefits), as a JSON object.</summary>
    public string Translations { get; set; } = "{}";

    /// <summary>Gets or sets the instant the opening was first published.</summary>
    public DateTime? PublishedAt { get; set; }

    /// <summary>Gets or sets the last day the opening is shown.</summary>
    public DateOnly? ClosesAt { get; set; }

    /// <summary>Gets or sets the instant the opening was closed.</summary>
    public DateTime? ClosedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
