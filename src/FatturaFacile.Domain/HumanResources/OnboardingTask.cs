// <copyright file="OnboardingTask.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>One task of an onboarding checklist.</summary>
public sealed class OnboardingTask : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the checklist.</summary>
    public Guid OnboardingChecklistId { get; set; }

    /// <summary>Gets or sets the title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the code of an offboarding task (see <see cref="OffboardingTaskCodes"/>); null for an onboarding task.</summary>
    public string? Code { get; set; }

    /// <summary>Gets or sets the day the task is due.</summary>
    public DateOnly? DueOn { get; set; }

    /// <summary>Gets or sets the position in the checklist.</summary>
    public int SortOrder { get; set; }

    /// <summary>Gets or sets the instant the task was done.</summary>
    public DateTime? CompletedAt { get; set; }

    /// <summary>Gets or sets who did the task.</summary>
    public Guid? CompletedBy { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
