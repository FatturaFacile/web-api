// <copyright file="ListCoursesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Associations.Courses;

/// <summary>Lists courses and events.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Kind">The kind filter.</param>
/// <param name="Status">The status filter.</param>
/// <param name="DisciplineId">The discipline filter.</param>
/// <param name="YearId">The year filter.</param>
public sealed record ListCoursesQuery(
    GridRequest Grid,
    string? Kind,
    string? Status,
    Guid? DisciplineId,
    Guid? YearId) : IRequest<GridResult<CourseDto>>;
