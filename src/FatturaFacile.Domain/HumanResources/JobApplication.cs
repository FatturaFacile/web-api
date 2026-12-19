// <copyright file="JobApplication.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>The application of a candidate for a job posting; the personal data of the candidate are stored protected.</summary>
public sealed class JobApplication : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the posting applied for.</summary>
    public Guid JobPostingId { get; set; }

    /// <summary>Gets or sets the stage of the pipeline the application is in.</summary>
    public Guid PipelineStageId { get; set; }

    /// <summary>Gets or sets the first name, protected before it is stored.</summary>
    public string FirstName { get; set; } = string.Empty;

    /// <summary>Gets or sets the last name, protected before it is stored.</summary>
    public string LastName { get; set; } = string.Empty;

    /// <summary>Gets or sets the e-mail address, protected before it is stored.</summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>Gets or sets the phone number, protected before it is stored.</summary>
    public string? Phone { get; set; }

    /// <summary>Gets or sets the cover note, protected before it is stored.</summary>
    public string? CoverNote { get; set; }

    /// <summary>Gets or sets where the application came from.</summary>
    public string? Source { get; set; }

    /// <summary>Gets or sets the status (see <see cref="JobApplicationStatuses"/>).</summary>
    public string Status { get; set; } = JobApplicationStatuses.Active;

    /// <summary>Gets or sets the day until the candidate consents to stay in the pool.</summary>
    public DateOnly? ConsentUntil { get; set; }

    /// <summary>Gets or sets the day the application has to be erased by.</summary>
    public DateOnly? RetentionUntil { get; set; }

    /// <summary>Gets or sets the instant the application was decided.</summary>
    public DateTime? DecidedAt { get; set; }

    /// <summary>Gets or sets the employee the candidate became.</summary>
    public Guid? EmployeeId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
