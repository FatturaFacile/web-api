// <copyright file="GetCourseCalendarQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.MemberArea;
using MediatR;

namespace FatturaFacile.Application.Associations.Courses;

/// <summary>Lists the lessons of a course in a period.</summary>
/// <param name="Id">The course.</param>
/// <param name="From">The first day, today by default.</param>
/// <param name="To">The last day, one month after the first by default.</param>
public sealed record GetCourseCalendarQuery(
    Guid Id,
    DateOnly? From,
    DateOnly? To) : IRequest<IReadOnlyList<CourseOccurrenceDto>>;
