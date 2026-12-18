// <copyright file="StaffingNeed.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>How many people a department needs on a shift type, for weekdays, weekends or holidays.</summary>
public sealed class StaffingNeed : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the department.</summary>
    public Guid DepartmentId { get; set; }

    /// <summary>Gets or sets the shift type.</summary>
    public Guid ShiftTypeId { get; set; }

    /// <summary>Gets or sets the kind of day (see <see cref="StaffingDayKinds"/>).</summary>
    public string DayKind { get; set; } = StaffingDayKinds.Weekday;

    /// <summary>Gets or sets the people needed.</summary>
    public int RequiredCount { get; set; }

    /// <summary>Gets or sets the first day of validity.</summary>
    public DateOnly ValidFrom { get; set; }

    /// <summary>Gets or sets the last day of validity; null for no end.</summary>
    public DateOnly? ValidTo { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
