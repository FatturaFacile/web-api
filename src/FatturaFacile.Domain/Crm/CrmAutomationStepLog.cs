// <copyright file="CrmAutomationStepLog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Crm;

/// <summary>An executed step of an enrolment.</summary>
public sealed class CrmAutomationStepLog : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the enrolment.</summary>
    public Guid EnrollmentId { get; set; }

    /// <summary>Gets or sets the step.</summary>
    public Guid? StepId { get; set; }

    /// <summary>Gets or sets the position of the step.</summary>
    public int Position { get; set; }

    /// <summary>Gets or sets the kind of the step.</summary>
    public string StepType { get; set; } = string.Empty;

    /// <summary>Gets or sets the outcome.</summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>Gets or sets the detail of the outcome.</summary>
    public string? Message { get; set; }

    /// <summary>Gets or sets when it ran.</summary>
    public DateTime ExecutedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
