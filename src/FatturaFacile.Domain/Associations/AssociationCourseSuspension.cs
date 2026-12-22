// <copyright file="AssociationCourseSuspension.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>
/// A date range during which a course is suspended ("assoc_course_suspensions").
/// </summary>
public sealed class AssociationCourseSuspension : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the course identifier.</summary>
    public Guid CourseId { get; set; }

    /// <summary>Gets or sets the inclusive suspension start date.</summary>
    public DateOnly StartsOn { get; set; }

    /// <summary>Gets or sets the inclusive suspension end date.</summary>
    public DateOnly EndsOn { get; set; }

    /// <summary>Gets or sets the optional suspension reason.</summary>
    public string? Reason { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
