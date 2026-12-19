// <copyright file="ListTrainingCoursesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Talent;

/// <summary>Handles <see cref="ListTrainingCoursesQuery"/>.</summary>
/// <param name="courses">The courses.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListTrainingCoursesQueryHandler(IRepository<TrainingCourse> courses, IGridQuery gridQuery) : IRequestHandler<ListTrainingCoursesQuery, GridResult<TrainingCourseDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<TrainingCourseDto>> Handle(ListTrainingCoursesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<TrainingCourseDto>> HandleCoreAsync(ListTrainingCoursesQuery request, CancellationToken cancellationToken)
    {
        var query = courses.Query().OrderBy(x => x.CourseCode).ThenBy(x => x.Id);
        var result = await gridQuery.ExecuteAsync(query, TalentListing.Courses, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(TalentViews.CourseOf);
    }
}
