// <copyright file="ListCoursesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Courses;

/// <summary>Handles <see cref="ListCoursesQuery"/>.</summary>
/// <param name="courses">The course repository.</param>
/// <param name="gridQuery">The grid executor.</param>
public sealed class ListCoursesQueryHandler(
    IRepository<AssociationCourse> courses,
    IGridQuery gridQuery)
    : IRequestHandler<ListCoursesQuery, GridResult<CourseDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<CourseDto>> Handle(ListCoursesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<CourseDto>> HandleCoreAsync(ListCoursesQuery request, CancellationToken cancellationToken)
    {
        var source = courses.Query();
        if (!string.IsNullOrWhiteSpace(request.Kind))
        {
            source = source.Where(c => c.Kind == request.Kind);
        }

        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            source = source.Where(c => c.Status == request.Status);
        }

        if (request.DisciplineId is { } disciplineId)
        {
            source = source.Where(c => c.DisciplineId == disciplineId);
        }

        if (request.YearId is { } yearId)
        {
            source = source.Where(c => c.YearId == yearId);
        }

        var result = await gridQuery.ExecuteAsync(
            source.OrderByDescending(c => c.StartsOn).ThenBy(c => c.Id),
            CourseListing.Columns,
            request.Grid,
            page => page,
            cancellationToken).ConfigureAwait(false);
        return result.Map(CourseListing.ToDto);
    }
}
