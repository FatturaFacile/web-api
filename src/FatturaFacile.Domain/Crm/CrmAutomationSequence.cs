// <copyright file="CrmAutomationSequence.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Crm;

/// <summary>A marketing automation sequence: ordered steps, the trigger that enrols and the exit conditions.</summary>
public sealed class CrmAutomationSequence : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets what is enrolled (see <see cref="CrmSegmentEntities"/>).</summary>
    public string Entity { get; set; } = CrmSegmentEntities.Leads;

    /// <summary>Gets or sets the trigger.</summary>
    public string TriggerType { get; set; } = CrmAutomationTriggers.Manual;

    /// <summary>Gets or sets the segment the subjects must belong to.</summary>
    public Guid? SegmentId { get; set; }

    /// <summary>Gets or sets the exit conditions as a comma-separated list.</summary>
    public string ExitConditions { get; set; } = string.Empty;

    /// <summary>Gets or sets a value indicating whether the sequence enrols.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
