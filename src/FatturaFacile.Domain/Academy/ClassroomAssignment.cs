// <copyright file="ClassroomAssignment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Academy;

/// <summary>
/// A track assigned to a cohort, optionally with a due date.
/// </summary>
/// <param name="cohortId">The cohort.</param>
/// <param name="trackId">The track.</param>
/// <param name="dueDate">The due date.</param>
public sealed class ClassroomAssignment(Guid cohortId, Guid trackId, DateOnly? dueDate) : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the cohort.</summary>
    public Guid CohortId { get; } = cohortId;

    /// <summary>Gets the track.</summary>
    public Guid TrackId { get; } = trackId;

    /// <summary>Gets the due date.</summary>
    public DateOnly? DueDate { get; private set; } = dueDate;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
