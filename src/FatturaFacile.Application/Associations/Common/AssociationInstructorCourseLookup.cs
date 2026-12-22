// <copyright file="AssociationInstructorCourseLookup.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Associations.Common;

/// <summary>
/// Resolves active courses taught by an instructor member.
/// </summary>
/// <param name="instructors">The course instructor repository.</param>
/// <param name="courses">The course repository.</param>
public sealed class AssociationInstructorCourseLookup(
    IRepository<AssociationCourseInstructor> instructors,
    IRepository<AssociationCourse> courses)
{
    /// <summary>
    /// Returns all courses the member is currently assigned to teach on <paramref name="today"/>.
    /// </summary>
    /// <param name="memberId">The instructor member identifier.</param>
    /// <param name="today">The reference date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The active taught courses.</returns>
    public async Task<IReadOnlyList<AssociationCourse>> GetCoursesForInstructorAsync(
        Guid memberId,
        DateOnly today,
        CancellationToken cancellationToken = default)
    {
        var assignments = await instructors.ListAsync(
            i => i.MemberId == memberId && (i.ValidFrom == null || i.ValidFrom <= today),
            cancellationToken).ConfigureAwait(false);

        var courseIds = assignments
            .Where(a => a.ValidTo is null || a.ValidTo >= today)
            .Select(a => a.CourseId)
            .Distinct()
            .ToHashSet();

        return courseIds.Count == 0
            ? []
            : await courses.ListAsync(c => courseIds.Contains(c.Id), cancellationToken).ConfigureAwait(false);
    }
}
