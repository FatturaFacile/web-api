// <copyright file="RemoveCourseInstructorCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Courses;

/// <summary>Removes an instructor from a course.</summary>
/// <param name="Id">The identifier.</param>
public sealed record RemoveCourseInstructorCommand(
    Guid Id) : IRequest;
