// <copyright file="CrmAutomationStep.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Crm;

/// <summary>A step of a sequence.</summary>
public sealed class CrmAutomationStep : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the sequence.</summary>
    public Guid SequenceId { get; set; }

    /// <summary>Gets or sets the order, from one.</summary>
    public int Position { get; set; }

    /// <summary>Gets or sets the kind.</summary>
    public string StepType { get; set; } = CrmAutomationStepTypes.Email;

    /// <summary>Gets or sets the days counted from the previous step.</summary>
    public int DelayDays { get; set; }

    /// <summary>Gets or sets the subject.</summary>
    public string? Subject { get; set; }

    /// <summary>Gets or sets the body.</summary>
    public string? Body { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
