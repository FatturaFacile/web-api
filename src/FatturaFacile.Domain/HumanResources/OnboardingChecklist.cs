// <copyright file="OnboardingChecklist.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>The tasks of an employee who arrives or leaves, started from a template.</summary>
public sealed class OnboardingChecklist : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the kind (see <see cref="OnboardingKinds"/>).</summary>
    public string Kind { get; set; } = OnboardingKinds.Onboarding;

    /// <summary>Gets or sets the employee.</summary>
    public Guid EmployeeId { get; set; }

    /// <summary>Gets or sets the template the checklist came from.</summary>
    public Guid? OnboardingTemplateId { get; set; }

    /// <summary>Gets or sets the day the due dates count from.</summary>
    public DateOnly? ReferenceDate { get; set; }

    /// <summary>Gets or sets the instant the last task was done.</summary>
    public DateTime? CompletedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
