// <copyright file="SaveCourseCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Courses;

/// <summary>Creates a course, or updates it when an identifier is given.</summary>
/// <param name="Id">The course to update, or null to create one.</param>
/// <param name="Fields">The fields.</param>
public sealed record SaveCourseCommand(
    Guid? Id,
    CourseFields Fields) : IRequest<CourseDto>;
