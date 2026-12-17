// <copyright file="CmmsPlanDetail.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Cmms;

/// <summary>What the CMMS adds to a maintenance plan: its triggers, procedure and priority.</summary>
public sealed class CmmsPlanDetail : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the maintenance plan.</summary>
    public Guid PlanId { get; set; }

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the calendar interval of a time or hybrid plan.</summary>
    public int? TimeInterval { get; set; }

    /// <summary>Gets or sets the unit of the calendar interval.</summary>
    public string? TimeUnit { get; set; }

    /// <summary>Gets or sets the days after the due date before the plan is overdue.</summary>
    public int ToleranceDays { get; set; }

    /// <summary>Gets or sets the estimated duration in minutes.</summary>
    public int DurationMinutes { get; set; } = 60;

    /// <summary>Gets or sets the priority of the work orders of the plan.</summary>
    public string Priority { get; set; } = CmmsPlanVocabulary.DefaultPriority;

    /// <summary>Gets or sets the required skills as a JSON array.</summary>
    public string? RequiredSkills { get; set; }

    /// <summary>Gets or sets the safety instructions.</summary>
    public string? SafetyInstructions { get; set; }

    /// <summary>Gets or sets the lock-out/tag-out procedure.</summary>
    public string? LotoProcedure { get; set; }

    /// <summary>Gets or sets the date the current calendar cycle started from.</summary>
    public DateOnly? AnchorDate { get; set; }

    /// <summary>Gets or sets when the last work order of the plan was generated.</summary>
    public DateTime? LastGeneratedAt { get; set; }

    /// <summary>Assigns the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
