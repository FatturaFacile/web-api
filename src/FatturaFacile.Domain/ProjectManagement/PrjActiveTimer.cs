// <copyright file="PrjActiveTimer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ProjectManagement;

/// <summary>The running or paused timer of a person; at most one per person.</summary>
public sealed class PrjActiveTimer : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the person.</summary>
    public Guid EmployeeUserId { get; set; }

    /// <summary>Gets or sets the project.</summary>
    public Guid ProjectId { get; set; }

    /// <summary>Gets or sets the WBS node.</summary>
    public Guid? WbsNodeId { get; set; }

    /// <summary>Gets or sets the activity type.</summary>
    public string ActivityTypeCode { get; set; } = PrjTimesheetVocabulary.DefaultActivity;

    /// <summary>Gets or sets a value indicating whether the time is billed to the customer.</summary>
    public bool IsBillable { get; set; }

    /// <summary>Gets or sets what is being done.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the start of the running stretch, reset on resume.</summary>
    public DateTime StartedAt { get; set; }

    /// <summary>Gets or sets the seconds of the stretches closed by pauses.</summary>
    public int AccumulatedSeconds { get; set; }

    /// <summary>Gets or sets a value indicating whether the timer is paused.</summary>
    public bool IsPaused { get; set; }

    /// <summary>Counts the seconds so far: the closed stretches plus the running one.</summary>
    /// <param name="now">The current instant in UTC.</param>
    /// <returns>The elapsed seconds.</returns>
    public int ElapsedSeconds(DateTime now) =>
        IsPaused ? AccumulatedSeconds : AccumulatedSeconds + (int)Math.Max(0d, (now - StartedAt).TotalSeconds);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
