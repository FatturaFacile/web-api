// <copyright file="ShiftPublication.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>A publication of the plan to the employees, with the findings of the working time rules and why they were acknowledged.</summary>
public sealed class ShiftPublication : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the first day of the published period.</summary>
    public DateOnly PeriodFrom { get; set; }

    /// <summary>Gets or sets the last day of the published period.</summary>
    public DateOnly PeriodTo { get; set; }

    /// <summary>Gets or sets the department the publication is limited to.</summary>
    public Guid? DepartmentId { get; set; }

    /// <summary>Gets or sets the shifts published.</summary>
    public int ShiftCount { get; set; }

    /// <summary>Gets or sets the employees who received shifts.</summary>
    public int EmployeeCount { get; set; }

    /// <summary>Gets or sets the findings of the working time rules, as a JSON array.</summary>
    public string? Violations { get; set; }

    /// <summary>Gets or sets the reason given to publish despite blocking findings.</summary>
    public string? AcknowledgementReason { get; set; }

    /// <summary>Gets or sets the user who published.</summary>
    public Guid? PublishedBy { get; set; }

    /// <summary>Gets or sets the instant of the publication, in UTC.</summary>
    public DateTime PublishedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
