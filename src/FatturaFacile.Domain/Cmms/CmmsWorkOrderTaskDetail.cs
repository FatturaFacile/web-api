// <copyright file="CmmsWorkOrderTaskDetail.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Cmms;

/// <summary>The measurement specification of a work order checklist step, copied from the plan.</summary>
public sealed class CmmsWorkOrderTaskDetail : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the work order checklist step.</summary>
    public Guid TaskId { get; set; }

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

    /// <summary>Gets or sets the outcome of a check.</summary>
    public bool? ResultBoolean { get; set; }

    /// <summary>Gets or sets the measured value.</summary>
    public decimal? ResultValue { get; set; }

    /// <summary>Gets or sets the written answer.</summary>
    public string? ResultText { get; set; }

    /// <summary>Gets or sets a value indicating whether the result is within limits.</summary>
    public bool? IsOk { get; set; }

    /// <summary>Assigns the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
