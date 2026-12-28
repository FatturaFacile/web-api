// <copyright file="GetCourseQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Courses;

/// <summary>Shows a course with its calendar rules, instructors and tickets.</summary>
/// <param name="Id">The course.</param>
public sealed record GetCourseQuery(
    Guid Id) : IRequest<CourseDetailDto>;
