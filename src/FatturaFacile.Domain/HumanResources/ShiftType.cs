// <copyright file="ShiftType.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>
/// A kind of shift (early, late, night, off, ...). The times are local to the company time zone. A type without a tenant is a
/// shared default that the companies read and cannot change.
/// </summary>
public sealed class ShiftType : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code, unique within the company.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the category (see <see cref="ShiftCategories"/>).</summary>
    public string Category { get; set; } = ShiftCategories.Working;

    /// <summary>Gets or sets the local start time.</summary>
    public TimeOnly? StartTime { get; set; }

    /// <summary>Gets or sets the local end time; an end at or before the start crosses midnight.</summary>
    public TimeOnly? EndTime { get; set; }

    /// <summary>Gets or sets the unpaid break, in minutes.</summary>
    public int BreakMinutes { get; set; }

    /// <summary>Gets or sets a value indicating whether the type stands for a paid absence.</summary>
    public bool IsPaidAbsence { get; set; }

    /// <summary>Gets or sets the colour of the board.</summary>
    public string? Color { get; set; }

    /// <summary>Gets or sets a value indicating whether the type can be planned.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
