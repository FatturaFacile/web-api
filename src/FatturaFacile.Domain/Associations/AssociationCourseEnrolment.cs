// <copyright file="AssociationCourseEnrolment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>
/// Enrolment of a member in a course ("assoc_course_enrolments").
/// </summary>
public sealed class AssociationCourseEnrolment : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Status for an enrolled participant.</summary>
    public const string EnrolledStatus = "enrolled";

    /// <summary>The person waits for a free place.</summary>
    public const string WaitlistedStatus = "waitlisted";

    /// <summary>The person no longer takes part.</summary>
    public const string WithdrawnStatus = "withdrawn";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the course identifier.</summary>
    public Guid CourseId { get; set; }

    /// <summary>Gets or sets the member identifier.</summary>
    public Guid MemberId { get; set; }

    /// <summary>Gets or sets the enrolment status ("enrolled", "waitlist", "withdrawn").</summary>
    public string Status { get; set; } = EnrolledStatus;

    /// <summary>Gets or sets the optional waitlist position.</summary>
    public int? WaitlistPosition { get; set; }

    /// <summary>Gets or sets the date the member enrolled.</summary>
    public DateOnly EnrolledOn { get; set; }

    /// <summary>Gets or sets the optional withdrawal date.</summary>
    public DateOnly? WithdrawnOn { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
