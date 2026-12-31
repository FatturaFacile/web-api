// <copyright file="BookCourseLessonsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Courses;

/// <summary>Books the resource of a course for its lessons in a period, all or nothing.</summary>
/// <param name="Id">The course.</param>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
public sealed record BookCourseLessonsCommand(
    Guid Id,
    DateOnly? From,
    DateOnly? To) : IRequest<BookLessonsResultDto>;
