// <copyright file="AssociationCourseInstructor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>
/// Assigns a member as an instructor of a course ("assoc_course_instructors").
/// </summary>
public sealed class AssociationCourseInstructor : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the course identifier.</summary>
    public Guid CourseId { get; set; }

    /// <summary>Gets or sets the instructor member identifier.</summary>
    public Guid MemberId { get; set; }

    /// <summary>Gets or sets the optional inclusive start date.</summary>
    public DateOnly? ValidFrom { get; set; }

    /// <summary>Gets or sets the optional inclusive end date.</summary>
    public DateOnly? ValidTo { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
