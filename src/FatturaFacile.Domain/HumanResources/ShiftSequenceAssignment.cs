// <copyright file="ShiftSequenceAssignment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>An employee following a shift sequence for a period.</summary>
public sealed class ShiftSequenceAssignment : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the employee (the personnel record).</summary>
    public Guid EmployeeId { get; set; }

    /// <summary>Gets or sets the sequence.</summary>
    public Guid ShiftSequenceId { get; set; }

    /// <summary>Gets or sets the first day.</summary>
    public DateOnly StartDate { get; set; }

    /// <summary>Gets or sets the last day; null for no end.</summary>
    public DateOnly? EndDate { get; set; }

    /// <summary>Gets or sets the days the rotation starts further on.</summary>
    public int OffsetDays { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
