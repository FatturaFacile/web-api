// <copyright file="CmmsPlanTask.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Cmms;

/// <summary>A checklist step of a maintenance plan.</summary>
public sealed class CmmsPlanTask : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the maintenance plan.</summary>
    public Guid PlanId { get; set; }

    /// <summary>Gets or sets the position in the checklist, from one.</summary>
    public int Sequence { get; set; } = 1;

    /// <summary>Gets or sets the title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the kind of result the step records.</summary>
    public string TaskType { get; set; } = CmmsPlanVocabulary.BooleanTask;

    /// <summary>Gets or sets the unit of a measurement.</summary>
    public string? Unit { get; set; }

    /// <summary>Gets or sets the lowest accepted measurement.</summary>
    public decimal? MinValue { get; set; }

    /// <summary>Gets or sets the highest accepted measurement.</summary>
    public decimal? MaxValue { get; set; }

    /// <summary>Gets or sets a value indicating whether the step must be done.</summary>
    public bool IsRequired { get; set; } = true;

    /// <summary>Assigns the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
