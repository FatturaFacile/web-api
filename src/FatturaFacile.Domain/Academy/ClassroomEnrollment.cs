// <copyright file="ClassroomEnrollment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Academy;

/// <summary>
/// A student of a cohort.
/// </summary>
/// <param name="cohortId">The cohort.</param>
/// <param name="userId">The student.</param>
/// <param name="enrolledAt">When the student joined.</param>
public sealed class ClassroomEnrollment(Guid cohortId, Guid userId, DateTime enrolledAt) : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the cohort.</summary>
    public Guid CohortId { get; } = cohortId;

    /// <summary>Gets the student.</summary>
    public Guid UserId { get; } = userId;

    /// <summary>Gets when the student joined.</summary>
    public DateTime EnrolledAt { get; } = enrolledAt;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
