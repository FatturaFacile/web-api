// <copyright file="AssignCourseInstructorCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Courses;

/// <summary>Assigns an instructor to a course.</summary>
/// <param name="CourseId">The course.</param>
/// <param name="MemberId">The member.</param>
public sealed record AssignCourseInstructorCommand(
    Guid CourseId,
    Guid? MemberId) : IRequest<CourseInstructorDto>;
