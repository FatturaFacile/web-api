// <copyright file="RpEmployeeSkillProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ResourceCapacity;

/// <summary>The proficiency of an employee in a skill.</summary>
public sealed class RpEmployeeSkillProfile : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the employee.</summary>
    public Guid EmployeeId { get; set; }

    /// <summary>Gets or sets the skill.</summary>
    public Guid SkillId { get; set; }

    /// <summary>Gets or sets the level, from 1 to 5.</summary>
    public int ProficiencyLevel { get; set; }

    /// <summary>Gets or sets the last day the profile is valid; null when it does not expire.</summary>
    public DateOnly? ValidUntilDate { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
