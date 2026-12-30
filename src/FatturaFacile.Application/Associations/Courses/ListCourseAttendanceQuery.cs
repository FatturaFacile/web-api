// <copyright file="ListCourseAttendanceQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Associations.Courses;

/// <summary>Lists the attendance of a course.</summary>
/// <param name="Id">The course.</param>
/// <param name="Date">The day filter.</param>
/// <param name="Grid">The grid request.</param>
public sealed record ListCourseAttendanceQuery(
    Guid Id,
    DateOnly? Date,
    GridRequest Grid) : IRequest<GridResult<CourseAttendanceDto>>;
